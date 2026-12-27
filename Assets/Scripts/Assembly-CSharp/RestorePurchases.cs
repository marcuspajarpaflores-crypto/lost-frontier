using UnityEngine;

public class RestorePurchases : MonoBehaviour
{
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
		else if (TouchCount == 0 && flag2)
		{
			ray = cameraLens.ScreenPointToRay(TouchPosition);
			if (Physics.Raycast(ray, out hit, 10f, layerMask) && hit.transform.name == "Restore_CSharpCollider")
			{
				MonoBehaviour.print("ding");
				thePurchaser.RestorePurchases();
				myCollider.enabled = false;
			}
		}
	}
}
