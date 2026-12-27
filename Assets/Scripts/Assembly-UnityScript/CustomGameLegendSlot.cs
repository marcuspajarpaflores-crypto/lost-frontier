using System;
using UnityEngine;

[Serializable]
public class CustomGameLegendSlot : MonoBehaviour
{
	public Transform iconGroup;

	public TextMesh handicapText;

	public SpriteRenderer[] iconRenderers;

	public Sprite[] playerSprites;

	public Sprite[] teamSprites;

	public Sprite[] powerSprites;

	public Transform myTransform;

	public LegendEnum myLegend;

	public Renderer myPortraitRenderer;

	public MenuBrain menuBrain;

	public PlayerStatus playerStatus;

	public int team;

	public LegendPowerSetting legendPowers;

	public int handicap;

	public Vector3 defaultPosition;

	public Transform selectedPosition;

	public bool selected;

	public bool grabHarvey;

	public virtual void Start()
	{
		defaultPosition = myTransform.localPosition;
		if (grabHarvey && menuBrain.DB.legends[3].level != 0)
		{
			myLegend = LegendEnum.Undertaker;
		}
	}

	public virtual void Update()
	{
		if (!(myTransform.localPosition.y <= -40f))
		{
			if (!selected && menuBrain.selectedCustomLegend == null)
			{
				myTransform.localPosition = Vector3.Lerp(myTransform.localPosition, defaultPosition, 14f * Time.deltaTime);
				float y = Mathf.Lerp(iconGroup.localPosition.y, 1f, 10f * Time.deltaTime);
				Vector3 localPosition = iconGroup.localPosition;
				float num = (localPosition.y = y);
				Vector3 vector = (iconGroup.localPosition = localPosition);
			}
			else if (!selected && menuBrain.selectedCustomLegend != null)
			{
				float y2 = Mathf.Lerp(myTransform.localPosition.y, -10f, 14f * Time.deltaTime);
				Vector3 localPosition2 = myTransform.localPosition;
				float num2 = (localPosition2.y = y2);
				Vector3 vector3 = (myTransform.localPosition = localPosition2);
			}
			else if (selected)
			{
				myTransform.position = Vector3.Lerp(myTransform.position, selectedPosition.position, 14f * Time.deltaTime);
				float y3 = Mathf.Lerp(iconGroup.localPosition.y, 0f, 10f * Time.deltaTime);
				Vector3 localPosition3 = iconGroup.localPosition;
				float num3 = (localPosition3.y = y3);
				Vector3 vector5 = (iconGroup.localPosition = localPosition3);
			}
		}
	}

	public virtual void updateInfo()
	{
		myPortraitRenderer.material.mainTexture = menuBrain.portraitArt[(int)menuBrain.DB.legends[(int)myLegend].portrait];
		iconRenderers[1].sprite = teamSprites[team - 1];
		if (playerStatus == PlayerStatus.player)
		{
			iconRenderers[0].sprite = playerSprites[0];
		}
		else
		{
			iconRenderers[0].sprite = playerSprites[1];
		}
		if (legendPowers == LegendPowerSetting.normal)
		{
			iconRenderers[2].sprite = powerSprites[0];
		}
		else
		{
			iconRenderers[2].sprite = powerSprites[1];
		}
		handicapText.text = handicap.ToString();
	}

	public virtual void Main()
	{
	}
}
