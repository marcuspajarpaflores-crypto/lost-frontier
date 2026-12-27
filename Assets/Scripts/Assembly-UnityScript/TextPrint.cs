using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TextPrint : MonoBehaviour
{
	public string targetString;

	public Transform leftEdge;

	public Transform rightEdge;

	public TextRow[] rows;

	public Material[] textColors;

	public int currentRow;

	public int currentMesh;

	public int nextChar;

	private float internalTimer;

	public float textSpeed;

	public virtual void printText(string whatText)
	{
		targetString = whatText;
		enabled = true;
		currentRow = 0;
		currentMesh = 0;
		nextChar = 0;
		for (int i = 0; i < Extensions.get_length((Array)rows); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)rows[i].textMesh); j++)
			{
				rows[i].textMesh[j].text = string.Empty;
				rows[i].textRenderer[j].enabled = false;
			}
		}
		rows[0].textRenderer[0].enabled = true;
	}

	public TextPrint()
	{
		internalTimer = 1f;
		textSpeed = 10f;
	}

	public virtual void Awake()
	{
		enabled = false;
		for (int i = 0; i < Extensions.get_length((Array)rows); i++)
		{
			for (int j = 0; j < Extensions.get_length((Array)rows[i].textMesh); j++)
			{
				rows[i].textTransform[j] = (Transform)rows[i].textMesh[j].gameObject.GetComponent(typeof(Transform));
				rows[i].textRenderer[j] = (Renderer)rows[i].textMesh[j].gameObject.GetComponent(typeof(Renderer));
			}
		}
	}

	public virtual void Update()
	{
		if (nextChar >= Extensions.get_length(targetString))
		{
			return;
		}
		internalTimer -= Time.deltaTime * textSpeed;
		while (!(internalTimer > 0f) && nextChar < Extensions.get_length(targetString))
		{
			internalTimer++;
			if (targetString[nextChar].op_Equality(" "))
			{
				string text = rows[currentRow].textMesh[currentMesh].text;
				rows[currentRow].textMesh[currentMesh].text = rows[currentRow].textMesh[currentMesh].text + targetString[nextChar];
				for (int i = nextChar + 1; i < Extensions.get_length(targetString); i++)
				{
					rows[currentRow].textMesh[currentMesh].text = rows[currentRow].textMesh[currentMesh].text + targetString[i];
					if (targetString[i].op_Equality(" "))
					{
						i = Extensions.get_length(targetString);
					}
				}
				if (!(rows[currentRow].textRenderer[currentMesh].bounds.max.x <= rightEdge.position.x))
				{
					rows[currentRow].textMesh[currentMesh].text = text;
					rows[currentRow + 1].textRenderer[0].material = rows[currentRow].textRenderer[currentMesh].material;
					currentRow++;
					currentMesh = 0;
					rows[currentRow].textRenderer[currentMesh].enabled = true;
					nextChar++;
				}
				else
				{
					rows[currentRow].textMesh[currentMesh].text = text + targetString[nextChar];
					nextChar++;
				}
			}
			else if (targetString[nextChar].op_Equality("@"))
			{
				currentMesh++;
				float x = rows[currentRow].textRenderer[currentMesh - 1].bounds.max.x;
				Vector3 position = rows[currentRow].textTransform[currentMesh].position;
				float num = (position.x = x);
				Vector3 vector = (rows[currentRow].textTransform[currentMesh].position = position);
				float z = rows[currentRow].textTransform[currentMesh - 1].position.z;
				Vector3 position2 = rows[currentRow].textTransform[currentMesh].position;
				float num2 = (position2.z = z);
				Vector3 vector3 = (rows[currentRow].textTransform[currentMesh].position = position2);
				if (targetString[nextChar + 1].op_Equality("n"))
				{
					rows[currentRow].textRenderer[currentMesh].material = textColors[0];
				}
				else if (targetString[nextChar + 1].op_Equality("b"))
				{
					rows[currentRow].textRenderer[currentMesh].material = textColors[1];
				}
				else if (targetString[nextChar + 1].op_Equality("r"))
				{
					rows[currentRow].textRenderer[currentMesh].material = textColors[2];
				}
				rows[currentRow].textRenderer[currentMesh].enabled = true;
				nextChar += 2;
			}
			else
			{
				rows[currentRow].textMesh[currentMesh].text = rows[currentRow].textMesh[currentMesh].text + targetString[nextChar];
				nextChar++;
			}
		}
	}

	public virtual void Main()
	{
	}
}
