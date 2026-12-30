using System.Collections.Generic;
using Fusion;
using UnityEngine;

/// <summary>
/// Online multiplayer menu, host/join screens and lobby, drawn with IMGUI so the
/// existing 3D scenes need no edits. The look follows the game's own palette
/// (parchment panels, dark brown text, gold accents) rather than a redesign.
///
/// The host configures the match on the EXISTING Custom Game screen; this lobby
/// only shows that configuration and starts the match once the slots are filled.
/// </summary>
public class NetLobby : MonoBehaviour
{
    public enum Screen
    {
        None,
        Menu,
        Host,
        Join,
        Lobby
    }

    public static NetLobby Instance { get; private set; }

    public Screen Current = Screen.None;
    public MenuBrain Menu;

    private string joinCodeInput = string.Empty;
    private int hostPlayerCount = 2;
    private string notice = string.Empty;
    private float noticeTimer;
    private Vector2 scroll;

    private static readonly Color Panel = new Color(0.94f, 0.88f, 0.74f, 0.97f);
    private static readonly Color PanelDark = new Color(0.30f, 0.20f, 0.12f, 0.97f);
    private static readonly Color Ink = new Color(0.24f, 0.15f, 0.08f, 1f);
    private static readonly Color Gold = new Color(0.85f, 0.68f, 0.28f, 1f);
    private static readonly Color Warn = new Color(0.72f, 0.20f, 0.14f, 1f);

    private GUIStyle titleStyle;
    private GUIStyle labelStyle;
    private GUIStyle smallStyle;
    private GUIStyle buttonStyle;
    private GUIStyle boxStyle;
    private GUIStyle fieldStyle;
    private bool stylesReady;

    public static NetLobby Ensure(MenuBrain menu)
    {
        if (Instance == null)
        {
            GameObject go = new GameObject("NetLobby");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<NetLobby>();
        }
        if (menu != null)
        {
            Instance.Menu = menu;
        }
        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        NetSession.Changed += OnSessionChanged;
    }

