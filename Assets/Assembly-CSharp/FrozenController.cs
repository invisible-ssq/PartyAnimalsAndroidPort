using FMOD.Studio;
using Replay;
using UnityEngine;

public class FrozenController : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	private string m_FrozenSoundId;

	private EventInstance m_EventInstance;

	private BrokenArrowGameSceneReference m_GameSceneReference;

	private YB35Frozen m_Yb35Frozen;

	private float m_ElapsedTime = 0f;

	private float m_Duration;

	private const float kFrozenDurationOffset = 60f;

	private const float kWindSpeedDurationOffset = 10f;

	private bool m_StartFreezingLocalTest;

	private float m_FrozenRadio;

	private const string kFrozenPercent = "FrozenPercent";

	private bool m_SoundCreateSucceed;

	public BrokenArrowGameSceneReference gameSceneReference
	{
		get
		{
			return m_GameSceneReference;
		}
		set
		{
			if (m_GameSceneReference != value)
			{
				m_GameSceneReference = value;
				if (m_GameSceneReference != null)
				{
					m_FrozenSoundId = m_GameSceneReference.frozenSoundId;
					m_Yb35Frozen = m_GameSceneReference.yb35Frozen;
				}
			}
		}
	}

	private void Start()
	{
		m_FrozenRadio = 0f;
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<ReplayManager>.singleton != null && SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		gameSceneReference = SingletonMonoBehaviour<GameControllerUtility>.singleton.baseGameSceneReference as BrokenArrowGameSceneReference;
		if ((bool)m_Yb35Frozen)
		{
			base.transform.position = m_Yb35Frozen.transform.position;
		}
		if (!(SingletonMonoBehaviour<BaseGameController>.singleton != null))
		{
			return;
		}
		m_ElapsedTime = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
		m_Duration = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - 60f;
		if (!(m_Yb35Frozen != null))
		{
			return;
		}
		if (m_ElapsedTime <= m_Duration)
		{
			m_FrozenRadio = m_ElapsedTime / m_Duration;
			m_Yb35Frozen.NormalizedRadius = Mathf.Lerp(1f, 0f, m_FrozenRadio);
			m_Yb35Frozen.extraWindSpeed = 0f;
			return;
		}
		m_FrozenRadio = 1f;
		m_Yb35Frozen.NormalizedRadius = 0f;
		float num = m_ElapsedTime - m_Duration;
		if (num <= 50f)
		{
			float t = (m_ElapsedTime - m_Duration) / 50f;
			m_Yb35Frozen.extraWindSpeed = Mathf.Lerp(0f, 10f, t);
		}
		else
		{
			m_Yb35Frozen.extraWindSpeed = 10f;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		if (m_SoundCreateSucceed && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(m_EventInstance, release: true);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			m_Yb35Frozen.RandomFrozenCenter();
			m_Yb35Frozen.NormalizedRadius = 1f;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
