using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class AttackAnimation : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024turnOffAnimators_00241371 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241372;

			internal AttackAnimation _0024self__00241373;

			public _0024(AttackAnimation self_)
			{
				_0024self__00241373 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					for (_0024i_00241372 = 0; _0024i_00241372 < Extensions.get_length((Array)_0024self__00241373.myAnimator); _0024i_00241372++)
					{
						_0024self__00241373.myAnimator[_0024i_00241372].enabled = false;
					}
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal AttackAnimation _0024self__00241374;

		public _0024turnOffAnimators_00241371(AttackAnimation self_)
		{
			_0024self__00241374 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241374);
		}
	}

	public float damageDelay;

	public float finishDelay;

	public MotherBrain motherBrain;

	public Transform myTransform;

	public Transform[] flippers;

	public Animator[] myAnimator;

	public SpriteRenderer[] renderers;

	public SpriteSet[] colorSets;

	public float muzzleOrientation;

	private bool currentlyFlipped;

	public Transform effectPivot;

	public Transform effectPivot2;

	public virtual void Awake()
	{
		if ((bool)GameObject.Find("MOTHERBRAIN"))
		{
			motherBrain = (MotherBrain)GameObject.Find("MOTHERBRAIN").GetComponent(typeof(MotherBrain));
		}
		StartCoroutine_Auto(turnOffAnimators());
	}

	public virtual IEnumerator turnOffAnimators()
	{
		return new _0024turnOffAnimators_00241371(this).GetEnumerator();
	}

	public virtual void Play(Vector3 where, int faction, bool flip)
	{
		for (int i = 0; i < Extensions.get_length((Array)renderers); i++)
		{
			int num = Extensions.get_length((Array)colorSets[faction - 1].sprites);
			if (i >= num * 2)
			{
				renderers[i].sprite = colorSets[faction - 1].sprites[i - num * 2];
			}
			else if (i >= num)
			{
				renderers[i].sprite = colorSets[faction - 1].sprites[i - num];
			}
			else
			{
				renderers[i].sprite = colorSets[faction - 1].sprites[i];
			}
		}
		myTransform.position = where;
		if (flip)
		{
			currentlyFlipped = true;
			for (int i = 0; i < Extensions.get_length((Array)flippers); i++)
			{
				int num2 = -1;
				Vector3 localScale = flippers[i].localScale;
				float num3 = (localScale.x = num2);
				Vector3 vector = (flippers[i].localScale = localScale);
				AttackAnimation attackAnimation = (AttackAnimation)flippers[i].GetComponent(typeof(AttackAnimation));
				if ((bool)attackAnimation)
				{
					attackAnimation.currentlyFlipped = true;
				}
			}
		}
		else
		{
			currentlyFlipped = false;
			for (int i = 0; i < Extensions.get_length((Array)flippers); i++)
			{
				int num4 = 1;
				Vector3 localScale2 = flippers[i].localScale;
				float num5 = (localScale2.x = num4);
				Vector3 vector3 = (flippers[i].localScale = localScale2);
				AttackAnimation attackAnimation = (AttackAnimation)flippers[i].GetComponent(typeof(AttackAnimation));
				if ((bool)attackAnimation)
				{
					attackAnimation.currentlyFlipped = false;
				}
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)myAnimator); i++)
		{
			myAnimator[i].enabled = true;
			myAnimator[i].Play("start", 0, 0f);
		}
	}

	public virtual void Stop()
	{
		myTransform.position = new Vector3(-10f, 0f, -10f);
		for (int i = 0; i < Extensions.get_length((Array)myAnimator); i++)
		{
			myAnimator[i].enabled = false;
		}
	}

	public virtual void playSound(int whichSound)
	{
		motherBrain.soundPool.Play(whichSound);
	}

	public virtual void triggerMuzzleEffect(int whichEffect)
	{
		if (!effectPivot)
		{
			return;
		}
		if (motherBrain.globalEffects[whichEffect].swipe)
		{
			if (!(motherBrain.globalEffects[whichEffect].myTransform.localScale.x >= 0f))
			{
				float x = motherBrain.globalEffects[whichEffect].myTransform.localScale.x * -1f;
				Vector3 localScale = motherBrain.globalEffects[whichEffect].myTransform.localScale;
				float num = (localScale.x = x);
				Vector3 vector = (motherBrain.globalEffects[whichEffect].myTransform.localScale = localScale);
			}
			if (currentlyFlipped)
			{
				if (!(motherBrain.globalEffects[whichEffect].myTransform.localScale.x <= 0f))
				{
					float x2 = motherBrain.globalEffects[whichEffect].myTransform.localScale.x * -1f;
					Vector3 localScale2 = motherBrain.globalEffects[whichEffect].myTransform.localScale;
					float num2 = (localScale2.x = x2);
					Vector3 vector3 = (motherBrain.globalEffects[whichEffect].myTransform.localScale = localScale2);
				}
				float y = muzzleOrientation + 180f;
				Vector3 localEulerAngles = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
				float num3 = (localEulerAngles.y = y);
				Vector3 vector5 = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles);
			}
			else
			{
				float y2 = muzzleOrientation;
				Vector3 localEulerAngles2 = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
				float num4 = (localEulerAngles2.y = y2);
				Vector3 vector7 = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles2);
			}
		}
		else if (currentlyFlipped)
		{
			float y3 = muzzleOrientation + 180f;
			Vector3 localEulerAngles3 = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
			float num5 = (localEulerAngles3.y = y3);
			Vector3 vector9 = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles3);
		}
		else
		{
			float y4 = muzzleOrientation;
			Vector3 localEulerAngles4 = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
			float num6 = (localEulerAngles4.y = y4);
			Vector3 vector11 = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles4);
		}
		motherBrain.globalEffects[whichEffect].Play(effectPivot.position);
	}

	public virtual void triggerMuzzleEffect2(int whichEffect)
	{
		if ((bool)effectPivot2)
		{
			if (currentlyFlipped)
			{
				float y = muzzleOrientation + 180f;
				Vector3 localEulerAngles = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
				float num = (localEulerAngles.y = y);
				Vector3 vector = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles);
			}
			else
			{
				float y2 = muzzleOrientation;
				Vector3 localEulerAngles2 = motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles;
				float num2 = (localEulerAngles2.y = y2);
				Vector3 vector3 = (motherBrain.globalEffects[whichEffect].myTransform.localEulerAngles = localEulerAngles2);
			}
			motherBrain.globalEffects[whichEffect].Play(effectPivot2.position);
		}
	}

	public virtual void triggerHitEffect(int whichEffect)
	{
		motherBrain.globalEffects[whichEffect].Play(motherBrain.hitEffectPosition);
	}

	public virtual void Main()
	{
	}
}
