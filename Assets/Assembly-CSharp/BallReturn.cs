using UnityEngine;

public class BallReturn : MonoBehaviour
{
	public GameObject ball;

	public float timer = 120f;

	private void Start()
	{
	}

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
		timer -= Time.deltaTime;
		if (timer <= 0f)
		{
			ball.SetActive(value: true);
		}
	}
}
