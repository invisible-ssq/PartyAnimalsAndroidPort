using System.Collections.Generic;
using Character;
using Recreate.Scripts.Core.Managers;
using UnityEngine;

namespace DefaultNamespace;

public class CharacterSmHelper : MonoBehaviour, MainController.IReadyToPlayChangedCallbacks
{
	private List<int> m_StaminaBuf;

	private List<int> m_HealthForDisplayBuf;

	private List<MainController.EyeState> m_EyeStateBuf;

	private MainController m_MainController;

	private HeoSlowMotionManager m_SmManager;

	private CharacterNetworkEntity m_NetworkEntity;

	private bool m_ReadyToPlay;

	private bool m_IsStarted;

	private void Awake()
	{
		m_SmManager = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton;
		if (!BoltNetwork.isRunning || BoltNetwork.isServer || m_SmManager == null)
		{
			Object.Destroy(this);
			return;
		}
		m_StaminaBuf = new List<int>();
		m_HealthForDisplayBuf = new List<int>();
		m_EyeStateBuf = new List<MainController.EyeState>();
	}

	private void Start()
	{
		m_IsStarted = true;
		m_MainController = GetComponent<MainController>();
		m_NetworkEntity = GetComponent<CharacterNetworkEntity>();
		m_ReadyToPlay = m_MainController.readyToPlay;
		m_MainController.AddReadyToPlayChangedCallback(this);
	}

	private void FixedUpdate()
	{
		if (!m_IsStarted || !m_ReadyToPlay)
		{
			return;
		}
		if (m_SmManager.isJustSwitched)
		{
			OnSmSwitched();
		}
		if (!m_SmManager.isSlowMotion)
		{
			return;
		}
		if (m_StaminaBuf.Count == 0)
		{
			Debug.LogFormat("[CharacterSmHelper] add fake slow motion data on {0}", base.name);
			for (int i = 0; (float)i <= m_SmManager.smPlayCount; i++)
			{
				m_StaminaBuf.Add(200);
				m_HealthForDisplayBuf.Add(200);
				m_EyeStateBuf.Add(MainController.EyeState.Normal);
			}
		}
		m_StaminaBuf.Add(m_NetworkEntity.state.Power);
		m_HealthForDisplayBuf.Add(m_NetworkEntity.state.healthForDisplay);
		m_EyeStateBuf.Add((MainController.EyeState)m_NetworkEntity.state.eyeState);
		int playIdx = m_SmManager.playIdx;
		if (playIdx < m_StaminaBuf.Count - 1)
		{
			m_MainController.powerForDisplay = m_StaminaBuf[playIdx];
			m_MainController.healthForDisplay = m_HealthForDisplayBuf[playIdx];
			m_MainController.eyeState = m_EyeStateBuf[playIdx];
		}
	}

	private void OnDestroy()
	{
		if (m_MainController != null)
		{
			m_MainController.RemoveReadyToPlayChangedCallback(this);
		}
	}

	private void OnSmSwitched()
	{
		if (m_SmManager.isSlowMotion)
		{
			m_StaminaBuf.Clear();
			m_HealthForDisplayBuf.Clear();
			m_EyeStateBuf.Clear();
			m_StaminaBuf.Add(m_MainController.powerForDisplay);
			m_HealthForDisplayBuf.Add(m_MainController.healthForDisplay);
			m_EyeStateBuf.Add(m_MainController.eyeState);
		}
		else
		{
			m_NetworkEntity.ResetStateValue();
		}
		m_NetworkEntity.disableSyncForSloMotion = m_SmManager.isSlowMotion;
	}

	void MainController.IReadyToPlayChangedCallbacks.OnReadyToPlayChanged(MainController mainController, bool readyToPlay)
	{
		m_ReadyToPlay = readyToPlay;
	}
}
