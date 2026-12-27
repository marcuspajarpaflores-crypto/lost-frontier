using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Tile : MonoBehaviour
{
	public MotherBrain motherBrain;

	public MenuBrain menuBrain;

	public TerrainType terrain;

	public int variant;

	public Tile north;

	public Tile east;

	public Tile west;

	public Tile south;

	public Transform myTransform;

	public GameObject myArt;

	public GameObject myArtNight;

	public TileAnimationInfo myAnimator;

	public TileAnimationInfo myAnimatorNight;

	public Unit unit;

	public Building building;

	public int r;

	public int c;

	public Animator glowAnimator;

	public SpriteRenderer[] glowRenderers;

	public Transform[] glowAlpha;

	public int moveCost;

	public int pureDistance;

	public bool inTheList;

	public bool hasCollider;

	public bool validMoveTarget;

	public bool reachable;

	public int longDistanceRange;

	private bool skipAFrame;

	public TextMesh debugCostText;

	public TextMesh debugPureText;

	public TextMesh debugLongText;

	public TextMesh validText;

	public TextMesh reachText;

	public virtual void findNeighbors_menu()
	{
		if (Physics.Raycast(myTransform.position, new Vector3(0f, 0f, 1f), out menuBrain.hit, 1.2f, menuBrain.neighborSearchMask))
		{
			north = (Tile)menuBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(0f, 0f, -1f), out menuBrain.hit, 1.2f, menuBrain.neighborSearchMask))
		{
			south = (Tile)menuBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(1f, 0f, 0f), out menuBrain.hit, 1.2f, menuBrain.neighborSearchMask))
		{
			east = (Tile)menuBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(-1f, 0f, 0f), out menuBrain.hit, 1.2f, menuBrain.neighborSearchMask))
		{
			west = (Tile)menuBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
	}

	public virtual void RemoteLateUpdate()
	{
		if (!skipAFrame)
		{
			for (int i = 0; i < Extensions.get_length((Array)glowRenderers); i++)
			{
				if ((bool)glowRenderers[i])
				{
					float x = glowAlpha[i].localScale.x;
					Color color = glowRenderers[i].color;
					float num = (color.a = x);
					Color color2 = (glowRenderers[i].color = color);
				}
			}
		}
		else
		{
			skipAFrame = false;
		}
	}

	public virtual void makeCollider()
	{
		if (!hasCollider)
		{
			hasCollider = true;
			BoxCollider boxCollider = null;
			boxCollider = gameObject.AddComponent<BoxCollider>();
			boxCollider.size = new Vector3(1f, 0.001f, 1f);
		}
	}

	public virtual void findNeighbors()
	{
		if (Physics.Raycast(myTransform.position, new Vector3(0f, 0f, 1f), out motherBrain.hit, 1.2f, motherBrain.neighborSearchMask))
		{
			north = (Tile)motherBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(0f, 0f, -1f), out motherBrain.hit, 1.2f, motherBrain.neighborSearchMask))
		{
			south = (Tile)motherBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(1f, 0f, 0f), out motherBrain.hit, 1.2f, motherBrain.neighborSearchMask))
		{
			east = (Tile)motherBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
		if (Physics.Raycast(myTransform.position, new Vector3(-1f, 0f, 0f), out motherBrain.hit, 1.2f, motherBrain.neighborSearchMask))
		{
			west = (Tile)motherBrain.hit.transform.parent.GetComponent(typeof(Tile));
		}
	}

	public virtual void glow(int whatColor)
	{
		glowAnimator.enabled = true;
		enabled = true;
		glowAnimator.Play("open", 0, 0f);
		for (int i = 0; i < Extensions.get_length((Array)glowRenderers); i++)
		{
			switch (whatColor)
			{
			case 0:
				glowRenderers[i].sprite = motherBrain.blueGlowSprites[i];
				break;
			case 1:
				glowRenderers[i].sprite = motherBrain.yellowGlowSprites[i];
				break;
			case 2:
				glowRenderers[i].sprite = motherBrain.redGlowSprites[i];
				break;
			case 3:
				glowRenderers[i].sprite = motherBrain.clearGlowSprites[i];
				break;
			case 4:
				glowRenderers[i].sprite = motherBrain.greenGlowSprites[i];
				break;
			}
			glowRenderers[i].enabled = true;
			int num = 0;
			Color color = glowRenderers[i].color;
			float num2 = (color.a = num);
			Color color2 = (glowRenderers[i].color = color);
			skipAFrame = true;
		}
	}

	public virtual void disableGlow()
	{
		glowAnimator.enabled = false;
		enabled = false;
		for (int i = 0; i < Extensions.get_length((Array)glowRenderers); i++)
		{
			glowRenderers[i].enabled = false;
		}
	}

	public virtual void showDebugInfo()
	{
		debugCostText.text = moveCost.ToString();
		debugPureText.text = pureDistance.ToString();
		debugLongText.text = longDistanceRange.ToString();
		if (validMoveTarget)
		{
			validText.text = "Valid";
		}
		else
		{
			validText.text = string.Empty;
		}
		if (reachable)
		{
			reachText.text = "Reach";
		}
		else
		{
			reachText.text = string.Empty;
		}
	}

	public Tile()
	{
		variant = 1;
		r = -1;
		c = -1;
		moveCost = -1;
		pureDistance = -1;
		longDistanceRange = -1;
	}

	public virtual void Awake()
	{
		if ((bool)glowAnimator)
		{
			glowAnimator.enabled = false;
		}
		enabled = false;
	}

	public virtual void Main()
	{
	}
}
