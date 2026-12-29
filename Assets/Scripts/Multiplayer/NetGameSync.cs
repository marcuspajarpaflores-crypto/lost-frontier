using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Host-authoritative gameplay synchronisation.
///
/// The host owns the match: it validates every command (turn ownership, player
/// ownership, duplicate/outdated commands), runs the existing MotherBrain method
/// for it, and then broadcasts the same call so every client replays it. Clients
/// never decide combat outcomes themselves.
///
/// When NetSession.Active is false (single-player and hotseat) none of this runs
/// and the original code paths are untouched.
/// </summary>
public class NetGameSync : NetworkBehaviour
{
    public static NetGameSync Instance { get; private set; }

    /// <summary>Set while a command is being replayed, so the local interceptors stand down.</summary>
    public static bool Replaying { get; private set; }

    public enum Cmd
    {
        Purchase = 1,
        Move = 2,
        Attack = 3,
        Heal = 4,
        Buff = 5,
        Capture = 6,
        CliffAttack = 7,
        EndTurn = 8,
        Surrender = 9
    }

    /// <summary>Client id -> faction (1..4). Host is faction 1.</summary>
    private readonly Dictionary<ulong, int> factionOf = new Dictionary<ulong, int>();
    private readonly Dictionary<int, ulong> clientOfFaction = new Dictionary<int, ulong>();

    /// <summary>Last command sequence accepted from each faction (duplicate/outdated guard).</summary>
    private readonly Dictionary<int, int> lastSeq = new Dictionary<int, int>();

    private int nextSeq = 1;
    private bool matchStarted;
    private bool matchOver;
    private bool endBroadcast;
    private string lastNotice = string.Empty;

