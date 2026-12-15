using System.Collections.Generic;
using Replay;
using UnityEngine;

public class OceanHeightController : NetworkBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public interface IOceanHeightChangedCallbacks
	{
		void OnOceanHeightChanged(float height);
	}

	public interface IOceanRisingCallbacks
	{
		void OnOceanRising(bool isRising);
	}

	private HashSet<IOceanHeightChangedCallbacks> m_OceanHeightChangedCallbackses = new HashSet<IOceanHeightChangedCallbacks>();

	private HashSet<IOceanRisingCallbacks> m_OceanRisingCallbackses = new HashSet<IOceanRisingCallbacks>();

	public const float kHeightScale = 0.75f;

	private float m_ElapsedTime = float.MinValue;

	private bool m_IsRising = false;

	private float m_AnimateDuration;

	private float m_DurationNormal = 0f;

	private const float kDurationOffset = 10f;

	private const float kDuration1 = 20f;

	private const float kDuration3 = 13.5f;

	private float m_StartRiseTime = 60f;

	private bool m_IsLogicDisabled = false;

	[SyncField]
	public float heightInNextFrame = 0f;

	private float m_CurrentHeight = 0f;

	private HashSet<Transform> m_RiseWithOceanSet = new HashSet<Transform>();

	public bool isRising
	{
		get
		{
			return m_IsRising;
		}
		set
		{
			if (m_IsRising == value)
			{
				return;
			}
			m_IsRising = value;
			Debug.LogFormat("[OceanHeightController] m_IsRising: {0}", m_IsRising);
			foreach (IOceanRisingCallbacks oceanRisingCallbackse in m_OceanRisingCallbackses)
			{
				oceanRisingCallbackse.OnOceanRising(m_IsRising);
			}
		}
	}

	public float currentHeight
	{
		get
		{
			return m_CurrentHeight;
		}
		set
		{
			if (m_CurrentHeight == value)
			{
				return;
			}
			float num = value - m_CurrentHeight;
			m_CurrentHeight = value;
			foreach (Transform item in m_RiseWithOceanSet)
			{
				item.position += new Vector3(0f, num * 0.75f, 0f);
			}
			foreach (IOceanHeightChangedCallbacks oceanHeightChangedCallbackse in m_OceanHeightChangedCallbackses)
			{
				oceanHeightChangedCallbackse.OnOceanHeightChanged(m_CurrentHeight);
			}
		}
	}

	public void AddOceanHeightChangeCallback(IOceanHeightChangedCallbacks callbacks)
	{
		m_OceanHeightChangedCallbackses.Add(callbacks);
	}

	public void RemoveOceanHeightChangeCallback(IOceanHeightChangedCallbacks callbacks)
	{
		m_OceanHeightChangedCallbackses.Remove(callbacks);
	}

	public void AddOceanRisingCallback(IOceanRisingCallbacks callbacks)
	{
		m_OceanRisingCallbackses.Add(callbacks);
	}

	public void RemoveOceanRisingCallback(IOceanRisingCallbacks callbacks)
	{
		m_OceanRisingCallbackses.Remove(callbacks);
	}

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			m_IsLogicDisabled = true;
		}
	}

	private void Start()
	{
		if (!m_IsLogicDisabled)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.oceanHeightController = this;
		}
		currentHeight = heightInNextFrame;
		if (m_IsLogicDisabled || SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			return;
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
		{
			m_DurationNormal = 38.25f;
			if (KMInput.GetKeyDown(KeyCode.Keypad2))
			{
				isRising = !isRising;
				if (isRising)
				{
					m_ElapsedTime = 0f;
				}
				else
				{
					m_ElapsedTime = float.MinValue;
					heightInNextFrame = 0f;
					SingletonMonoBehaviour<MissileController>.singleton.stopLaunch = false;
				}
			}
			if (isRising)
			{
				m_ElapsedTime += Time.unscaledDeltaTime;
			}
		}
		else
		{
			m_StartRiseTime = 60f * SingletonMonoBehaviour<StaticGameInfo>.singleton.currentRoomInfo.gameTimeRatio;
			m_DurationNormal = 0.5f * (SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - m_StartRiseTime - 20f - 13.5f - 10f);
			float num = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeDefault - SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
			m_ElapsedTime = num - m_StartRiseTime;
			isRising = m_ElapsedTime > 0f;
		}
		if (!(m_ElapsedTime > -10f))
		{
			return;
		}
		SingletonMonoBehaviour<MissileController>.singleton.stopLaunch = true;
		if (!(m_ElapsedTime > 0f))
		{
			return;
		}
		float elapsedTime = m_ElapsedTime;
		if (elapsedTime < 20f)
		{
			float t = elapsedTime / 20f;
			heightInNextFrame = Mathf.Lerp(0f, 5f, t);
			return;
		}
		elapsedTime -= 20f;
		if (elapsedTime < m_DurationNormal)
		{
			float t2 = elapsedTime / m_DurationNormal;
			heightInNextFrame = Mathf.Lerp(5f, 11f, t2);
			return;
		}
		elapsedTime -= m_DurationNormal;
		if (elapsedTime < 13.5f)
		{
			float t3 = elapsedTime / 13.5f;
			heightInNextFrame = Mathf.Lerp(11f, 14f, t3);
			return;
		}
		elapsedTime -= 13.5f;
		if (elapsedTime < m_DurationNormal)
		{
			float t4 = elapsedTime / m_DurationNormal;
			heightInNextFrame = Mathf.Lerp(14f, 20f, t4);
		}
		else
		{
			heightInNextFrame = 20f;
		}
	}

	private void OnDestroy()
	{
		m_OceanHeightChangedCallbackses.Clear();
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
	}

	public void AddToRiseWithOceanSet(Transform trans)
	{
		m_RiseWithOceanSet.Add(trans);
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		if (roundState == GameStateManager.RoundState.Fighting)
		{
			heightInNextFrame = 0f;
			SingletonMonoBehaviour<MissileController>.singleton.stopLaunch = false;
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}
}
