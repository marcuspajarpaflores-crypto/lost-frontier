using System;
using UnityEngine;

[Serializable]
public class Facing
{
	public FacingDirection facingDirection;

	public int werewolfCutoff;

	public SpriteRenderer[] renderers;

	public Animator[] animator;

	public Transform[] myTransform;

	public ArtSet[] artSets;

	public int attackAnimation;

	public ParticleSystem[] particles;

	public Facing()
	{
		werewolfCutoff = -1;
	}
}
