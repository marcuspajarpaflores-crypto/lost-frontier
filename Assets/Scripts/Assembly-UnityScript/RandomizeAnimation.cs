using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class RandomizeAnimation : MonoBehaviour
{
	public Animator theAnimator;

	public string[] animationStrings;

	public virtual void Awake()
	{
		int num = UnityEngine.Random.Range(0, Extensions.get_length((Array)animationStrings));
		theAnimator.Play(animationStrings[num], 0, UnityEngine.Random.Range(0f, 1f));
	}

	public virtual void Main()
	{
	}
}
