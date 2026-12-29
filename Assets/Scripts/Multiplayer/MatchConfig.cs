using System;
using UnityEngine;

/// <summary>
/// The authoritative description of an online match.
///
/// This is NOT a second set of multiplayer-only settings: it is a plain snapshot
/// of the values the existing Custom Game screen already produces (MenuBrain's
/// customPlayerCount / selectedMap / customGameLegends[] and the Database fields
/// startCustomGame writes). The host fills it from the Custom Game UI, sends it
/// to every client, and each client applies it to its own Database before the
/// "main" scene loads, so every peer starts the identical match.
/// </summary>
[Serializable]
public struct MatchConfig
{
    public int playerCount;      // 2..4, host included
    public int mapIndex;         // index inside the per-count map list
    public int mapId;            // DB.maps index (resolved from the list)
    public int[] legends;        // length 4, LegendEnum as int
    public int[] players;        // length 4, PlayerStatus as int
    public int[] teams;          // length 4, 1..4
    public int[] legendPowers;   // length 4, LegendPowerSetting as int
    public int[] handicap;       // length 4
    public int victoryCondition; // VictoryCondition as int

    public static MatchConfig Empty()
    {
        MatchConfig c = new MatchConfig();
        c.playerCount = 2;
        c.mapIndex = 0;
        c.mapId = -1;
        c.legends = new int[4];
        c.players = new int[4];
        c.teams = new int[4];
        c.legendPowers = new int[4];
        c.handicap = new int[4];
        for (int i = 0; i < 4; i++)
        {
            c.legends[i] = (int)LegendEnum.empty;
            c.players[i] = (int)PlayerStatus.empty;
            c.teams[i] = i + 1;
            c.legendPowers[i] = (int)LegendPowerSetting.normal;
            c.handicap[i] = 0;
        }
        c.victoryCondition = (int)VictoryCondition.lastTeamStanding;
        return c;
    }

    /// <summary>Snapshot the current Custom Game screen state.</summary>
    public static MatchConfig FromMenu(MenuBrain menu)
    {
        MatchConfig c = Empty();
        if (menu == null)
        {
            return c;
        }
        c.playerCount = Mathf.Clamp(menu.customPlayerCount, 2, 4);
        c.mapIndex = menu.selectedMap;
        c.mapId = MapIdFor(menu, c.playerCount, c.mapIndex);
        c.victoryCondition = (int)VictoryCondition.lastTeamStanding;

        if (menu.customGameLegends != null)
        {
            for (int i = 0; i < 4 && i < menu.customGameLegends.Length; i++)
            {
                CustomGameLegendSlot slot = menu.customGameLegends[i];
                if (slot == null)
                {
                    continue;
                }
                c.legends[i] = (int)slot.myLegend;
                c.players[i] = (int)slot.playerStatus;
                c.teams[i] = slot.team;
                c.legendPowers[i] = (int)slot.legendPowers;
                c.handicap[i] = slot.handicap;
            }
        }
        for (int i = c.playerCount; i < 4; i++)
        {
            c.players[i] = (int)PlayerStatus.empty;
        }
        return c;
    }

    /// <summary>The DB.maps index the existing Custom Game screen would load.</summary>
    public static int MapIdFor(MenuBrain menu, int playerCount, int mapIndex)
    {
        if (menu == null)
        {
            return -1;
        }
        int[] list = MapListFor(menu, playerCount);
        if (list == null || mapIndex < 0 || mapIndex >= list.Length)
        {
            return -1;
        }
        return list[mapIndex];
    }

    public static int[] MapListFor(MenuBrain menu, int playerCount)
    {
        if (menu == null)
        {
            return null;
        }
        if (playerCount == 2)
        {
            return menu.twoPlayerMaps;
        }
        if (playerCount == 3)
        {
            return menu.threePlayerMaps;
        }
        if (playerCount == 4)
        {
            return menu.fourPlayerMaps;
        }
        return null;
    }

    /// <summary>
    /// Reject a configuration the existing Custom Game screen would reject.
    /// Mirrors startCustomGame's own checks (2..4 players, a map that exists for
    /// that player count, and at least two distinct teams).
    /// </summary>
    public bool IsValid(MenuBrain menu, out string reason)
    {
        reason = string.Empty;
        if (playerCount < 2 || playerCount > 4)
        {
            reason = "Player count must be 2, 3 or 4.";
            return false;
        }
        if (legends == null || players == null || teams == null ||
            legendPowers == null || handicap == null ||
            legends.Length < 4 || players.Length < 4 || teams.Length < 4 ||
            legendPowers.Length < 4 || handicap.Length < 4)
        {
            reason = "Match configuration is incomplete.";
            return false;
        }
        int[] list = MapListFor(menu, playerCount);
        if (list == null || list.Length == 0)
        {
            reason = "No maps are available for " + playerCount + " players.";
            return false;
        }
        if (mapIndex < 0 || mapIndex >= list.Length)
        {
            reason = "Selected map is not valid for " + playerCount + " players.";
            return false;
        }
        if (mapId != list[mapIndex])
        {
            reason = "Selected map does not match the map list for this player count.";
            return false;
        }
        if (mapId < 0 || mapId >= menu.DB.maps.Length)
        {
            reason = "Selected map does not exist.";
            return false;
        }
        bool[] seen = new bool[4];
        int distinct = 0;
        for (int i = 0; i < playerCount; i++)
        {
            if (legends[i] == (int)LegendEnum.empty)
            {
                reason = "Player " + (i + 1) + " has no commander selected.";
                return false;
            }
            if (teams[i] < 1 || teams[i] > 4)
            {
                reason = "Player " + (i + 1) + " has an invalid team.";
                return false;
            }
            if (!seen[teams[i] - 1])
            {
                seen[teams[i] - 1] = true;
                distinct++;
            }
        }
        if (distinct < 2)
        {
            reason = "At least two teams are required.";
            return false;
        }
        return true;
    }

    /// <summary>Write this configuration into the Database the "main" scene reads.</summary>
    public void ApplyTo(Database db)
    {
        if (db == null)
        {
            return;
        }
        db.levelToLoad = mapId;
        db.activeStoryChapter = -1;
        db.activeChallengeChapter = -1;
        db.victoryCondition = (VictoryCondition)victoryCondition;
        for (int i = 0; i < 4; i++)
        {
            db.activeLegends[i] = (LegendEnum)legends[i];
            db.activePlayers[i] = (PlayerStatus)players[i];
            db.activeTeams[i] = teams[i];
            db.legendPowers[i] = (LegendPowerSetting)legendPowers[i];
            db.handicap[i] = handicap[i];
        }
    }

    public string ToJson()
    {
        return JsonUtility.ToJson(this);
    }

    public static MatchConfig FromJson(string json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return Empty();
        }
        return JsonUtility.FromJson<MatchConfig>(json);
    }
}
