using UnityEngine;

public class AchievementAnnouncer : MonoBehaviour
{
	public Transform achievementCommunicator;

	private void Update()
	{
		if (achievementCommunicator.position.x == 1f)
		{
			MonoBehaviour.print("ding");
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQAQ", 100.0, (bool success) =>
			{
			});
		}
		else if (achievementCommunicator.position.x == 2f)
		{
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQAg", 100.0, (bool success) =>
			{
			});
		}
		else if (achievementCommunicator.position.x == 3f)
		{
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQAw", 100.0, (bool success) =>
			{
			});
		}
		else if (achievementCommunicator.position.x == 4f)
		{
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQBA", 100.0, (bool success) =>
			{
			});
		}
		else if (achievementCommunicator.position.x == 5f)
		{
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQBQ", 100.0, (bool success) =>
			{
			});
		}
		else if (achievementCommunicator.position.x == 6f)
		{
			achievementCommunicator.position = new Vector3(0f, 0f, 0f);
			Social.ReportProgress("CgkI-OKsj8gQEAIQBg", 100.0, (bool success) =>
			{
			});
		}
	}
}
