using Character;
using UnityEngine;

public class SubwayScore : MonoBehaviour
{
	public int teamIndex;

	private void Update()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= 80)
		{
			ScrambleGameController.singleton.TeamWin(1);
		}
		else if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= 80)
		{
			ScrambleGameController.singleton.TeamWin(2);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.name.StartsWith("GreenHip") || SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		if (teamIndex == 2)
		{
			if (other.GetComponentInParent<MainController>().teamIndex == 1)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 10);
			}
			if (other.GetComponentInParent<MainController>().teamIndex == 2)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 10);
			}
		}
		else if (teamIndex == 1)
		{
			if (other.GetComponentInParent<MainController>().teamIndex == 1)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 10);
			}
			if (other.GetComponentInParent<MainController>().teamIndex == 2)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 10);
			}
		}
	}
}
