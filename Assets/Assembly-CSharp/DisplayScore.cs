using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DisplayScore : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks, TeamScoreManager.ITeamScoreChangedCallbacks
{
	private void Start()
	{
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		base.transform.parent.localScale = Vector3.zero;
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		StartCoroutine(UpdateScore());
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			base.transform.parent.localScale = Vector3.one;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	private IEnumerator UpdateScore()
	{
		yield return new WaitForSeconds(0.3f);
		int team1Score = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1);
		int team2Score = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2);
		if (SceneManager.GetActiveScene().name.StartsWith("CTF") && SingletonMonoBehaviour<GameConfigManager>.singleton.modeForCtf == 0)
		{
			GetComponent<Text>().text = "Team1  " + ScoreToStars(team1Score) + "   " + ScoreToStars(team2Score) + "  Team2";
		}
		else
		{
			GetComponent<Text>().text = "Team1  " + team1Score + " - " + team2Score + "  Team2";
		}
	}

	private string ScoreToStars(int score)
	{
		switch (score)
		{
		case 0:
			return "-  - ";
		case 1:
			return "○ - ";
		case 2:
			return "○ ○";
		default:
			Debug.LogError("Exceed max score");
			return null;
		}
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		StartCoroutine(UpdateScore());
	}
}
