using System.Collections.Generic;
using Replay;
using UnityEngine;

public class SteamTrainSoundReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private bool m_IsStarted;

	private ReplayManager m_Manager;

	private bool[] m_BrakingStatuses;

	private SteamTrainSoundTrigger m_SteamTrainSoundTrigger;

	private bool m_IsBraking;

	private void Awake()
	{
		GreenBehaviour.AddIGreenBehaviour(this);
	}

	protected void OnDestroy()
	{
		GreenBehaviour.RemoveIGreenBehaviour(this);
	}

	private void Start()
	{
		m_IsStarted = true;
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_BrakingStatuses = new bool[GlobalVariables.kReplayFixUpdateLength];
		m_SteamTrainSoundTrigger = GetComponent<SteamTrainSoundTrigger>();
	}

	private bool ReplayRecordLogic<T>(IList<T> records, T value)
	{
		if (m_Manager.isReplaying)
		{
			return false;
		}
		records[m_Manager.recordIdx] = value;
		return true;
	}

	private void GreenFixedUpdate()
	{
		if (m_IsStarted)
		{
			SteamTrainLogic();
		}
	}

	private void SteamTrainLogic()
	{
		if (!ReplayRecordLogic(m_BrakingStatuses, m_SteamTrainSoundTrigger.isBraking))
		{
			m_IsBraking = m_BrakingStatuses[m_Manager.replayCurIdx];
			m_SteamTrainSoundTrigger.UpdateBrakingStatus(m_IsBraking);
		}
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		if (m_IsStarted)
		{
			GreenFixedUpdate();
		}
	}
}
