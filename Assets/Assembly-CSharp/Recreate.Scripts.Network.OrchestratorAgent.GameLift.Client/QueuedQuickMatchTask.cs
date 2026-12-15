using System;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class QueuedQuickMatchTask
{
	private QuickMatchTask m_CurrentTask = null;

	private bool m_NeedNextTask = false;

	private Action<StartQuickMatchResult> m_CurrentTaskCallback = null;

	private Action<StartQuickMatchResult> m_NextTaskCallback = null;

	public void StartQuickMatch(Action<StartQuickMatchResult> callback)
	{
		if (m_NeedNextTask)
		{
			Debug.LogFormat("QueuedQuickMatchTask.StartQuickMatch: already has pending task");
			m_NextTaskCallback = callback;
		}
		else if (m_CurrentTask == null || !m_CurrentTask.isProcessing)
		{
			m_CurrentTaskCallback = callback;
			m_CurrentTask = new QuickMatchTask(QuickMatchResultHandler);
			m_CurrentTask.StartQuickMatch();
		}
		else
		{
			Debug.LogFormat("QueuedQuickMatchTask.StartQuickMatch: pending task");
			m_NeedNextTask = true;
			m_NextTaskCallback = callback;
		}
	}

	public void RestartQuickMatch()
	{
		m_CurrentTaskCallback = m_NextTaskCallback;
		m_CurrentTask = new QuickMatchTask(QuickMatchResultHandler);
		m_CurrentTask.StartQuickMatch();
	}

	private void QuickMatchResultHandler(StartQuickMatchResult result)
	{
		if (m_CurrentTask.isProcessing)
		{
			if (m_CurrentTask.status == QuickMatchResult.Status.Cancelled)
			{
				m_CurrentTaskCallback?.Invoke(result);
				return;
			}
			Debug.LogErrorFormat("QueuedQuickMatchTask.QuickMatchResultHandler: bad status while current task is processing = {0}", m_CurrentTask.status);
			return;
		}
		if (m_CurrentTask.status != QuickMatchResult.Status.Cancelled)
		{
			m_CurrentTaskCallback?.Invoke(result);
		}
		if (m_NeedNextTask)
		{
			m_NeedNextTask = false;
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(RestartQuickMatch);
		}
		else
		{
			m_CurrentTask = null;
			m_CurrentTaskCallback = null;
		}
	}

	public void CancelQuickMatch()
	{
		if (m_NeedNextTask)
		{
			m_NeedNextTask = false;
		}
		if (m_CurrentTask == null)
		{
			Debug.LogFormat("QueuedQuickMatchTask.StartQuickMatch: no current task");
		}
		else
		{
			m_CurrentTask.CancelQuickMatch();
		}
	}
}
