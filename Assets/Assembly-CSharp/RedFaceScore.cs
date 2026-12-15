using Character;
using UnityEngine;

public class RedFaceScore : MonoBehaviour
{
	private void Update()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= 100)
		{
			ScrambleGameController.singleton.TeamWin(1);
		}
		else if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= 100)
		{
			ScrambleGameController.singleton.TeamWin(2);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.name.StartsWith("Cylinder") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (other.GetComponentInParent<MainController>().teamIndex == 1)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 5);
			}
			if (other.GetComponentInParent<MainController>().teamIndex == 2)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 5);
			}
		}
	}
}
