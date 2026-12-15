using System.Collections.Generic;
using Character;
using UnityEngine.SceneManagement;

public class PlayerMatchRecord : SingletonMonoBehaviour<PlayerMatchRecord>, GameStateManager.IGamePhaseChangeCallBacks
{
	private Dictionary<string, MatchRecord> m_AllRecords;

	private MatchResult m_LastMatchResult;

	public MatchResult lastMatchResult => m_LastMatchResult;

	private void Start()
	{
		SceneManager.sceneLoaded += SceneLoaded;
	}

	private void SceneLoaded(Scene arg0, LoadSceneMode arg1)
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	protected override void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ongoing)
		{
			m_LastMatchResult = MatchResult.Unfinished;
		}
		if (gameState == GameStateManager.GameState.Ending)
		{
			List<MainController> allControlledCharacters = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters;
			if (allControlledCharacters != null && allControlledCharacters.Count > 0)
			{
				m_LastMatchResult = SingletonMonoBehaviour<BaseGameController>.singleton.GetPlayerResult(allControlledCharacters[0]);
			}
		}
	}
}
