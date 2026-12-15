using Replay;
using UnityEngine;

public class PPReplayHelper : MonoBehaviour
{
	private ReplayManagerNetworkEntity m_ReplayManagerEntity;

	private PostProcessingController m_PpController;

	private bool m_IsLastFixedUpdateInReplaying = false;

	private bool m_IsStarted = false;

	private void Start()
	{
		m_ReplayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		m_IsStarted = true;
		m_PpController = GetComponent<PostProcessingController>();
	}

	private void Update()
	{
		if (!m_IsStarted)
		{
			return;
		}
		if (m_ReplayManagerEntity == null)
		{
			m_ReplayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		}
		if (!(m_ReplayManagerEntity != null))
		{
			return;
		}
		if (m_IsLastFixedUpdateInReplaying != m_ReplayManagerEntity.isServerReplaying)
		{
			if (m_ReplayManagerEntity.isServerReplaying)
			{
				m_PpController.enabled = false;
				m_PpController.ResetPpEffect();
			}
			else
			{
				m_PpController.enabled = true;
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ending)
				{
					m_PpController.InstantSetExposure(-6f);
				}
			}
		}
		m_IsLastFixedUpdateInReplaying = m_ReplayManagerEntity.isServerReplaying;
	}
}
