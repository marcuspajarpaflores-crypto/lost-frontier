using System;
using UnityEngine;

[Serializable]
public class MapNode : MonoBehaviour
{
	public int chapterNumber;

	public bool locked;

	public TextMesh myNumber;

	public int myMap;

	public int myScore;

	public SpriteRenderer mySprite;

	public Transform myTransform;

	public Renderer[] starHoles;

	public Renderer[] stars;

	public virtual void showScore()
	{
		if (locked)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			starHoles[i].enabled = true;
			if (myScore > i)
			{
				stars[i].enabled = true;
			}
		}
	}

	public virtual void hideScore()
	{
		for (int i = 0; i < 3; i++)
		{
			starHoles[i].enabled = false;
			stars[i].enabled = false;
		}
	}

	public virtual void Main()
	{
	}
}
