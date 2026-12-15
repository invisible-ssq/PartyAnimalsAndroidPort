using System.Collections;
using Replay;
using UnityEngine;

public class CtfRoundBasedGameController : CtfGameControllerRoot
{
	protected override void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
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
		if (m_TeamTurnedInFlagLastFrame == Team.Unknown || SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState != GameStateManager.RoundState.Fighting)
		{
			return;
		}
		SingletonMonoBehaviour<GameStateManager>.singleton.EndRound();
		if (m_TeamTurnedInFlagLastFrame == Team.Team1)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(1, 1);
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(1) >= numRounds)
			{
				m_GameShouldEnd = true;
				base.winnerTeamIndex = 1;
			}
		}
		else if (m_TeamTurnedInFlagLastFrame == Team.Team2)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScore(2, 1);
			if (SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(2) >= numRounds)
			{
				m_GameShouldEnd = true;
				base.winnerTeamIndex = 2;
			}
		}
		if (!m_GameShouldEnd)
		{
			StartCoroutine(StartNewRound());
		}
		m_TeamTurnedInFlagLastFrame = Team.Unknown;
	}

	public override IEnumerator StartNewRound()
	{
		SingletonMonoBehaviour<ReplayManager>.singleton.RequestReplay();
		yield return new WaitForSeconds(3f);
		while (SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			yield return null;
		}
		yield return null;
		yield return new WaitForSeconds(2f);
		SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundState = GameStateManager.RoundState.Fighting;
		yield return null;
	}

	protected override int GetScoreToWin()
	{
		return numRounds;
	}
}