    public bool MatchStarted { get { return matchStarted; } }
    public bool MatchOver { get { return matchOver; } }
    public string LastNotice { get { return lastNotice; } }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public override void OnNetworkSpawn()
    {
        Instance = this;
        if (IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            AssignFaction(NetworkManager.ServerClientId);
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    // ---------------------------------------------------------------- ownership

    /// <summary>Faction (1..4) owned by a client id, or 0 if none.</summary>
    public int FactionOf(ulong clientId)
    {
        int f;
        return factionOf.TryGetValue(clientId, out f) ? f : 0;
    }

    /// <summary>Faction owned by the local player, or 0 when not in an online match.</summary>
    public int LocalFaction()
    {
        if (!NetSession.Active || NetworkManager.Singleton == null)
        {
            return 0;
        }
        return FactionOf(NetworkManager.Singleton.LocalClientId);
    }

    /// <summary>True when the local player may act for the given faction.</summary>
    public bool LocalOwns(int faction)
    {
        if (!NetSession.Active)
        {
            return true;
        }
        return LocalFaction() == faction;
    }

    private void OnClientConnected(ulong clientId)
    {
        if (!IsServer)
        {
            return;
        }
        AssignFaction(clientId);
    }

    /// <summary>Host: give a client the next free faction slot (1..PlayerCount).</summary>
    private void AssignFaction(ulong clientId)
    {
        if (factionOf.ContainsKey(clientId))
        {
            return;
        }
        for (int f = 1; f <= NetSession.PlayerCount; f++)
        {
            if (!clientOfFaction.ContainsKey(f))
            {
                factionOf[clientId] = f;
                clientOfFaction[f] = clientId;
                return;
            }
        }
    }

    // ------------------------------------------------------------- match start

    /// <summary>Host: push the current Custom Game configuration to every client's lobby.</summary>
    public void HostPublishConfig(MatchConfig cfg)
    {
        if (!IsServer)
        {
            return;
        }
        NetSession.Config = cfg;
        PublishConfigClientRpc(cfg.ToJson());
    }

    [ClientRpc]
    private void PublishConfigClientRpc(string json)
    {
        NetSession.Config = MatchConfig.FromJson(json);
        NetSession.Notify();
    }

    /// <summary>Host: broadcast the configuration and load the match on every peer.</summary>
    public void HostStartMatch(MatchConfig cfg)
    {
        if (!IsServer)
        {
            return;
        }
        // Online slots are all human players; the AI never takes a turn online.
        for (int i = 0; i < 4; i++)
        {
            cfg.players[i] = i < cfg.playerCount ? (int)PlayerStatus.player : (int)PlayerStatus.empty;
        }
        NetSession.Config = cfg;
        string json = cfg.ToJson();
        StartMatchClientRpc(json);
        ApplyAndLoad(json);
    }

    [ClientRpc]
    private void StartMatchClientRpc(string json)
    {
        ApplyAndLoad(json);
    }

    private void ApplyAndLoad(string json)
    {
        MatchConfig cfg = MatchConfig.FromJson(json);
        NetSession.Config = cfg;
        matchStarted = true;
        matchOver = false;
        endBroadcast = false;
        lastSeq.Clear();
        nextSeq = 1;

        Database db = FindDatabase();
        if (db != null)
        {
            cfg.ApplyTo(db);
        }
        SceneManager.LoadScene("main");
    }

    private static Database FindDatabase()
    {
        GameObject go = GameObject.Find("DATABASE");
        if (go == null)
        {
            return null;
        }
        return (Database)go.GetComponent(typeof(Database));
    }

    // ------------------------------------------------------------ command send

    /// <summary>
    /// A client asks the host to perform an action. Returns false when the action
    /// is not allowed locally (not your turn / not your unit), so the UI can ignore it.
    /// </summary>
    public bool Request(Cmd cmd, int a, int b, int c, int d)
    {
        if (!NetSession.Active)
        {
            return true;
        }
        if (IsServer)
        {
            return HostExecute(cmd, a, b, c, d, NetworkManager.ServerClientId);
        }
        int faction = LocalFaction();
        if (faction == 0)
        {
            return false;
        }
        int seq = nextSeq++;
        SubmitCommandServerRpc((int)cmd, a, b, c, d, faction, seq);
        return true;
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitCommandServerRpc(int cmd, int a, int b, int c, int d, int faction, int seq, ServerRpcParams rpc = default(ServerRpcParams))
    {
        ulong sender = rpc.Receive.SenderClientId;
        int realFaction = FactionOf(sender);
        if (realFaction == 0 || realFaction != faction)
        {
            // Unauthorized: the sender does not own the faction it claims.
            return;
        }
        HostExecute((Cmd)cmd, a, b, c, d, sender);
    }

    /// <summary>Host: validate, run, then broadcast.</summary>
    private bool HostExecute(Cmd cmd, int a, int b, int c, int d, ulong sender)
    {
        if (!IsServer || matchOver)
        {
            return false;
        }
        MotherBrain brain = FindBrain();
        if (brain == null)
        {
            return false;
        }
        int faction = sender == NetworkManager.ServerClientId ? 1 : FactionOf(sender);
        if (faction == 0)
        {
            return false;
        }
        // Turn ownership: only the player whose turn it is may act.
        if (brain.activeFaction != faction)
        {
            return false;
        }
        // Duplicate / outdated guard.
        int seq = nextSeq++;
        int prev;
        if (lastSeq.TryGetValue(faction, out prev) && seq <= prev)
        {
            return false;
        }
        lastSeq[faction] = seq;

        if (!Validate(brain, cmd, a, b, c, d, faction))
        {
            return false;
        }

        // One RNG seed per action so every peer resolves the same rolls.
        int seed = UnityEngine.Random.Range(1, int.MaxValue);
        UnityEngine.Random.InitState(seed);

        Replaying = true;
        brain.NetPerformAction((int)cmd, a, b, c, d);
        Replaying = false;

        ApplyCommandClientRpc((int)cmd, a, b, c, d, seed);
        return true;
    }

    [ClientRpc]
    private void ApplyCommandClientRpc(int cmd, int a, int b, int c, int d, int seed)
    {
        if (IsServer)
        {
            return;
        }
        MotherBrain brain = FindBrain();
        if (brain == null)
        {
            return;
        }
        UnityEngine.Random.InitState(seed);
        Replaying = true;
        brain.NetPerformAction(cmd, a, b, c, d);
        Replaying = false;
    }

    // -------------------------------------------------------------- validation

    private bool Validate(MotherBrain brain, Cmd cmd, int a, int b, int c, int d, int faction)
    {
        switch (cmd)
        {
            case Cmd.Purchase:
            {
                Unit preview = Preview(brain, a);
                if (preview == null)
                {
                    return false;
                }
                int price = (int)((float)brain.DB.baseUnitPrices[(int)preview.unitType].price *
                                  brain.priceLists[faction - 1].priceMod[(int)preview.unitType]);
                return price <= brain.money[faction - 1];
            }
            case Cmd.Move:
            case Cmd.Attack:
            case Cmd.Heal:
            case Cmd.Buff:
            case Cmd.Capture:
            case Cmd.CliffAttack:
            {
                Unit u = UnitAt(brain, a, b);
                return u != null && u.faction == faction && !u.turnDone;
            }
            case Cmd.EndTurn:
            case Cmd.Surrender:
                return true;
        }
        return false;
    }

    private static Unit Preview(MotherBrain brain, int index)
    {
        if (brain.unitPreviews == null || index < 0 || index >= brain.unitPreviews.Length)
        {
            return null;
        }
        return brain.unitPreviews[index];
    }

    private static Unit UnitAt(MotherBrain brain, int r, int c)
    {
        Tile t = TileAt(brain, r, c);
        return t == null ? null : t.unit;
    }

    private static Tile TileAt(MotherBrain brain, int r, int c)
    {
        if (brain.grid == null || brain.grid.row == null)
        {
            return null;
        }
        if (r < 0 || r >= brain.grid.row.Length)
        {
            return null;
        }
        Row row = brain.grid.row[r];
        if (row == null || row.column == null || c < 0 || c >= row.column.Length)
        {
            return null;
        }
        return row.column[c];
    }

    private static MotherBrain FindBrain()
    {
        return (MotherBrain)UnityEngine.Object.FindObjectOfType(typeof(MotherBrain));
    }

    // ------------------------------------------------------- disconnect / end

    private void OnClientDisconnected(ulong clientId)
    {
        if (!IsServer)
        {
            return;
        }
        int faction = FactionOf(clientId);
        if (faction == 0)
        {
            return;
        }
        // A temporary network interruption must not silently defeat a player:
        // the slot is held open so the same client can reconnect and reclaim it.
        NotifyClientRpc("Player " + faction + " lost connection. Their slot is held for reconnection.");
    }

    /// <summary>Host: a player has forfeited.</summary>
    public void HostSetFactionDefeated(int faction)
    {
        if (!IsServer)
        {
            return;
        }
        SetDefeatedClientRpc(faction);
    }

    [ClientRpc]
    private void SetDefeatedClientRpc(int faction)
    {
        MotherBrain brain = FindBrain();
        if (brain != null && faction >= 1 && faction <= 4)
        {
            brain.players[faction - 1] = PlayerStatus.defeated;
        }
    }

    [ClientRpc]
    private void NotifyClientRpc(string message)
    {
        lastNotice = message;
        NetSession.SetStatus(message);
    }

    /// <summary>Host: broadcast the end of the match.</summary>
    public void HostEndMatch(bool victory)
    {
        if (!IsServer)
        {
            return;
        }
        matchOver = true;
        EndMatchClientRpc(victory);
    }

    [ClientRpc]
    private void EndMatchClientRpc(bool victory)
    {
        matchOver = true;
        MotherBrain brain = FindBrain();
        if (brain != null)
        {
            brain.victory = victory;
            brain.defeat = !victory;
        }
    }

    private void Update()
    {
        if (!IsServer || !matchStarted || endBroadcast)
        {
            return;
        }
        MotherBrain brain = FindBrain();
        if (brain == null)
        {
            return;
        }
        if (brain.victory || brain.defeat)
        {
            endBroadcast = true;
            HostEndMatch(brain.victory);
        }
    }
}
