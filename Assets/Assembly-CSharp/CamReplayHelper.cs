using System.Collections.Generic;
using Character;
using Replay;
using UnityEngine;

public class CamReplayHelper : MonoBehaviour
{
	private CamTargetManager m_CamTargetManager;

	private bool m_IsReplayingLastFrame = false;

	private bool m_IsVideoFullScreen = false;

	private ReplayManagerNetworkEntity m_ReplayManagerEntity;

	private ReplayManager m_ReplayManager;

	private CameraTransformReplayHelper m_CameraTransformReplayHelper;

	public MainController mainController { get; set; }

	private void Start()
	{
		m_CamTargetManager = GetComponent<CamTargetManager>();
		m_CameraTransformReplayHelper = GetComponent<CameraTransformReplayHelper>();
	}

	private void Update()
	{
		if (m_ReplayManagerEntity == null)
		{
			m_ReplayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		}
		if (m_ReplayManager == null)
		{
			m_ReplayManager = SingletonMonoBehaviour<ReplayManager>.singleton;
		}
		bool flag = false;
		if (m_ReplayManagerEntity != null)
		{
			if (m_ReplayManagerEntity.isServerReplayingOrLocalReplaying)
			{
				if (!m_IsReplayingLastFrame)
				{
					m_CamTargetManager.isReplaying = true;
				}
			}
			else if (m_IsReplayingLastFrame)
			{
				m_CamTargetManager.isReplaying = false;
			}
			m_IsReplayingLastFrame = m_ReplayManagerEntity.isServerReplayingOrLocalReplaying;
			flag = m_IsReplayingLastFrame && !m_ReplayManagerEntity.isServerReplaying;
		}
		if (!(m_ReplayManager != null) || m_ReplayManager.isVideoFullScreen == m_IsVideoFullScreen)
		{
			return;
		}
		if (m_ReplayManager.isVideoFullScreen && SingletonMonoBehaviour<CharacterListManager>.singleton.IsAllControlledCharactersReadyToPlay())
		{
			if (m_ReplayManager.isStartVideoInProgress)
			{
				m_CamTargetManager.isReplaying = true;
				if (SingletonMonoBehaviour<ReplayRequester>.singleton.requesterMainController != null && SingletonMonoBehaviour<ReplayRequester>.singleton.requesterMainController.isSelfControlled)
				{
					List<MainController> list = new List<MainController>();
					list.Add(SingletonMonoBehaviour<ReplayRequester>.singleton.requesterMainController);
					m_CamTargetManager.SetSelfCharacterForCamera(list);
					m_CamTargetManager.BackToOverview();
				}
				else
				{
					m_CamTargetManager.BackToOverview();
				}
			}
			else if (m_ReplayManager.isEndVideoInProgress)
			{
				m_CamTargetManager.ResetSelfCharacterForCamera();
				m_CamTargetManager.isReplaying = false;
				if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode || (mainController != null && mainController.GetIsCharacterDead()))
				{
					m_CamTargetManager.BackToOverview();
				}
				else
				{
					m_CamTargetManager.LookAtSelf();
				}
			}
		}
		m_IsVideoFullScreen = m_ReplayManager.isVideoFullScreen;
	}
}
