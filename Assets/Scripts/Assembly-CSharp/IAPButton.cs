using UnityEngine;

public class IAPButton : MonoBehaviour
{
	public Transform myTransform;

	private string myProduct = "0";

	public Purchaser thePurchaser;

	private int TouchCount;

	private int previousFrameTouchCount;

	private Vector2 TouchPosition;

	private Ray ray;

	private RaycastHit hit;

	public LayerMask layerMask;

	public Camera cameraLens;

	public Collider myCollider;

	private void Update()
	{
		playerInput();
	}

	private void playerInput()
	{
		bool flag = false;
		if (TouchCount > 0)
		{
			flag = true;
		}
		previousFrameTouchCount = TouchCount;
		TouchCount = 0;
		if (Application.platform == RuntimePlatform.OSXEditor)
		{
			if (Input.GetMouseButton(0))
			{
				TouchCount = 1;
			}
			TouchPosition = Input.mousePosition;
		}
		else
		{
			TouchCount = Input.touchCount;
		}
		bool flag2 = false;
		if (flag && TouchCount == 0)
		{
			flag2 = true;
		}
		if (TouchCount > 0)
		{
			if (Application.platform != RuntimePlatform.OSXEditor)
			{
				TouchPosition = Input.GetTouch(0).position;
			}
			if (previousFrameTouchCount != 0)
			{
			}
		}
		else
		{
			if (TouchCount != 0 || !flag2)
			{
				return;
			}
			ray = cameraLens.ScreenPointToRay(TouchPosition);
			if (Physics.Raycast(ray, out hit, 10f, layerMask))
			{
				Transform transform = hit.transform;
				if (transform.gameObject.tag == "BoostButton")
				{
					myProduct = transform.name;
					thePurchaser.BuyNonConsumable(myProduct);
					myCollider.enabled = false;
				}
			}
		}
	}
}