    private void OnDestroy()
    {
        NetSession.Changed -= OnSessionChanged;
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnSessionChanged()
    {
        if (NetSession.Active && Current == Screen.None)
        {
            Current = Screen.Lobby;
        }
    }

    private void Update()
    {
        if (noticeTimer > 0f)
        {
            noticeTimer -= Time.deltaTime;
            if (noticeTimer <= 0f)
            {
                notice = string.Empty;
            }
        }
    }

    public void OpenMenu()
    {
        Current = Screen.Menu;
    }

    public void Close()
    {
        Current = Screen.None;
    }

    private void BuildStyles()
    {
        if (stylesReady)
        {
            return;
        }
        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 26;
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.normal.textColor = Ink;
        titleStyle.alignment = TextAnchor.MiddleCenter;

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 17;
        labelStyle.normal.textColor = Ink;
        labelStyle.wordWrap = true;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = 14;
        smallStyle.normal.textColor = Ink;
        smallStyle.wordWrap = true;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 17;
        buttonStyle.fontStyle = FontStyle.Bold;

        boxStyle = new GUIStyle(GUI.skin.box);

        fieldStyle = new GUIStyle(GUI.skin.textField);
        fieldStyle.fontSize = 20;
        fieldStyle.alignment = TextAnchor.MiddleCenter;

        stylesReady = true;
    }

    private void OnGUI()
    {
        if (Current == Screen.None)
        {
            return;
        }
        BuildStyles();

        float w = Mathf.Min(UnityEngine.Screen.width * 0.86f, 760f);
        float h = Mathf.Min(UnityEngine.Screen.height * 0.86f, 620f);
        Rect panel = new Rect((UnityEngine.Screen.width - w) * 0.5f, (UnityEngine.Screen.height - h) * 0.5f, w, h);

        GUI.color = Panel;
        GUI.Box(panel, GUIContent.none, boxStyle);
        GUI.color = Color.white;

        GUILayout.BeginArea(new Rect(panel.x + 22f, panel.y + 18f, panel.width - 44f, panel.height - 36f));
        scroll = GUILayout.BeginScrollView(scroll);

        switch (Current)
        {
            case Screen.Menu:
                DrawMenu();
                break;
            case Screen.Host:
                DrawHost();
                break;
            case Screen.Join:
                DrawJoin();
                break;
            case Screen.Lobby:
                DrawLobby();
                break;
        }

        if (!string.IsNullOrEmpty(notice))
        {
            GUILayout.Space(10f);
            Color old = GUI.color;
            GUI.color = Warn;
            GUILayout.Label(notice, labelStyle);
            GUI.color = old;
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void DrawMenu()
    {
        GUILayout.Label("ONLINE MULTIPLAYER", titleStyle);
        GUILayout.Space(6f);
        GUILayout.Label("One player hosts the match from their device; the others join with the room code. " +
                        "The host is authoritative and configures the match on the Custom Game screen.", smallStyle);
        GUILayout.Space(18f);

        if (GUILayout.Button("HOST MATCH", buttonStyle, GUILayout.Height(52f)))
        {
            Current = Screen.Host;
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("JOIN MATCH", buttonStyle, GUILayout.Height(52f)))
        {
            Current = Screen.Join;
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("BACK", buttonStyle, GUILayout.Height(44f)))
        {
            Close();
        }
    }

    private void DrawHost()
    {
        GUILayout.Label("HOST MATCH", titleStyle);
        GUILayout.Space(10f);
        GUILayout.Label("Players (host included):", labelStyle);
        GUILayout.BeginHorizontal();
        for (int n = 2; n <= 4; n++)
        {
            bool on = hostPlayerCount == n;
            Color old = GUI.color;
            GUI.color = on ? Gold : Color.white;
            if (GUILayout.Button(n.ToString(), buttonStyle, GUILayout.Height(46f)))
            {
                hostPlayerCount = n;
            }
            GUI.color = old;
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(12f);
        GUILayout.Label("The map and all match settings come from the existing Custom Game screen. " +
                        "After the room is open you will be taken there to configure the match.", smallStyle);
        GUILayout.Space(16f);

        if (NetSession.Busy)
        {
            GUILayout.Label("Working...", labelStyle);
        }
        else if (GUILayout.Button("CREATE ROOM", buttonStyle, GUILayout.Height(52f)))
        {
            HostRoom();
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("BACK", buttonStyle, GUILayout.Height(44f)))
        {
            Current = Screen.Menu;
        }
    }

    private async void HostRoom()
    {
        bool ok = await NetSession.HostAsync(hostPlayerCount);
        if (ok)
        {
            Current = Screen.Lobby;
            if (Menu != null)
            {
                Menu.OpenCustomGameForOnline();
            }
        }
        else
        {
            notice = NetSession.LastError;
            noticeTimer = 6f;
        }
    }

    private void DrawJoin()
    {
        GUILayout.Label("JOIN MATCH", titleStyle);
        GUILayout.Space(10f);
        GUILayout.Label("Room code:", labelStyle);
        joinCodeInput = GUILayout.TextField(joinCodeInput, 12, fieldStyle, GUILayout.Height(48f));
        GUILayout.Space(12f);

        if (NetSession.Busy)
        {
            GUILayout.Label("Connecting...", labelStyle);
        }
        else if (GUILayout.Button("CONNECT", buttonStyle, GUILayout.Height(52f)))
        {
            JoinRoom();
        }
        GUILayout.Space(10f);
        if (GUILayout.Button("BACK", buttonStyle, GUILayout.Height(44f)))
        {
            Current = Screen.Menu;
        }
    }

    private async void JoinRoom()
    {
        bool ok = await NetSession.JoinAsync(joinCodeInput);
        if (ok)
        {
            Current = Screen.Lobby;
        }
        else
        {
            notice = NetSession.LastError;
            noticeTimer = 6f;
        }
    }

    private void DrawLobby()
    {
        GUILayout.Label(NetSession.IsHost ? "HOSTING" : "LOBBY", titleStyle);
        GUILayout.Space(8f);

        GUILayout.Label("Room code:  " + (string.IsNullOrEmpty(NetSession.RoomCode) ? "-" : NetSession.RoomCode), labelStyle);
        GUILayout.Label("Players:  " + ConnectedCount() + " / " + NetSession.PlayerCount, labelStyle);
        GUILayout.Label("Status:  " + NetSession.Status, smallStyle);
        GUILayout.Space(10f);

        GUILayout.Label("Connected players", labelStyle);
        List<string> names = PlayerNames();
        for (int i = 0; i < names.Count; i++)
        {
            GUILayout.Label("  " + (i + 1) + ".  " + names[i], smallStyle);
        }
        GUILayout.Space(10f);

        GUILayout.Label("Match settings (set by the host on the Custom Game screen)", labelStyle);
        GUILayout.Label("  Map:  " + MapName(), smallStyle);
        GUILayout.Label("  Player count:  " + NetSession.PlayerCount, smallStyle);
        GUILayout.Label("  Victory:  " + ((VictoryCondition)NetSession.Config.victoryCondition), smallStyle);
        for (int i = 0; i < NetSession.PlayerCount; i++)
        {
            GUILayout.Label("  Player " + (i + 1) + ":  " + ((LegendEnum)NetSession.Config.legends[i]) +
                            "   team " + NetSession.Config.teams[i] +
                            "   " + ((PlayerStatus)NetSession.Config.players[i]), smallStyle);
        }
        GUILayout.Space(14f);

        if (NetSession.IsHost)
        {
            string reason;
            bool valid = NetSession.Config.IsValid(Menu, out reason);
            bool full = ConnectedCount() >= NetSession.PlayerCount;
            if (!valid)
            {
                GUILayout.Label("Cannot start: " + reason, smallStyle);
            }
            else if (!full)
            {
                GUILayout.Label("Waiting for " + (NetSession.PlayerCount - ConnectedCount()) + " more player(s).", smallStyle);
            }
            if (GUILayout.Button("CONFIGURE MATCH (CUSTOM GAME)", buttonStyle, GUILayout.Height(46f)))
            {
                if (Menu != null)
                {
                    Menu.OpenCustomGameForOnline();
                }
            }
            GUILayout.Space(8f);
            GUI.enabled = valid && full;
            if (GUILayout.Button("START MATCH", buttonStyle, GUILayout.Height(52f)))
            {
                StartMatch();
            }
            GUI.enabled = true;
        }
        else
        {
            GUILayout.Label("Waiting for the host to start the match...", labelStyle);
        }

        GUILayout.Space(10f);
        if (GUILayout.Button("LEAVE", buttonStyle, GUILayout.Height(44f)))
        {
            NetSession.Leave();
            Current = Screen.Menu;
        }
    }

    private void StartMatch()
    {
        if (Menu == null)
        {
            notice = "Custom Game screen is not available.";
            noticeTimer = 6f;
            return;
        }
        string reason;
        MatchConfig cfg = MatchConfig.FromMenu(Menu);
        if (!cfg.IsValid(Menu, out reason))
        {
            notice = reason;
            noticeTimer = 6f;
            return;
        }
        NetSession.Config = cfg;
        NetGameSync sync = NetGameSync.Instance;
        if (sync != null)
        {
            sync.HostStartMatch(cfg);
        }
        else
        {
            notice = "Network sync object is not ready.";
            noticeTimer = 6f;
        }
    }

    private int ConnectedCount()
    {
        NetworkRunner runner = NetSession.Runner;
        if (runner == null || !runner.IsRunning)
        {
            return NetSession.Active ? 1 : 0;
        }
        int count = 0;
        foreach (PlayerRef p in runner.ActivePlayers)
        {
            count++;
        }
        return count;
    }

    private List<string> PlayerNames()
    {
        List<string> names = new List<string>();
        NetworkRunner runner = NetSession.Runner;
        if (runner == null || !runner.IsRunning)
        {
            names.Add(NetSession.IsHost ? "Host (you)" : "You");
            return names;
        }
        foreach (PlayerRef p in runner.ActivePlayers)
        {
            string label = "Player " + p.PlayerId;
            if (p == runner.LocalPlayer)
            {
                label += " (you)";
            }
            if (p == runner.LocalPlayer && runner.IsServer)
            {
                label += " - host";
            }
            names.Add(label);
        }
        return names;
    }

    private string MapName()
    {
        if (Menu == null || Menu.DB == null)
        {
            return "-";
        }
        int id = NetSession.Config.mapId;
        if (id < 0 || id >= Menu.DB.maps.Length)
        {
            return "-";
        }
        return Menu.DB.maps[id].mapName;
    }
}
