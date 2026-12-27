using System;

[Serializable]
public class PriorityAdjustment
{
	public bool alreadyHave;

	public bool enemyHas;

	public UnitType whichUnit;

	public int totalUnitCountLessThan;

	public int adjustment;

	public PriorityAdjustment()
	{
		totalUnitCountLessThan = -1;
	}
}
