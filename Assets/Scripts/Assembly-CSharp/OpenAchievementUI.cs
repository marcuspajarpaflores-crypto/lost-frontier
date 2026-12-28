using UnityEngine;

public class OpenAchievementUI : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (Input.touchCount >= 3)
		{
			Social.ShowAchievementsUI();
		}
	}
}
