using System;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class UnitPurchaseSlot : MonoBehaviour
{
	public Transform myTransform;

	public Collider myCollider;

	public Unit myUnit;

	public virtual void pulse()
	{
		myTransform.localScale = new Vector3(1.4f, 1.4f, 1.4f);
	}

	public virtual void wipe()
	{
		myUnit = null;
		myCollider.enabled = false;
		enabled = false;
	}

	public virtual void claimPreview(Unit whichUnit, object assignFaction)
	{
		myUnit = whichUnit;
		myUnit.myTransform.position = myTransform.position;
		myUnit.myTransform.parent = myTransform;
		myUnit.faction = RuntimeServices.UnboxInt32(assignFaction);
		myUnit.updateFacingArt();
		myUnit.updateFactionArt();
		myCollider.enabled = true;
		enabled = true;
	}

	public virtual void Awake()
	{
		myCollider = (Collider)GetComponent(typeof(Collider));
		myCollider.enabled = false;
		enabled = false;
	}

	public virtual void Update()
	{
		if (!(myTransform.localScale.x <= 1f))
		{
			float x = Mathf.Lerp(myTransform.localScale.x, 1f, Time.deltaTime * 15f);
			Vector3 localScale = myTransform.localScale;
			float num = (localScale.x = x);
			Vector3 vector = (myTransform.localScale = localScale);
			if (!(myTransform.localScale.x > 1.01f))
			{
				int num2 = 1;
				Vector3 localScale2 = myTransform.localScale;
				float num3 = (localScale2.x = num2);
				Vector3 vector3 = (myTransform.localScale = localScale2);
			}
			float x2 = myTransform.localScale.x;
			Vector3 localScale3 = myTransform.localScale;
			float num4 = (localScale3.y = x2);
			Vector3 vector5 = (myTransform.localScale = localScale3);
			float x3 = myTransform.localScale.x;
			Vector3 localScale4 = myTransform.localScale;
			float num5 = (localScale4.z = x3);
			Vector3 vector7 = (myTransform.localScale = localScale4);
		}
	}

	public virtual void Main()
	{
	}
}
