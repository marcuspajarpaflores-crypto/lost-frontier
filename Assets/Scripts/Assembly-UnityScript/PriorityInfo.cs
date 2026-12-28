using System;

[Serializable]
public class PriorityInfo
{
	public int basePriority;

	public int buildPenalty;

	public PriorityAdjustment[] adjustments;

	public PriorityInfo()
	{
		basePriority = 10;
	}
}
