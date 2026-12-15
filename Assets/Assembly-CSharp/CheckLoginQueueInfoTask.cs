using System;
using System.Timers;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

public class CheckLoginQueueInfoTask
{
	private Timer m_Timer = null;

	private Action<JObject> m_Callback;

	private bool m_Started = false;

	private int m_MaxRetryTimes = 3;

	private int m_RetryTimes = 0;

	public void Start(Action<JObject> callback)
	{
		if (!m_Started)
		{
			m_Started = true;
			m_Callback = callback;
			m_Timer = new Timer();
			m_Timer.Interval = 30000.0;
			m_Timer.AutoReset = true;
			m_Timer.Elapsed += Check;
			m_Timer.Start();
		}
	}

	public void Stop()
	{
		m_Started = false;
		ResetRetryTimes();
		if (m_Timer != null)
		{
			m_Timer.Stop();
		}
	}

	public bool IsStarted()
	{
		return m_Started;
	}

	public bool CanContinue()
	{
		return m_RetryTimes + 1 <= m_MaxRetryTimes;
	}

	public void Continue()
	{
		m_RetryTimes++;
		if (m_RetryTimes > m_MaxRetryTimes)
		{
			Stop();
		}
	}

	private void ResetRetryTimes()
	{
		m_RetryTimes = 0;
	}

	private void Check(object resource, ElapsedEventArgs e)
	{
		Debug.LogFormat("Check queue info");
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(delegate
		{
			AwsLambdaClient.singleton.AuthByQueueTicket(m_Callback);
		});
	}
}
