using Character;
using UnityEngine;

public class HarvesterTrigger : MonoBehaviour
{
	public int playCount = 0;

	public GameObject harvester;

	private void Update()
	{
		if (playCount < 2 || GetComponent<Pull>().timer <= 0f)
		{
			harvester.SetActive(value: true);
		}
		else
		{
			harvester.SetActive(value: false);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Ending)
		{
			GetComponent<Pull>().forcepowerPlayer = 300f;
			GetComponent<Pull>().timer = 180f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			playCount++;
			other.GetComponentInParent<MainController>().SetInvincible(InvincibleState.ForceInvincible, isInvincible: true);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other != null && other.name.StartsWith("GreenHip"))
		{
			playCount--;
		}
	}
}
