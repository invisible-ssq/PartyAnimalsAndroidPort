using System;
using System.Collections.Generic;
using System.Timers;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

public class CheckNetworkStateHelper
{
	public enum NetworkState
	{
		Online,
		Offline
	}

	private NetworkState m_State = NetworkState.Offline;

	private readonly Action<NetworkState> m_Callback;

	private bool m_BaiduPinged = false;

	private bool m_GooglePinged = false;

	private bool m_Pinged = false;

	private Timer m_Timer;

	private Dictionary<string, string> m_DefaultHeaders = new Dictionary<string, string> { { "Accept", "*/*" } };

	public NetworkState State => m_State;

	public CheckNetworkStateHelper(Action<NetworkState> callback)
	{
		m_Callback = callback;
		m_Timer = new Timer
		{
			Interval = 10000.0
		};
		m_Timer.Elapsed += StartOnePing;
		m_Timer.AutoReset = true;
	}

	~CheckNetworkStateHelper()
	{
		Debug.LogFormat("~CheckNetworkStateHelper");
		if (m_Timer != null)
		{
			m_Timer.Stop();
		}
	}

	public void Stop()
	{
		Debug.LogFormat("CheckNetworkStateHelper: stop");
		if (m_Timer != null)
		{
			m_Timer.Stop();
		}
	}

	public void Start()
	{
		Debug.LogFormat("CheckNetworkStateHelper: start");
		StartOnePing(null, null);
		m_Timer.Start();
	}

	private void StartOnePing(object resource, ElapsedEventArgs e)
	{
		m_Pinged = false;
		m_BaiduPinged = false;
		m_GooglePinged = false;
		BestHttpRequestTask bestHttpRequestTask = new BestHttpRequestTask(new Uri("http://www.baidu.com"), m_DefaultHeaders, null, delegate(string res)
		{
			m_BaiduPinged = true;
			if (string.IsNullOrEmpty(res))
			{
				PingTaskHandler(-1L);
			}
			else
			{
				PingTaskHandler(1L);
			}
		}, printError: false, printLog: false);
		bestHttpRequestTask.SetTimeout(new TimeSpan(0, 0, 5));
		bestHttpRequestTask.Execute();
		BestHttpRequestTask bestHttpRequestTask2 = new BestHttpRequestTask(new Uri("http://www.google.com"), m_DefaultHeaders, null, delegate(string res)
		{
			m_GooglePinged = true;
			if (string.IsNullOrEmpty(res))
			{
				PingTaskHandler(-1L);
			}
			else
			{
				PingTaskHandler(1L);
			}
		}, printError: false, printLog: false);
		bestHttpRequestTask2.SetTimeout(new TimeSpan(0, 0, 5));
		bestHttpRequestTask2.Execute();
	}

	private void PingTaskHandler(long ping)
	{
		if (!m_Pinged)
		{
			if (ping > -1)
			{
				m_Pinged = true;
				m_State = NetworkState.Online;
				m_Callback?.Invoke(m_State);
			}
			else if (m_BaiduPinged && m_GooglePinged)
			{
				m_Pinged = true;
				m_State = NetworkState.Offline;
				m_Callback?.Invoke(m_State);
			}
		}
	}
}
