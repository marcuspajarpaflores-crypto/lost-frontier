using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Database : MonoBehaviour
{
	public string androidCloudString;

	public int levelsGained;

	public int unlockLegend;

	public bool cloudReady;

	public int maxLevel;

	public int activeChallengeChapter;

	public int activeStoryChapter;

	public bool returningFromStoryMode;

	public bool returningFromChallengeMode;

	public bool loadingSuspendedMap;

	public string suspendedMap;

	public bool firstClear;

	public int levelToLoad;

	public int lastStoryLegendSelected;

	public int lastChallengeLegendSelected;

	public float masterVolume;

	public float musicVolume;

	public float SFXVolume;

	public bool allUpgradesActive;

	public bool tabletMode;

	public LegendEnum soloLegend;

	public LegendEnum[] activeLegends;

	public PlayerStatus[] activePlayers;

	public int[] activeTeams;

	public LegendPowerSetting[] legendPowers;

	public int[] handicap;

	public string editorMap;

	public Map[] maps;

	public Cinematic[] cinematics;

	public CharacterPortrait[] portraits;

	public Legend[] legends;

	public bool thanksforplaying;

	public BasePrice[] baseUnitPrices;

	public VictoryCondition victoryCondition;

	public string cloudData;

	public int[] levelUpTable;

	public Database()
	{
		unlockLegend = -1;
		maxLevel = 40;
		activeChallengeChapter = -1;
		activeStoryChapter = -1;
		masterVolume = 1f;
		musicVolume = 1f;
		SFXVolume = 1f;
		allUpgradesActive = true;
		cloudData = string.Empty;
	}

	public virtual void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		unlockPerks();
	}

	public virtual void unlockPerks()
	{
		for (int i = 0; i < Extensions.get_length((Array)legends); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)legends[i].perkOrder); j++)
			{
				if (j < legends[i].level)
				{
					int num = legends[i].perkOrder[j];
					legends[i].perkList[num].unlocked = true;
				}
			}
		}
	}

	public virtual void unlockStoryMode()
	{
		if (legends[0].storyMissions[23].score > 0 || legends[1].storyMissions[23].score > 0 || legends[2].storyMissions[23].score > 0)
		{
			for (int i = 3; i < Extensions.get_length((Array)legends); i++)
			{
				legends[i].storyUnlocked = true;
			}
		}
	}

	public virtual void save(bool toCloud)
	{
		string text = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		for (int i = 0; i < Extensions.get_length((Array)legends); i++)
		{
			empty = legends[i].level.ToString() + "|" + legends[i].xp.ToString() + "|" + legends[i].lastPlayedStoryMission + "|" + legends[i].lastPlayedChallengeMission + "|";
			empty2 = string.Empty;
			for (int j = 0; j < Extensions.get_length((Array)legends[i].storyMissions); j++)
			{
				if (empty2 != string.Empty)
				{
					empty2 += "*";
				}
				empty2 += legends[i].storyMissions[j].score.ToString();
			}
			empty = empty + empty2 + "|";
			empty2 = string.Empty;
			for (int j = 0; j < Extensions.get_length((Array)legends[i].challengeMissions); j++)
			{
				if (empty2 != string.Empty)
				{
					empty2 += "*";
				}
				empty2 += legends[i].challengeMissions[j].score.ToString();
			}
			empty += empty2;
			if (text != string.Empty)
			{
				text += "@";
			}
			text += empty;
		}
		androidCloudString = text;
		if (!toCloud)
		{
			PlayerPrefs.SetString("Data", text);
			PlayerPrefs.SetFloat("Music", musicVolume);
			PlayerPrefs.SetFloat("Sound", SFXVolume);
			PlayerPrefs.SetInt("StoryLegend", lastStoryLegendSelected);
			PlayerPrefs.SetInt("ChallengeLegend", lastChallengeLegendSelected);
			PlayerPrefs.Save();
		}
		else
		{
			cloudData = text;
		}
	}

	public virtual void saveOptionsOnly()
	{
		PlayerPrefs.SetFloat("Music", musicVolume);
		PlayerPrefs.SetFloat("Sound", SFXVolume);
		PlayerPrefs.Save();
	}

	public virtual void load(string forcedData)
	{
		string text = string.Empty;
		if (forcedData == string.Empty)
		{
			if (PlayerPrefs.HasKey("Data"))
			{
				text = PlayerPrefs.GetString("Data");
			}
		}
		else
		{
			text = forcedData;
		}
		if (text != string.Empty)
		{
			string[] array = text.Split("@"[0]);
			for (int i = 0; i < Extensions.get_length((Array)array); i++)
			{
				string[] array2 = array[i].Split("|"[0]);
				legends[i].level = UnityBuiltins.parseInt(array2[0]);
				legends[i].xp = UnityBuiltins.parseInt(array2[1]);
				legends[i].lastPlayedStoryMission = UnityBuiltins.parseInt(array2[2]);
				legends[i].lastPlayedChallengeMission = UnityBuiltins.parseInt(array2[3]);
				string[] array3;
				if (array2[4] != string.Empty)
				{
					array3 = array2[4].Split("*"[0]);
					for (int j = 0; j < Extensions.get_length((Array)array3); j++)
					{
						legends[i].storyMissions[j].score = UnityBuiltins.parseInt(array3[j]);
					}
				}
				if (!(array2[5] != string.Empty))
				{
					continue;
				}
				array3 = array2[5].Split("*"[0]);
				for (int j = 0; j < Extensions.get_length((Array)array3); j++)
				{
					if (j < Extensions.get_length((Array)legends[i].challengeMissions))
					{
						legends[i].challengeMissions[j].score = UnityBuiltins.parseInt(array3[j]);
					}
				}
			}
		}
		if (PlayerPrefs.HasKey("Music"))
		{
			musicVolume = PlayerPrefs.GetFloat("Music");
		}
		if (PlayerPrefs.HasKey("Sound"))
		{
			SFXVolume = PlayerPrefs.GetFloat("Sound");
		}
		if (PlayerPrefs.HasKey("StoryLegend"))
		{
			lastStoryLegendSelected = PlayerPrefs.GetInt("StoryLegend");
		}
		if (PlayerPrefs.HasKey("ChallengeLegend"))
		{
			lastChallengeLegendSelected = PlayerPrefs.GetInt("ChallengeLegend");
		}
		for (int i = 0; i < Extensions.get_length((Array)legends); i++)
		{
			Legend obj = legends[i];
			obj.level = maxLevel;
			obj.storyUnlocked = true;
		}
	}

	public virtual void Main()
	{
	}
}
