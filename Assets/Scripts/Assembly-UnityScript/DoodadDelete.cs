using System;
using UnityEngine;

[Serializable]
public class DoodadDelete : MonoBehaviour
{
	public Renderer myRenderer;

	public MotherBrain motherBrain;

	public virtual void Awake()
	{
		motherBrain = (MotherBrain)GameObject.Find("MOTHERBRAIN").GetComponent(typeof(MotherBrain));
	}

	public virtual void Update()
	{
		if (motherBrain.paintMode == PaintMode.doodads)
		{
			if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
			{
				myRenderer.enabled = true;
			}
			else
			{
				myRenderer.enabled = false;
			}
		}
		else
		{
			myRenderer.enabled = false;
		}
	}

	public virtual void Main()
	{
	}
}
