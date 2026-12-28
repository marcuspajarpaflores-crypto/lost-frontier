using System;
using System.IO;
using UnityEngine;

[Serializable]
public class FileIO : MonoBehaviour
{
	private StreamWriter sw;

	private StreamReader sr;

	public virtual void Update()
	{
		if (Input.GetKeyDown("i"))
		{
			Save();
		}
		else if (Input.GetKeyDown("o"))
		{
			Load();
		}
	}

	public virtual void Save()
	{
		sw = new StreamWriter(Application.persistentDataPath + "/gameInfo.txt");
		sw.Write("TestString");
		sw.Close();
	}

	public virtual void Load()
	{
		sr = new StreamReader(Application.persistentDataPath + "/gameInfo.txt");
		string message = sr.ReadToEnd();
		sr.Close();
		MonoBehaviour.print(message);
	}

	public virtual void Main()
	{
	}
}
