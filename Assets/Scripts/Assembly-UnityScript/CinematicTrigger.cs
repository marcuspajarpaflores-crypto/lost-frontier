using System;

[Serializable]
public class CinematicTrigger
{
	public int whichCinematic;

	public int round;

	public int faction;

	public bool onVictory;

	public CinematicTrigger()
	{
		round = -1;
		faction = -1;
	}
}
