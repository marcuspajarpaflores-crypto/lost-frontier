using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class Thanks : MonoBehaviour
{
	public float timer;

	private float fadeSpeed;

	public bool fade;

	public Renderer fader;

	public Thanks()
	{
		fadeSpeed = 0.7f;
	}

	public virtual void Awake()
	{
	}

	public virtual void Update()
	{
		faderAnimation();
		timer += Time.deltaTime;
		if (!(timer < 5f) && !fade)
		{
			fade = true;
		}
		if (!(timer < 6.5f))
		{
			SceneManager.LoadScene("mainMenu");
		}
	}

	public virtual void faderAnimation()
	{
		if (fade)
		{
			if (!fader.enabled)
			{
				fader.enabled = true;
			}
			if (!(fader.material.color.a >= 1f))
			{
				float a = fader.material.color.a + Time.deltaTime * fadeSpeed;
				Color color = fader.material.color;
				float num = (color.a = a);
				Color color2 = (fader.material.color = color);
			}
		}
		else if (!(fader.material.color.a <= 0f))
		{
			float a2 = fader.material.color.a - Time.deltaTime * fadeSpeed;
			Color color4 = fader.material.color;
			float num2 = (color4.a = a2);
			Color color5 = (fader.material.color = color4);
			if (!(fader.material.color.a > 0f))
			{
				fader.enabled = false;
			}
		}
	}

	public virtual void Main()
	{
	}
}
