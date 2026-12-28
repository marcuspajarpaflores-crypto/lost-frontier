using System;
using UnityEngine;

[Serializable]
public class AttackValue
{
	public UnitType VS;

	public Vector2 damage;

	public Vector2 healing;

	public float AI_weight;

	public int AI_killincentive;

	public AttackValue()
	{
		AI_weight = 1f;
	}
}
