using System.Collections.Generic;
using UnityEngine;

namespace Replay;

public class MissileSystemReplayHelper : MonoBehaviour, GreenBehaviour.IGreenBehaviour
{
	private bool m_IsStarted;

	private bool m_IsLastFixedUpdateInReplaying;

	private ReplayManager m_Manager;

	private MissileSystem m_MissileSystem;

	private MissileSystem.CoverStatus[] m_CurrentCoverStatuses;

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
		m_MissileSystem = GetComponent<MissileSystem>();
		m_CurrentCoverStatuses = new MissileSystem.CoverStatus[GlobalVariables.kReplayFixUpdateLength];
	}

	private void Update()
	{
		if (!m_IsStarted)
		{
			return;
		}
		if (m_Manager == null)
		{
			m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
			return;
		}
		if (m_IsLastFixedUpdateInReplaying != m_Manager.isReplaying)
		{
			if (m_Manager.isReplaying)
			{
				m_MissileSystem.isReplaying = true;
			}
			else
			{
				m_MissileSystem.isReplaying = false;
			}
		}
		m_IsLastFixedUpdateInReplaying = m_Manager.isReplaying;
	}

	private void GreenFixedUpdate()
	{
		if (m_IsStarted)
		{
			MissileSystemLogic();
		}
	}

	private void MissileSystemLogic()
	{
		if (ReplayRecordLogic(m_CurrentCoverStatuses, m_MissileSystem.currentCoverStatus))
		{
			return;
		}
		m_MissileSystem.currentCoverStatus = m_CurrentCoverStatuses[m_Manager.replayCurIdx];
		switch (m_MissileSystem.currentCoverStatus)
		{
		case MissileSystem.CoverStatus.Opening:
		case MissileSystem.CoverStatus.Relifting:
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				m_MissileSystem.UpdateOpenCoverSound();
			}
			break;
		case MissileSystem.CoverStatus.Closing:
		case MissileSystem.CoverStatus.Smashing:
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				m_MissileSystem.UpdateCloseCoverSound();
			}
			break;
		case MissileSystem.CoverStatus.Holding:
			break;
		}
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

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
