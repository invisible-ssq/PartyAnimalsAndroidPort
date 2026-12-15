using UnityEngine;

namespace Replay;

public class AnimatorReplayHelper : MonoBehaviour
{
	private Animator m_Animator;

	private ReplayManagerNetworkEntity m_ReplayManagerEntity;

	private bool m_IsLastFixedUpdateInReplaying = false;

	private bool m_IsStarted = false;

	private void Start()
	{
		m_ReplayManagerEntity = ReplayManagerNetworkEntity.GetReplayManagerEntity();
		m_IsStarted = true;
		m_Animator = GetComponent<Animator>();
		if (m_Animator == null)
		{
			Debug.LogError("No animator component but an AnimatorReplayHelper is attached.");
		}
	}

	private void Update()
	{
		if (!m_IsStarted || m_Animator == null)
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
		if (m_IsLastFixedUpdateInReplaying != m_ReplayManagerEntity.isServerReplayingOrLocalReplaying)
		{
			if (m_ReplayManagerEntity.isServerReplayingOrLocalReplaying)
			{
				PauseAnimator();
			}
			else
			{
				ResumeAnimator();
			}
		}
		m_IsLastFixedUpdateInReplaying = m_ReplayManagerEntity.isServerReplayingOrLocalReplaying;
	}

	private void PauseAnimator()
	{
		m_Animator.enabled = false;
	}

	private void ResumeAnimator()
	{
		m_Animator.enabled = true;
	}
}
