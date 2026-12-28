using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class SoundMachine : MonoBehaviour
{
	public MotherBrain motherBrain;

	public MenuBrain menuBrain;

	public soundDetails[] mySounds;

	public virtual void Play(int whichSound)
	{
		int num = 0;
		num = UnityEngine.Random.Range(0, Extensions.get_length((Array)mySounds[whichSound].theAudio));
		if ((bool)motherBrain)
		{
			motherBrain.PlaySound(mySounds[whichSound].theAudio[num], mySounds[whichSound].theVolume, UnityEngine.Random.Range(mySounds[whichSound].pitchRange.x, mySounds[whichSound].pitchRange.y));
		}
		else if ((bool)menuBrain)
		{
			menuBrain.PlaySound(mySounds[whichSound].theAudio[num], mySounds[whichSound].theVolume, UnityEngine.Random.Range(mySounds[whichSound].pitchRange.x, mySounds[whichSound].pitchRange.y));
		}
	}

	public virtual void Start()
	{
		if ((bool)GameObject.Find("MOTHERBRAIN"))
		{
			motherBrain = (MotherBrain)GameObject.Find("MOTHERBRAIN").GetComponent(typeof(MotherBrain));
		}
		if ((bool)GameObject.Find("MENUBRAIN"))
		{
			menuBrain = (MenuBrain)GameObject.Find("MENUBRAIN").GetComponent(typeof(MenuBrain));
		}
	}

	public virtual void Main()
	{
	}
}
