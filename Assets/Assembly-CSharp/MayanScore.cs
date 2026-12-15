using UnityEngine;

public class MayanScore : MonoBehaviour
{
	public float countDown = 300f;

	private void Start()
	{
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			countDown -= Time.deltaTime;
		}
		if (countDown <= 0f)
		{
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) > SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2))
			{
				ProtoGameController.singleton.TeamWin(1);
			}
			else if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) < SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2))
			{
				ProtoGameController.singleton.TeamWin(2);
			}
			else if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) == SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2))
			{
				ProtoGameController.singleton.ForceEndGame();
			}
		}
	}
}
