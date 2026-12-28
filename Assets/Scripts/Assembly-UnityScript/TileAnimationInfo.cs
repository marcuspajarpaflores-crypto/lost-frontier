using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TileAnimationInfo : MonoBehaviour
{
	public Animator[] waterAnimations;

	public virtual void toggleAnimation(bool trueOrFalse)
	{
		for (int i = 0; i < Extensions.get_length((Array)waterAnimations); i++)
		{
			waterAnimations[i].enabled = trueOrFalse;
		}
	}

	public virtual void Main()
	{
	}
}
