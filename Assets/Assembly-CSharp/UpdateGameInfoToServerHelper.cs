using System.Timers;
using Assets.Recreate.Scripts.Network.OrchestratorAgent.Lambda;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

public class UpdateGameInfoToServerHelper
{
	private Timer m_Timer;

	public UpdateGameInfoToServerHelper()
	{
		m_Timer = new Timer
		{
			Interval = 240000.0
		};
		m_Timer.Elapsed += StartOne;
		m_Timer.AutoReset = true;
	}

	~UpdateGameInfoToServerHelper()
	{
		Debug.LogFormat("~UpdateGameInfoToServerHelper");
		if (m_Timer != null)
		{
			m_Timer.Stop();
		}
	}

	public void Stop()
	{
		Debug.LogFormat("UpdateGameInfoToServerHelper: stop");
		if (m_Timer != null)
		{
			m_Timer.Stop();
		}
	}

	public void Start()
	{
		Debug.LogFormat("UpdateGameInfoToServerHelper: start");
		StartOne(null, null);
		m_Timer.Start();
	}

	private void StartOne(object resource, ElapsedEventArgs e)
	{
		AwsLambdaClientForServer.singleton.UpdateGameSession(ServerAgent.singleton.heoGameProperty, delegate(bool success)
		{
			Debug.LogFormat("UpdateGameInfoToServerHelper.StartOne: {0}", success);
		});
	}
}
