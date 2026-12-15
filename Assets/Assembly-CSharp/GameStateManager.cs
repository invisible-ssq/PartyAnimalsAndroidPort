using System.Collections.Generic;
using UnityEngine;

public class GameStateManager : SingletonMonoBehaviour<GameStateManager>
{
	public enum GameState
	{
		Unknown,
		CountingDown30,
		CountingDown15,
		CountingDown5,
		TeleportCharacters,
		Ongoing,
		WinnerGenerated,
		Ending,
		ReloadScene
	}

	public enum RoundState
	{
		Ending,
		Fighting
	}

	public interface IGamePhaseChangeCallBacks
	{
		void RoundStateChangeCallBack(RoundState roundState);

		void GameStateChangeCallBack(GameState gameState);
	}

	private GameState m_CurrentGameState = GameState.Unknown;

	private RoundState m_CurrentRoundState = RoundState.Ending;

	private HashSet<IGamePhaseChangeCallBacks> m_GamePhaseChangeCallBackses = new HashSet<IGamePhaseChangeCallBacks>();

	public int currentRoundIndex { get; set; }

	public GameState currentGameState
	{
		get
		{
			return m_CurrentGameState;
		}
		set
		{
			if (m_CurrentGameState == value)
			{
				return;
			}
			m_CurrentGameState = value;
			Debug.LogFormat("[GameStateManager] new currentGameState:{0}", m_CurrentGameState);
			foreach (IGamePhaseChangeCallBacks gamePhaseChangeCallBackse in m_GamePhaseChangeCallBackses)
			{
				gamePhaseChangeCallBackse.GameStateChangeCallBack(m_CurrentGameState);
			}
		}
	}

	public RoundState currentRoundState
	{
		get
		{
			return m_CurrentRoundState;
		}
		set
		{
			if (m_CurrentRoundState == value)
			{
				return;
			}
			m_CurrentRoundState = value;
			foreach (IGamePhaseChangeCallBacks gamePhaseChangeCallBackse in m_GamePhaseChangeCallBackses)
			{
				gamePhaseChangeCallBackse.RoundStateChangeCallBack(m_CurrentRoundState);
			}
			Debug.LogFormat("[GameStateManager] new currentRoundState value:{0}", m_CurrentRoundState);
		}
	}

	public float startRoundTime { get; set; }

	private void Start()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			currentGameState = GameState.Ongoing;
			currentRoundState = RoundState.Fighting;
		}
	}

	public void AddPhaseChangeCallbacks(IGamePhaseChangeCallBacks callbacks)
	{
		m_GamePhaseChangeCallBackses.Add(callbacks);
	}

	public void RemovePhaseChangeCallbacks(IGamePhaseChangeCallBacks callbacks)
	{
		m_GamePhaseChangeCallBackses.Remove(callbacks);
	}

	public void StartRound()
	{
		startRoundTime = Time.realtimeSinceStartup;
		currentRoundIndex++;
		currentRoundState = RoundState.Fighting;
	}

	public void EndRound()
	{
		currentRoundState = RoundState.Ending;
	}

	protected override void OnDestroy()
	{
		Debug.LogFormat("[GameStateManager] OnDestroy");
		base.OnDestroy();
		m_GamePhaseChangeCallBackses.Clear();
	}
}
