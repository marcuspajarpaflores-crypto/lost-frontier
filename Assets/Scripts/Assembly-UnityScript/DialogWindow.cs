using System;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class DialogWindow : MonoBehaviour
{
	public Transform[] parchmentTransform;

	public SpriteRenderer[] parchmentRenderer;

	public Transform[] poleTransform;

	public Renderer[] poleRenderer;

	public Transform[] longWoodTransform;

	public SpriteRenderer[] longWoodRenderer;

	public Transform groupParent;

	public Transform topBanner;

	public Vector3 topBannerOffset;

	public virtual void Update()
	{
		redraw();
	}

	public virtual void redraw()
	{
		float x = parchmentTransform[0].position.x + parchmentRenderer[0].bounds.size.x;
		Vector3 position = parchmentTransform[1].position;
		float num = (position.x = x);
		Vector3 vector = (parchmentTransform[1].position = position);
		float z = parchmentTransform[0].position.z;
		Vector3 position2 = parchmentTransform[1].position;
		float num2 = (position2.z = z);
		Vector3 vector3 = (parchmentTransform[1].position = position2);
		float x2 = parchmentTransform[8].position.x;
		Vector3 position3 = parchmentTransform[2].position;
		float num3 = (position3.x = x2);
		Vector3 vector5 = (parchmentTransform[2].position = position3);
		float z2 = parchmentTransform[0].position.z;
		Vector3 position4 = parchmentTransform[2].position;
		float num4 = (position4.z = z2);
		Vector3 vector7 = (parchmentTransform[2].position = position4);
		int num5 = 1;
		Vector3 localScale = parchmentTransform[1].localScale;
		float num6 = (localScale.x = num5);
		Vector3 vector9 = (parchmentTransform[1].localScale = localScale);
		float num7 = Mathf.Abs(parchmentTransform[2].position.x - parchmentTransform[1].position.x);
		float x3 = num7 / parchmentRenderer[1].bounds.size.x;
		Vector3 localScale2 = parchmentTransform[1].localScale;
		float num8 = (localScale2.x = x3);
		Vector3 vector11 = (parchmentTransform[1].localScale = localScale2);
		float x4 = parchmentTransform[0].position.x;
		Vector3 position5 = parchmentTransform[3].position;
		float num9 = (position5.x = x4);
		Vector3 vector13 = (parchmentTransform[3].position = position5);
		float z3 = parchmentTransform[0].position.z - parchmentRenderer[0].bounds.size.z;
		Vector3 position6 = parchmentTransform[3].position;
		float num10 = (position6.z = z3);
		Vector3 vector15 = (parchmentTransform[3].position = position6);
		int num11 = 1;
		Vector3 localScale3 = parchmentTransform[3].localScale;
		float num12 = (localScale3.y = num11);
		Vector3 vector17 = (parchmentTransform[3].localScale = localScale3);
		num7 = Mathf.Abs(parchmentTransform[8].position.z - parchmentTransform[3].position.z);
		float y = num7 / parchmentRenderer[3].bounds.size.z;
		Vector3 localScale4 = parchmentTransform[3].localScale;
		float num13 = (localScale4.y = y);
		Vector3 vector19 = (parchmentTransform[3].localScale = localScale4);
		float x5 = parchmentTransform[0].position.x;
		Vector3 position7 = parchmentTransform[6].position;
		float num14 = (position7.x = x5);
		Vector3 vector21 = (parchmentTransform[6].position = position7);
		float z4 = parchmentTransform[8].position.z;
		Vector3 position8 = parchmentTransform[6].position;
		float num15 = (position8.z = z4);
		Vector3 vector23 = (parchmentTransform[6].position = position8);
		float x6 = parchmentTransform[1].position.x;
		Vector3 position9 = parchmentTransform[7].position;
		float num16 = (position9.x = x6);
		Vector3 vector25 = (parchmentTransform[7].position = position9);
		float z5 = parchmentTransform[8].position.z;
		Vector3 position10 = parchmentTransform[7].position;
		float num17 = (position10.z = z5);
		Vector3 vector27 = (parchmentTransform[7].position = position10);
		int num18 = 1;
		Vector3 localScale5 = parchmentTransform[7].localScale;
		float num19 = (localScale5.x = num18);
		Vector3 vector29 = (parchmentTransform[7].localScale = localScale5);
		num7 = Mathf.Abs(parchmentTransform[8].position.x - parchmentTransform[7].position.x);
		float x7 = num7 / parchmentRenderer[7].bounds.size.x;
		Vector3 localScale6 = parchmentTransform[7].localScale;
		float num20 = (localScale6.x = x7);
		Vector3 vector31 = (parchmentTransform[7].localScale = localScale6);
		float x8 = parchmentTransform[2].position.x;
		Vector3 position11 = parchmentTransform[5].position;
		float num21 = (position11.x = x8);
		Vector3 vector33 = (parchmentTransform[5].position = position11);
		float z6 = parchmentTransform[3].position.z;
		Vector3 position12 = parchmentTransform[5].position;
		float num22 = (position12.z = z6);
		Vector3 vector35 = (parchmentTransform[5].position = position12);
		int num23 = 1;
		Vector3 localScale7 = parchmentTransform[5].localScale;
		float num24 = (localScale7.y = num23);
		Vector3 vector37 = (parchmentTransform[5].localScale = localScale7);
		num7 = Mathf.Abs(parchmentTransform[8].position.z - parchmentTransform[5].position.z);
		float y2 = num7 / parchmentRenderer[5].bounds.size.z;
		Vector3 localScale8 = parchmentTransform[5].localScale;
		float num25 = (localScale8.y = y2);
		Vector3 vector39 = (parchmentTransform[5].localScale = localScale8);
		float x9 = parchmentTransform[1].position.x;
		Vector3 position13 = parchmentTransform[4].position;
		float num26 = (position13.x = x9);
		Vector3 vector41 = (parchmentTransform[4].position = position13);
		float z7 = parchmentTransform[3].position.z;
		Vector3 position14 = parchmentTransform[4].position;
		float num27 = (position14.z = z7);
		Vector3 vector43 = (parchmentTransform[4].position = position14);
		int num28 = 1;
		Vector3 localScale9 = parchmentTransform[4].localScale;
		float num29 = (localScale9.y = num28);
		Vector3 vector45 = (parchmentTransform[4].localScale = localScale9);
		num7 = Mathf.Abs(parchmentTransform[4].position.z - parchmentTransform[8].position.z);
		float y3 = num7 / parchmentRenderer[4].bounds.size.z + 1.5f;
		Vector3 localScale10 = parchmentTransform[4].localScale;
		float num30 = (localScale10.y = y3);
		Vector3 vector47 = (parchmentTransform[4].localScale = localScale10);
		int num31 = 1;
		Vector3 localScale11 = parchmentTransform[4].localScale;
		float num32 = (localScale11.x = num31);
		Vector3 vector49 = (parchmentTransform[4].localScale = localScale11);
		num7 = Mathf.Abs(parchmentTransform[8].position.x - parchmentTransform[4].position.x);
		float x10 = num7 / parchmentRenderer[4].bounds.size.x;
		Vector3 localScale12 = parchmentTransform[4].localScale;
		float num33 = (localScale12.x = x10);
		Vector3 vector51 = (parchmentTransform[4].localScale = localScale12);
		float x11 = parchmentTransform[0].position.x - 0.09f * groupParent.localScale.x;
		Vector3 position15 = poleTransform[0].position;
		float num34 = (position15.x = x11);
		Vector3 vector53 = (poleTransform[0].position = position15);
		float z8 = parchmentTransform[0].position.z;
		Vector3 position16 = poleTransform[0].position;
		float num35 = (position16.z = z8);
		Vector3 vector55 = (poleTransform[0].position = position16);
		int num36 = 1;
		Vector3 localScale13 = poleTransform[0].localScale;
		float num37 = (localScale13.y = num36);
		Vector3 vector57 = (poleTransform[0].localScale = localScale13);
		num7 = Mathf.Abs(parchmentTransform[0].position.z - parchmentTransform[8].position.z) + parchmentRenderer[8].bounds.size.z;
		float y4 = num7 / poleRenderer[0].bounds.size.z;
		Vector3 localScale14 = poleTransform[0].localScale;
		float num38 = (localScale14.y = y4);
		Vector3 vector59 = (poleTransform[0].localScale = localScale14);
		float x12 = parchmentTransform[2].position.x + 0.09f * groupParent.localScale.x + parchmentRenderer[2].bounds.size.x;
		Vector3 position17 = poleTransform[1].position;
		float num39 = (position17.x = x12);
		Vector3 vector61 = (poleTransform[1].position = position17);
		float z9 = parchmentTransform[0].position.z;
		Vector3 position18 = poleTransform[1].position;
		float num40 = (position18.z = z9);
		Vector3 vector63 = (poleTransform[1].position = position18);
		float y5 = poleTransform[0].localScale.y;
		Vector3 localScale15 = poleTransform[1].localScale;
		float num41 = (localScale15.y = y5);
		Vector3 vector65 = (poleTransform[1].localScale = localScale15);
		float x13 = parchmentTransform[0].position.x - 0.32f * groupParent.localScale.x;
		Vector3 position19 = longWoodTransform[0].position;
		float num42 = (position19.x = x13);
		Vector3 vector67 = (longWoodTransform[0].position = position19);
		float z10 = parchmentTransform[0].position.z + 0.43f * groupParent.localScale.x;
		Vector3 position20 = longWoodTransform[0].position;
		float num43 = (position20.z = z10);
		Vector3 vector69 = (longWoodTransform[0].position = position20);
		float x14 = parchmentTransform[2].position.x + 0.02f * groupParent.localScale.x + parchmentRenderer[2].bounds.size.x;
		Vector3 position21 = longWoodTransform[2].position;
		float num44 = (position21.x = x14);
		Vector3 vector71 = (longWoodTransform[2].position = position21);
		float z11 = parchmentTransform[2].position.z + 0.43f * groupParent.localScale.x;
		Vector3 position22 = longWoodTransform[2].position;
		float num45 = (position22.z = z11);
		Vector3 vector73 = (longWoodTransform[2].position = position22);
		float x15 = longWoodTransform[0].position.x + longWoodRenderer[0].bounds.size.x;
		Vector3 position23 = longWoodTransform[1].position;
		float num46 = (position23.x = x15);
		Vector3 vector75 = (longWoodTransform[1].position = position23);
		float z12 = longWoodTransform[0].position.z;
		Vector3 position24 = longWoodTransform[1].position;
		float num47 = (position24.z = z12);
		Vector3 vector77 = (longWoodTransform[1].position = position24);
		int num48 = 1;
		Vector3 localScale16 = longWoodTransform[1].localScale;
		float num49 = (localScale16.x = num48);
		Vector3 vector79 = (longWoodTransform[1].localScale = localScale16);
		num7 = Mathf.Abs(longWoodTransform[2].position.x - longWoodTransform[1].position.x);
		float x16 = num7 / longWoodRenderer[1].bounds.size.x;
		Vector3 localScale17 = longWoodTransform[1].localScale;
		float num50 = (localScale17.x = x16);
		Vector3 vector81 = (longWoodTransform[1].localScale = localScale17);
		float x17 = parchmentTransform[8].position.x + 0.67f * groupParent.localScale.x;
		Vector3 position25 = longWoodTransform[3].position;
		float num51 = (position25.x = x17);
		Vector3 vector83 = (longWoodTransform[3].position = position25);
		float z13 = parchmentTransform[8].position.z - 0.8f * groupParent.localScale.x;
		Vector3 position26 = longWoodTransform[3].position;
		float num52 = (position26.z = z13);
		Vector3 vector85 = (longWoodTransform[3].position = position26);
		float x18 = parchmentTransform[6].position.x - 0.02f * groupParent.localScale.x;
		Vector3 position27 = longWoodTransform[5].position;
		float num53 = (position27.x = x18);
		Vector3 vector87 = (longWoodTransform[5].position = position27);
		float z14 = longWoodTransform[3].position.z;
		Vector3 position28 = longWoodTransform[5].position;
		float num54 = (position28.z = z14);
		Vector3 vector89 = (longWoodTransform[5].position = position28);
		float x19 = longWoodTransform[3].position.x - longWoodRenderer[3].bounds.size.x;
		Vector3 position29 = longWoodTransform[4].position;
		float num55 = (position29.x = x19);
		Vector3 vector91 = (longWoodTransform[4].position = position29);
		float z15 = longWoodTransform[3].position.z;
		Vector3 position30 = longWoodTransform[4].position;
		float num56 = (position30.z = z15);
		Vector3 vector93 = (longWoodTransform[4].position = position30);
		int num57 = 1;
		Vector3 localScale18 = longWoodTransform[4].localScale;
		float num58 = (localScale18.x = num57);
		Vector3 vector95 = (longWoodTransform[4].localScale = localScale18);
		num7 = Mathf.Abs(longWoodTransform[4].position.x - longWoodTransform[5].position.x);
		float x20 = num7 / longWoodRenderer[4].bounds.size.x;
		Vector3 localScale19 = longWoodTransform[4].localScale;
		float num59 = (localScale19.x = x20);
		Vector3 vector97 = (longWoodTransform[4].localScale = localScale19);
		if ((bool)topBanner)
		{
			float x21 = parchmentTransform[2].position.x - 0.5f * parchmentRenderer[1].bounds.size.x;
			Vector3 position31 = topBanner.position;
			float num60 = (position31.x = x21);
			Vector3 vector99 = (topBanner.position = position31);
			float z16 = parchmentTransform[1].position.z;
			Vector3 position32 = topBanner.position;
			float num61 = (position32.z = z16);
			Vector3 vector101 = (topBanner.position = position32);
			float y6 = parchmentTransform[1].position.y;
			Vector3 position33 = topBanner.position;
			float num62 = (position33.y = y6);
			Vector3 vector103 = (topBanner.position = position33);
			topBanner.position += topBannerOffset;
		}
	}

	public virtual void Main()
	{
	}
}
