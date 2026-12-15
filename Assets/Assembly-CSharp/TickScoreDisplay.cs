using System;
using UnityEngine;
using UnityEngine.UI;

public class TickScoreDisplay : MonoBehaviour
{
	public ScrambleTurnInPoint team1TurnIn;

	public ScrambleTurnInPoint team2TurnIn;

	public RectTransform team1Bar;

	public RectTransform team2Bar;

	public Text team1Count;

	public Text team2Count;

	public Image countDownTimer;

	public Image waitTimer;

	private ScrambleGameController controller;

	private void Start()
	{
		controller = ScrambleGameController.singleton;
		team1Bar.sizeDelta = new Vector2(0f, team1Bar.sizeDelta.y);
		team2Bar.sizeDelta = new Vector2(0f, team1Bar.sizeDelta.y);
		team1TurnIn = GameObject.Find("Team1TurnInPoint").GetComponent<ScrambleTurnInPoint>();
		team2TurnIn = GameObject.Find("Team2TurnInPoint").GetComponent<ScrambleTurnInPoint>();
	}

	private void Update()
	{
		try
		{
			if (team1Bar.sizeDelta.x < (float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) / 100f * 150f && team1Bar.sizeDelta.x < 150f)
			{
				team1Bar.sizeDelta += new Vector2(Time.deltaTime * 20f, 0f);
			}
			if (team2Bar.sizeDelta.x < (float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) / 100f * 150f && team2Bar.sizeDelta.x < 150f)
			{
				team2Bar.sizeDelta += new Vector2(Time.deltaTime * 20f, 0f);
			}
			team1Count.text = team1TurnIn.scoreCount.ToString();
			team2Count.text = team2TurnIn.scoreCount.ToString();
			countDownTimer.fillAmount = controller.m_tickTimer / controller.tickingInterval;
			waitTimer.fillAmount = controller.m_waitTimer / controller.respawnCubesCd;
		}
		catch (NullReferenceException)
		{
		}
	}
}
