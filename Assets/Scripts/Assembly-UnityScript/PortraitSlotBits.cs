using System;
using UnityEngine;

[Serializable]
public class PortraitSlotBits
{
	public CharacterPortraitEnum activePortrait;

	public bool active;

	public Transform tran;

	public Renderer rend;

	public float defaultPosition;

	public PortraitSlotBits()
	{
		active = true;
	}
}
