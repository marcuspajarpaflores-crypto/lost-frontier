using System;
using UnityEngine;

[Serializable]
public class CinematicStep
{
	public string dialogString;

	public PortraitCommand[] portraitCommands;

	public TileAction tileAction;

	public Vector2 cinematicTile;

	public float stepDelay;

	public int soundTrigger;

	public CinematicStep()
	{
		soundTrigger = -1;
	}
}
