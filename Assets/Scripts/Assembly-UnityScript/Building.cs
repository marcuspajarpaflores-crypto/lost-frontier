using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Building : MonoBehaviour
{
	public SpriteRenderer myRenderer;

	public Transform myTransform;

	public Animator myJiggler;

	public Sprite[] variants;

	public int faction;

	public int health;

	public BuildingType buildingType;

	public ParticleSystem[] activeParticles;

	public UnitType[] buildableUnits;

	public Tile myTile;

	public Transform healthBar;

	public SpriteRenderer healthBarFlash;

	public Transform healthBarDeficit;

	public SpriteRenderer[] healthBarRenderers;

	public Sprite[] healthBarWhite;

	public Sprite[] healthBarRed;

	public Sprite[] healthBarBlue;

	public Sprite[] healthBarGreen;

	public Sprite[] healthBarYellow;

	private float turnOffJiggler;

	public Building()
	{
		health = 100;
	}

	public virtual void Awake()
	{
		myTransform = transform;
		myJiggler.enabled = false;
	}

	public virtual void Update()
	{
		healthBarAnimation();
		if (myRenderer.sprite != variants[faction])
		{
			updateFactionArt();
		}
		if (Extensions.get_length((Array)activeParticles) > 0)
		{
			if (faction == 0 && activeParticles[0].isPlaying)
			{
				for (int i = 0; i < Extensions.get_length((Array)activeParticles); i++)
				{
					activeParticles[i].Stop();
				}
			}
			else if (faction != 0 && !activeParticles[0].isPlaying)
			{
				for (int i = 0; i < Extensions.get_length((Array)activeParticles); i++)
				{
					activeParticles[i].Play();
				}
			}
		}
		if (!(turnOffJiggler <= 0f))
		{
			turnOffJiggler -= Time.deltaTime;
			if (!(turnOffJiggler > 0f))
			{
				myJiggler.enabled = false;
			}
		}
	}

	public virtual void healthBarAnimation()
	{
		if (healthBarFlash.enabled && !(healthBarFlash.color.a <= 0f))
		{
			float a = healthBarFlash.color.a - Time.deltaTime * 4f;
			Color color = healthBarFlash.color;
			float num = (color.a = a);
			Color color2 = (healthBarFlash.color = color);
			if (!(healthBarFlash.color.a > 0f))
			{
				healthBarFlash.enabled = false;
			}
		}
		if (!(healthBarDeficit.localScale.x <= healthBar.localScale.x))
		{
			float x = healthBarDeficit.localScale.x - Time.deltaTime * 20f;
			Vector3 localScale = healthBarDeficit.localScale;
			float num2 = (localScale.x = x);
			Vector3 vector = (healthBarDeficit.localScale = localScale);
			if (!(healthBarDeficit.localScale.x >= 0f))
			{
				int num3 = 0;
				Vector3 localScale2 = healthBarDeficit.localScale;
				float num4 = (localScale2.x = num3);
				Vector3 vector3 = (healthBarDeficit.localScale = localScale2);
			}
		}
	}

	public virtual void updateFactionArt()
	{
		myRenderer.sprite = variants[faction];
		for (int i = 0; i < 3; i++)
		{
			if (faction == 0)
			{
				healthBarRenderers[i].sprite = healthBarWhite[i];
			}
			else if (faction == 1)
			{
				healthBarRenderers[i].sprite = healthBarRed[i];
			}
			else if (faction == 2)
			{
				healthBarRenderers[i].sprite = healthBarBlue[i];
			}
			else if (faction == 4)
			{
				healthBarRenderers[i].sprite = healthBarGreen[i];
			}
			else if (faction == 3)
			{
				healthBarRenderers[i].sprite = healthBarYellow[i];
			}
		}
	}

	public virtual void updateHealthBar()
	{
		if (health < 100)
		{
			showHealthBar(true);
			float x = healthBar.localScale.x;
			Vector3 localScale = healthBarDeficit.localScale;
			float num = (localScale.x = x);
			Vector3 vector = (healthBarDeficit.localScale = localScale);
			float num2 = health;
			if (!(num2 >= 0f))
			{
				num2 = 0f;
			}
			float num3 = num2 / 100f;
			float x2 = num3 * 20f;
			Vector3 localScale2 = healthBar.localScale;
			float num4 = (localScale2.x = x2);
			Vector3 vector3 = (healthBar.localScale = localScale2);
			if (!(healthBar.localScale.x >= 1.2f) && health > 0)
			{
				float x3 = 1.2f;
				Vector3 localScale3 = healthBar.localScale;
				float num5 = (localScale3.x = x3);
				Vector3 vector5 = (healthBar.localScale = localScale3);
			}
			healthBarFlash.enabled = true;
			float a = 1f;
			Color color = healthBarFlash.color;
			float num6 = (color.a = a);
			Color color2 = (healthBarFlash.color = color);
		}
	}

	public virtual void showHealthBar(bool showOrNot)
	{
		for (int i = 0; i < Extensions.get_length((Array)healthBarRenderers); i++)
		{
			healthBarRenderers[i].enabled = showOrNot;
		}
	}

	public virtual void jiggle(string whichClip)
	{
		myJiggler.enabled = true;
		myJiggler.Play(whichClip, 0, 0f);
		turnOffJiggler = 0.5f;
	}

	public virtual void Main()
	{
	}
}
