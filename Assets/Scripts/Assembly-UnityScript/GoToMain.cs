using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class GoToMain : MonoBehaviour
{
	public virtual void Start()
	{
		SceneManager.LoadScene("mainMenu");
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}
