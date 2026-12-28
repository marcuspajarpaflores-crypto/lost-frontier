using System;

[Serializable]
public class Map
{
	public string mapName;

	public string mapDescription;

	public string terrain;

	public UnitPermission[] unitPermissions;

	public int storyCinematic;

	public int firstCinematic;

	public CinematicTrigger[] cinematics;

	public LegendEnum[] activeLegends;

	public PlayerStatus[] activePlayers;

	public int[] activeTeams;

	public LegendPowerSetting[] legendPowers;

	public int allowedDeaths;

	public int allowedTurns;

	public Map()
	{
		storyCinematic = -1;
		firstCinematic = -1;
		allowedTurns = 3;
	}
}
