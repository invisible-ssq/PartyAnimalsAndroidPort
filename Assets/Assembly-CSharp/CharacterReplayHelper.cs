using Character;
using Replay;
using UnityEngine;

public class CharacterReplayHelper : MonoBehaviour, MainController.IReadyToPlayChangedCallbacks, GreenBehaviour.IGreenBehaviour, ReplayManager.IExitReplayVideoCallbacks
{
	private ReplayManager m_Manager;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private CharacterStates m_States;

	private CharacterNetworkEntity m_NetworkEntity;

	private int[] m_HealthsForNetwork;

	private int[] m_StaminasForNetwork;

	private int[] m_DizzyForNetwork;

	private bool[] m_IsConsciousArray;

	private CharacterStates.KilledBy[] m_KilledBys;

	private MainController.EyeState[] m_EyeStates;

	private MainController m_MainController;

	private KdaForPlayer m_KdaForPlayer;

	private byte[] m_buffMasks;

	private bool m_IsAutoSlowRequested = false;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
		m_MainController = GetComponent<MainController>();
		m_MainController.AddReadyToPlayChangedCallback(this);
		m_KdaForPlayer = GetComponent<KdaForPlayer>();
	}

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_NetworkEntity = base.gameObject.GetComponent<CharacterNetworkEntity>();
		m_States = base.gameObject.GetComponent<CharacterStates>();
		m_IsStarted = true;
		if (m_States == null)
		{
			Debug.LogError("No CharacterStates is found!");
			Object.Destroy(this);
			return;
		}
		if (m_Manager == null || !m_Manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
			return;
		}
		m_KilledBys = new CharacterStates.KilledBy[GlobalVariables.kReplayFixUpdateLength];
		m_HealthsForNetwork = new int[GlobalVariables.kReplayFixUpdateLength];
		m_StaminasForNetwork = new int[GlobalVariables.kReplayFixUpdateLength];
		m_DizzyForNetwork = new int[GlobalVariables.kReplayFixUpdateLength];
		m_IsConsciousArray = new bool[GlobalVariables.kReplayFixUpdateLength];
		m_EyeStates = new MainController.EyeState[GlobalVariables.kReplayFixUpdateLength];
		m_buffMasks = new byte[GlobalVariables.kReplayFixUpdateLength];
		m_Manager.AddExitReplayVideoCallbacks(this);
	}

	private void OnReplayStateSwitched()
	{
		if (m_Manager.isReplaying)
		{
			if (BoltNetwork.isClient)
			{
				m_NetworkEntity.DisableSyncC();
				m_MainController.DisableInput();
			}
			m_IsAutoSlowRequested = false;
			m_KdaForPlayer.enableRecordKillNumber = false;
			return;
		}
		m_KdaForPlayer.enableRecordKillNumber = true;
		m_MainController.healthForDisplay = Mathf.Clamp(Mathf.CeilToInt(m_MainController.characterStates.Health * 200f), 0, 1000);
		m_MainController.powerForDisplay = Mathf.Clamp(Mathf.CeilToInt(m_MainController.characterStates.Power * 200f), 0, 1000);
		m_MainController.dizzyForDisplay = Mathf.Clamp(Mathf.CeilToInt(m_MainController.characterStates.dizzy * 10f), -100, 100);
		if (BoltNetwork.isClient)
		{
			m_Manager.MarkReplayStartPoint();
			m_MainController.EnableInput();
			if (m_NetworkEntity != null)
			{
				m_NetworkEntity.ResetStateValue();
			}
		}
	}

	private void GreenFixedUpdate()
	{
		if (!m_IsStarted)
		{
			return;
		}
		if (m_IsLastFixedUpdateInReplaying != m_Manager.isReplaying)
		{
			OnReplayStateSwitched();
		}
		m_IsLastFixedUpdateInReplaying = m_Manager.isReplaying;
		if (m_Manager.isReplaying)
		{
			if (m_MainController.readyToPlay)
			{
				m_MainController.healthForDisplay = m_HealthsForNetwork[m_Manager.replayCurIdx];
				m_MainController.powerForDisplay = m_StaminasForNetwork[m_Manager.replayCurIdx];
				m_MainController.dizzyForDisplay = m_DizzyForNetwork[m_Manager.replayCurIdx];
				m_MainController.isConscious = m_IsConsciousArray[m_Manager.replayCurIdx];
				m_MainController.eyeState = m_EyeStates[m_Manager.replayCurIdx];
				m_MainController.buffMask = m_buffMasks[m_Manager.replayCurIdx];
				if (!m_IsAutoSlowRequested && ShouldSlowDownReplay())
				{
					m_IsAutoSlowRequested = true;
					m_Manager.StartAutoSlowReplay();
				}
			}
		}
		else
		{
			m_KilledBys[m_Manager.recordIdx] = m_States.KilledByWhat;
			m_HealthsForNetwork[m_Manager.recordIdx] = m_MainController.healthForDisplay;
			m_StaminasForNetwork[m_Manager.recordIdx] = m_MainController.powerForDisplay;
			m_DizzyForNetwork[m_Manager.recordIdx] = m_MainController.dizzyForDisplay;
			m_IsConsciousArray[m_Manager.recordIdx] = m_MainController.isConscious;
			m_EyeStates[m_Manager.recordIdx] = m_MainController.eyeState;
			m_buffMasks[m_Manager.recordIdx] = m_MainController.buffMask;
		}
	}

	private void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
		m_MainController.RemoveReadyToPlayChangedCallback(this);
		if (m_Manager != null)
		{
			m_Manager.RemoveExitReplayVideoCallbacks(this);
		}
	}

	private void AddReplayHelperToRigibodys()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			GameObject gameObject = base.transform.GetChild(i).gameObject;
			Rigidbody component = gameObject.GetComponent<Rigidbody>();
			if (component != null)
			{
				gameObject.AddComponent<TransformReplayHelper>();
			}
		}
	}

	private bool ShouldSlowDownReplay()
	{
		int num = m_Manager.replayNextIdx + 95;
		if (m_Manager.replayNextIdx < m_Manager.recordIdx && num >= m_Manager.recordIdx)
		{
			return false;
		}
		num -= GlobalVariables.kReplayFixUpdateLength;
		if (m_Manager.replayNextIdx > m_Manager.recordIdx && num > m_Manager.recordIdx)
		{
			return false;
		}
		if (num < 0)
		{
			num += GlobalVariables.kReplayFixUpdateLength;
		}
		int num2 = num - 1;
		if (num2 < 0)
		{
			num2 += GlobalVariables.kReplayFixUpdateLength;
		}
		return (m_HealthsForNetwork[num2] > 0 && m_HealthsForNetwork[num] <= 0 && m_KilledBys[num] != CharacterStates.KilledBy.KnockOut) || (m_DizzyForNetwork[num] <= 0 && m_DizzyForNetwork[num2] > 0);
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		if (readyToPlay && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			AddReplayHelperToRigibodys();
			base.gameObject.AddComponent<TransformReplayHelper>();
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}

	void ReplayManager.IExitReplayVideoCallbacks.OnExitReplayVideoStart()
	{
	}

	void ReplayManager.IExitReplayVideoCallbacks.OnExitReplayVideoFullScreen()
	{
		if (BoltNetwork.isClient && m_Manager.isReplaying && m_Manager.isEndVideoInProgress && m_Manager.isVideoFullScreen && !m_NetworkEntity.IsSyncing())
		{
			m_Manager.EnableReplay();
			m_Manager.EnableRecord();
			m_NetworkEntity.EnableSyncC();
		}
	}

	void ReplayManager.IExitReplayVideoCallbacks.OnExitReplayVideoEnd()
	{
	}
}
