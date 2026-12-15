using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IchibanTickDisplay : MonoBehaviour
{
	public RectTransform team1Bar;

	public RectTransform team2Bar;

	public Image countDownImage;

	public List<RectTransform> soloTeamBars;

	public GameObject teamModeRoot;

	public GameObject soloModeRoot;

	private IchibanVarGameController controller;

	private void Start()
	{
		controller = IchibanVarGameController.singleton;
		if (IchibanVarGameController.singleton.gameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode)
		{
			soloModeRoot.transform.localScale = Vector3.zero;
			team1Bar.sizeDelta = new Vector2(0f, team1Bar.sizeDelta.y);
			team2Bar.sizeDelta = new Vector2(0f, team2Bar.sizeDelta.y);
			return;
		}
		teamModeRoot.transform.localScale = Vector3.zero;
		for (int i = 0; i < soloTeamBars.Count; i++)
		{
			soloTeamBars[i].sizeDelta = new Vector2(0f, soloTeamBars[i].sizeDelta.y);
		}
	}

	private void Update()
	{
		if (IchibanVarGameController.singleton.gameModeType == GlobalVariables.GameModeType.CaptureTheFlagTeamMode)
		{
			if (team1Bar.sizeDelta.x < (float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) / controller.scoreToWin * 150f)
			{
				team1Bar.sizeDelta += new Vector2(Time.deltaTime * 20f, 0f);
			}
			if (team2Bar.sizeDelta.x < (float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) / controller.scoreToWin * 150f)
			{
				team2Bar.sizeDelta += new Vector2(Time.deltaTime * 20f, 0f);
			}
		}
		else
		{
			for (int i = 0; i < soloTeamBars.Count; i++)
			{
				if (soloTeamBars[i].sizeDelta.x < (float)SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(i + 1) / controller.scoreToWin * 150f)
				{
					soloTeamBars[i].sizeDelta += new Vector2(Time.deltaTime * 20f, 0f);
				}
			}
		}
		countDownImage.fillAmount = controller.gameTimePassed % controller.tickingInterval;
	}
}
