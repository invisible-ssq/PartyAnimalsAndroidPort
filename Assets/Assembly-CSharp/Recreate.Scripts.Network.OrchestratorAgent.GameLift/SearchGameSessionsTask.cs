using System;
using System.Collections.Generic;
using System.Timers;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class SearchGameSessionsTask : AsyncTask<object, List<HeoGameProperty>>
{
	private readonly Action<List<HeoGameProperty>> m_Callback;

	private readonly int m_MaxPageSize = 20;

	private readonly int m_ResultSize = 1000;

	private Timer m_Timer;

	private bool m_TimerEnd = false;

	private bool m_IsP2P = false;

	private int m_Skip = 0;

	private int m_Total = 0;

	private int m_CurrentResultSize;

	private int m_SearchInterval = 2;

	private int m_MaxRequestTimes = int.MaxValue;

	private int m_RequestTimes = 0;

	public SearchGameSessionsTask(int resultSize, Action<List<HeoGameProperty>> callback)
	{
		m_Callback = callback;
		m_ResultSize = resultSize;
	}

	protected override List<HeoGameProperty> DoInBackground(params object[] param)
	{
		m_Timer = new Timer(30000.0);
		m_Timer.Elapsed += OnTimerEnd;
		m_Timer.AutoReset = false;
		m_Timer.Start();
		m_Skip = 0;
		m_CurrentResultSize = m_ResultSize;
		BeginOneSearch();
		return null;
	}

	private void BeginOneSearch()
	{
		if (m_RequestTimes >= m_MaxRequestTimes)
		{
			m_Timer.Stop();
			PostResultToMain(null);
			return;
		}
		if (m_TimerEnd)
		{
			Debug.LogError("SearchGameSessionsTask.BeginOneSearch: search overtime!");
			PostResultToMain(null);
		}
		SearchGameSession(m_Skip, delegate(List<HeoGameProperty> tempList)
		{
			m_RequestTimes++;
			m_Skip += m_MaxPageSize;
			if (tempList == null)
			{
				PostResultToMain(null);
			}
			else
			{
				if (tempList.Count != 0)
				{
					PostResultToMain(tempList);
				}
				m_CurrentResultSize -= tempList.Count;
				if (m_CurrentResultSize <= 0 || m_Skip >= m_Total)
				{
					PostResultToMain(null);
				}
				else
				{
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(BeginOneSearch, m_SearchInterval);
				}
			}
		});
	}

	private void SearchGameSession(int skip, Action<List<HeoGameProperty>> callback)
	{
		List<HeoGameProperty> rooms = null;
		try
		{
			if (m_IsP2P)
			{
				AwsLambdaClient.singleton.ListP2PRoom(skip, m_MaxPageSize, delegate(JObject response)
				{
					if (response != null)
					{
						m_Total = (int)response["Total"];
						rooms = new List<HeoGameProperty>();
						JArray jArray2 = (JArray)response["Rooms"];
						foreach (JObject item in jArray2)
						{
							HeoGameProperty heoGameProperty2 = new HeoGameProperty(item, "list");
							if (heoGameProperty2.curGamerNum < 1)
							{
								Debug.LogFormat("SearchGameSessionsTask.SearchGameSession: Omit session which is empty, session = {0}", heoGameProperty2);
							}
							else if (heoGameProperty2.hadMigrated)
							{
								Debug.LogFormat("SearchGameSessionsTask.SearchGameSession: Omit session is migrated room, session = {0} ", heoGameProperty2);
							}
							else
							{
								heoGameProperty2.ping = GameLiftPingHelper.singleton.GetPing(GameLiftUtility.GetRegionEndpointFromGameSessionId(heoGameProperty2.id));
								rooms.Add(heoGameProperty2);
							}
						}
						callback(rooms);
					}
					else
					{
						Debug.LogErrorFormat("SearchGameSessionNew: request error!");
						callback(rooms);
					}
				});
				return;
			}
			AwsLambdaClient.singleton.ListRoom(skip, m_MaxPageSize, delegate(JObject response)
			{
				if (response != null)
				{
					m_Total = (int)response["Total"];
					rooms = new List<HeoGameProperty>();
					JArray jArray = (JArray)response["Rooms"];
					foreach (JObject item2 in jArray)
					{
						HeoGameProperty heoGameProperty = new HeoGameProperty(item2, "list");
						if (heoGameProperty.curGamerNum < 1)
						{
							Debug.LogFormat("SearchGameSessionsTask.SearchGameSession: Omit session which is empty, session = {0}", heoGameProperty);
						}
						else if (heoGameProperty.hadMigrated)
						{
							Debug.LogFormat("SearchGameSessionsTask.SearchGameSession: Omit session is migrated room, session = {0} ", heoGameProperty);
						}
						else
						{
							heoGameProperty.ping = GameLiftPingHelper.singleton.GetPing(GameLiftUtility.GetRegionEndpointFromGameSessionId(heoGameProperty.id));
							rooms.Add(heoGameProperty);
						}
					}
					callback(rooms);
				}
				else
				{
					Debug.LogErrorFormat("SearchGameSessionNew: request error!");
					callback(rooms);
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogWarningFormat("SearchGameSessionsTask.SearchGameSession: Failed, exception is {1}", ex);
			callback(rooms);
		}
	}

	private void OnTimerEnd(object resource, ElapsedEventArgs e)
	{
		m_TimerEnd = true;
	}

	protected override void OnPostExecute(List<HeoGameProperty> result)
	{
	}

	private void PostResultToMain(List<HeoGameProperty> result)
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, result);
	}

	private void CallCallback(object param)
	{
		List<HeoGameProperty> obj = (List<HeoGameProperty>)param;
		m_Callback(obj);
	}
}
