using System;

[Serializable]
public class Legend
{
	public string name;

	public string shortName;

	public int level;

	public int xp;

	public bool storyUnlocked;

	public StoryMission[] storyMissions;

	public StoryMission[] challengeMissions;

	public int lastPlayedStoryMission;

	public int lastPlayedChallengeMission;

	public int unitPrefab;

	public string description;

	public CharacterPortraitEnum portrait;

	public string music;

	public float musicVolumeAdjust;

	public Perk[] perkList;

	public int[] perkOrder;

	public string productID;

	public Legend()
	{
		storyUnlocked = true;
		musicVolumeAdjust = 0.35f;
	}
}
