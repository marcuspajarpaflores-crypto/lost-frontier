using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class MyButton : MonoBehaviour
{
	public Transform pulseAnimator;

	public float pulseAnimatorDefault;

	public float pulseSize;

	public float pulseSpeed;

	public ButtonState state;

	public TextMesh[] myText;

	public Renderer[] myTextRenderer;

	public string readyString;

	public string primedString;

	public string confirmedString;

	public Material readyColor;

	public Material primedColor;

	public Material confirmedColor;

	public bool hasPrimedState;

	public virtual void press()
	{
		pulseAnimator.localScale = new Vector3(pulseSize, pulseSize, pulseSize);
		enabled = true;
		if (state == ButtonState.ready)
		{
			if (hasPrimedState)
			{
				state = ButtonState.primed;
			}
			else
			{
				state = ButtonState.confirmed;
			}
		}
		else if (state == ButtonState.primed)
		{
			state = ButtonState.confirmed;
		}
		updateText();
	}

	public virtual void reset()
	{
		state = ButtonState.ready;
		updateText();
	}

	public MyButton()
	{
		pulseAnimatorDefault = 1f;
		pulseSize = 1.4f;
		pulseSpeed = 10f;
		hasPrimedState = true;
	}

	public virtual void Awake()
	{
		enabled = false;
	}

	public virtual void Update()
	{
		float x = Mathf.Lerp(pulseAnimator.localScale.x, pulseAnimatorDefault, Time.deltaTime * pulseSpeed);
		Vector3 localScale = pulseAnimator.localScale;
		float num = (localScale.x = x);
		Vector3 vector = (pulseAnimator.localScale = localScale);
		float x2 = pulseAnimator.localScale.x;
		Vector3 localScale2 = pulseAnimator.localScale;
		float num2 = (localScale2.y = x2);
		Vector3 vector3 = (pulseAnimator.localScale = localScale2);
		float x3 = pulseAnimator.localScale.x;
		Vector3 localScale3 = pulseAnimator.localScale;
		float num3 = (localScale3.z = x3);
		Vector3 vector5 = (pulseAnimator.localScale = localScale3);
	}

	public virtual void updateText()
	{
		if (state == ButtonState.ready)
		{
			for (int i = 0; i < Extensions.get_length((Array)myText); i++)
			{
				myText[i].text = readyString;
			}
			myTextRenderer[0].material = readyColor;
		}
		else if (state == ButtonState.primed)
		{
			for (int i = 0; i < Extensions.get_length((Array)myText); i++)
			{
				myText[i].text = primedString;
			}
			myTextRenderer[0].material = primedColor;
		}
		else if (state == ButtonState.confirmed)
		{
			for (int i = 0; i < Extensions.get_length((Array)myText); i++)
			{
				myText[i].text = confirmedString;
			}
			myTextRenderer[0].material = confirmedColor;
		}
	}

	public virtual void Main()
	{
	}
}
