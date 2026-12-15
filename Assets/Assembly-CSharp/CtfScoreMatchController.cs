using System.Collections;
using Character;
using UnityEngine;

public class CtfScoreMatchController : CtfGameControllerRoot, MainController.IKillNumberChangedCallbacks, TeamScoreManager.ITeamScoreChangedCallbacks
{
	private int m_ScoreToWin = 12;

	protected override void Awake()
	{
		base.Awake();
		m_ScoreToWin = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CtfScoreToWin", 12);
	}

	protected override void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient || base.isSleeping)
		{
			return;
		}
		base.Update();
		if (m_GameShouldEnd && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			RestartGame();
			m_GameShouldEnd = false;
		}
		if (duckPrefab == null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.CountingDown5)
		{
			Vector3 position = GameObject.Find("FlagSpawnPos").transform.position;
			duckPrefab = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform("energyduck", "EnergyDuck", position, Quaternion.Euler(-90f, 0f, 0f));
		}
		if (m_TeamTurnedInFlagLastFrame != 0 && SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState == GameStateManager.RoundState.Fighting)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.EndRound();
			if (m_TeamTurnedInFlagLastFrame == Team.Team1)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 5);
			}
			else if (m_TeamTurnedInFlagLastFrame == Team.Team2)
			{
				SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 5);
			}
			if (!m_GameShouldEnd)
			{
				StartCoroutine(StartNewRound());
			}
			m_TeamTurnedInFlagLastFrame = Team.Unknown;
		}
	}

	protected override void OnCharacterAddedImpl(MainController mainController)
	{
		base.OnCharacterAddedImpl(mainController);
		mainController.AddKillNumberChangedCallback(this);
	}

	public override IEnumerator StartNewRound()
	{
		yield return new WaitForSeconds(0.5f);
		SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState = GameStateManager.RoundState.Fighting;
	}

	protected override int GetScoreToWin()
	{
		return m_ScoreToWin;
	}

	void MainController.IKillNumberChangedCallbacks.OnKillNumberChanged(MainController mainController, int oriKillNumber, int newKillNumber)
	{
		SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(mainController.teamIndex, newKillNumber - oriKillNumber);
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		if (score >= m_ScoreToWin)
		{
			m_GameShouldEnd = true;
			base.winnerTeamIndex = teamIndex;
		}
	}
}
