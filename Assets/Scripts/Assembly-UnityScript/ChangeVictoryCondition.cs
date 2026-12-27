using System;
using UnityEngine;

[Serializable]
public class ChangeVictoryCondition : MonoBehaviour
{
	public Database DB;

	public int myMap;

	public VictoryCondition myCondition;

	public virtual void Start()
	{
		if ((bool)GameObject.Find("DATABASE"))
		{
			DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
		}
	}

	public virtual void Update()
	{
		if ((bool)DB && DB.levelToLoad != myMap)
		{
			enabled = false;
		}
		else if ((bool)DB && DB.levelToLoad == myMap)
		{
			DB.victoryCondition = myCondition;
			enabled = false;
		}
	}

	public virtual void Main()
	{
	}
}
