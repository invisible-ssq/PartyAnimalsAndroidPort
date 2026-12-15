using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class GameTeamScoreUiRoot : MonoBehaviour, TeamScoreManager.ITeamScoreChangedCallbacks
{
	public Text team1Text;

	public Text team2Text;

	private void Start()
	{
		team1Text.color = GlobalVariables.kTeam1Color;
		team2Text.color = GlobalVariables.kTeam2Color;
		team1Text.text = Mathf.Max(0, SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1)).ToString();
		team2Text.text = Mathf.Max(0, SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2)).ToString();
		SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreChangedCallbacks(this);
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreChangedCallbacks(this);
		}
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		switch (teamIndex)
		{
		case 1:
			team1Text.text = Mathf.Max(0, score).ToString();
			break;
		case 2:
			team2Text.text = Mathf.Max(0, score).ToString();
			break;
		}
	}
}
