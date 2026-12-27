using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Effect : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024disableAnimators_00241375 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024i_00241376;

			internal Effect _0024self__00241377;

			public _0024(Effect self_)
			{
				_0024self__00241377 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					for (_0024i_00241376 = 0; _0024i_00241376 < Extensions.get_length((Array)_0024self__00241377.animators); _0024i_00241376++)
					{
						_0024self__00241377.animators[_0024i_00241376].enabled = false;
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

		internal Effect _0024self__00241378;

		public _0024disableAnimators_00241375(Effect self_)
		{
			_0024self__00241378 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__00241378);
		}
	}

	public float maxLife;

	public bool looping;

	public Transform myTransform;

	public Animator[] animators;

	public SpriteRenderer[] renderers;

	public float[] initialAlpha;

	public Transform[] alpha;

	public ParticleSystem[] particleSystems;

	public bool worldParticles;

	public RandomRotate[] randomRotation;

	public bool throwOffScreen;

	public Effect backupEffect;

	public bool swipe;

	private float life;

	public virtual void Play(Vector3 where)
	{
		if ((bool)backupEffect && !(life <= 0f))
		{
			float y = myTransform.localEulerAngles.y;
			Vector3 localEulerAngles = backupEffect.myTransform.localEulerAngles;
			float num = (localEulerAngles.y = y);
			Vector3 vector = (backupEffect.myTransform.localEulerAngles = localEulerAngles);
			backupEffect.Play(where);
			return;
		}
		life = maxLife;
		enabled = true;
		myTransform.position = where;
		for (int i = 0; i < Extensions.get_length((Array)renderers); i++)
		{
			if ((bool)renderers[i])
			{
				renderers[i].enabled = true;
				float a = initialAlpha[i];
				Color color = renderers[i].color;
				float num2 = (color.a = a);
				Color color2 = (renderers[i].color = color);
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)animators); i++)
		{
			animators[i].enabled = true;
			animators[i].Play("effect", 0, 0f);
		}
		for (int i = 0; i < Extensions.get_length((Array)randomRotation); i++)
		{
			int num3 = 0;
			Vector3 localEulerAngles2 = randomRotation[i].tran.localEulerAngles;
			float num4 = (localEulerAngles2.y = num3);
			Vector3 vector3 = (randomRotation[i].tran.localEulerAngles = localEulerAngles2);
			randomRotation[i].tran.Rotate(new Vector3(0f, UnityEngine.Random.Range(randomRotation[i].min, randomRotation[i].max), 0f));
		}
		for (int i = 0; i < Extensions.get_length((Array)particleSystems); i++)
		{
			particleSystems[i].Stop();
			particleSystems[i].Clear();
			particleSystems[i].Play();
			if (worldParticles)
			{
				particleSystems[i].transform.position = where - new Vector3(0f, 0.3f, 0f);
			}
		}
	}

	public Effect()
	{
		maxLife = 1f;
	}

	public virtual void Awake()
	{
		if (!myTransform)
		{
			myTransform = transform;
		}
		enabled = false;
		StartCoroutine_Auto(disableAnimators());
	}

	public virtual IEnumerator disableAnimators()
	{
		return new _0024disableAnimators_00241375(this).GetEnumerator();
	}

	public virtual void Stop()
	{
		life = 0f;
		enabled = false;
		for (int i = 0; i < Extensions.get_length((Array)renderers); i++)
		{
			if ((bool)renderers[i])
			{
				renderers[i].enabled = false;
			}
		}
		for (int i = 0; i < Extensions.get_length((Array)animators); i++)
		{
			animators[i].enabled = false;
		}
		for (int i = 0; i < Extensions.get_length((Array)particleSystems); i++)
		{
			particleSystems[i].Stop();
		}
	}

	public virtual void Update()
	{
		if (life == -1f)
		{
			return;
		}
		life -= Time.deltaTime;
		if (life > 0f)
		{
			return;
		}
		if (looping)
		{
			Play(myTransform.position);
			return;
		}
		if (throwOffScreen)
		{
			myTransform.position = new Vector3(-10f, 0f, -10f);
		}
		for (int i = 0; i < Extensions.get_length((Array)animators); i++)
		{
			animators[i].enabled = false;
		}
		for (int i = 0; i < Extensions.get_length((Array)renderers); i++)
		{
			if ((bool)renderers[i])
			{
				renderers[i].enabled = false;
			}
		}
		enabled = false;
	}

	public virtual void LateUpdate()
	{
		for (int i = 0; i < Extensions.get_length((Array)renderers); i++)
		{
			if ((bool)renderers[i] && (bool)alpha[i])
			{
				float x = alpha[i].localScale.x;
				Color color = renderers[i].color;
				float num = (color.a = x);
				Color color2 = (renderers[i].color = color);
			}
			else if ((bool)renderers[i] && alpha[i] == null)
			{
				int num2 = 1;
				Color color4 = renderers[i].color;
				float num3 = (color4.a = num2);
				Color color5 = (renderers[i].color = color4);
			}
		}
	}

	public virtual void Main()
	{
	}
}
