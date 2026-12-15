using Replay;
using UnityEngine;

public class GameControllerReplayHelper : MonoBehaviour
{
	private ReplayManager m_Manager;

	private bool m_IsLastFixedUpdateInReplaying;

	private bool m_IsStarted;

	private void Start()
	{
		m_Manager = SingletonMonoBehaviour<ReplayManager>.singleton;
		m_IsStarted = true;
		if (m_Manager == null || !m_Manager.gameObject.activeSelf)
		{
			Object.Destroy(this);
		}
	}

	private void FixedUpdate()
	{
		if (!m_IsStarted)
		{
			return;
		}
		if (m_IsLastFixedUpdateInReplaying != m_Manager.isReplaying)
		{
			if (m_Manager.isReplaying)
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.Sleep();
			}
			else
			{
				SingletonMonoBehaviour<BaseGameController>.singleton.WakeUp();
			}
		}
		m_IsLastFixedUpdateInReplaying = m_Manager.isReplaying;
	}
}
