using System;
using UnityEngine;

[Serializable]
public class AndroidCloudPrintout : MonoBehaviour
{
	public TextMesh myTextMesh;

	public Database DB;

	public virtual void Start()
	{
		if ((bool)GameObject.Find("DATABASE"))
		{
			DB = (Database)GameObject.Find("DATABASE").GetComponent(typeof(Database));
		}
	}

	public virtual void Update()
	{
		if ((bool)DB)
		{
			myTextMesh.text = DB.androidCloudString;
		}
	}

	public virtual void Main()
	{
	}
}
