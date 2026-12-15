using System;
using System.Collections.Generic;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.Account;

internal class AwsLambdaAuthTask
{
	public enum Type
	{
		FixedRegion,
		FlexRegion
	}

	private string m_BodyString;

	private Uri m_Uri;

	private Action<StaticGameInfo.Region, JObject> m_Callback;

	private List<StaticGameInfo.Region> m_RegionList;

	private int m_CurrentRegionIndex;

	private StaticGameInfo.Region m_CurrentRegion;

	private JObject m_Result = null;

	private int m_RetryCount = 0;

	private const int m_MaxRetry = 3;

	private Type m_Type;

	public AwsLambdaAuthTask(Type type, string bodyString, StaticGameInfo.Region region, List<StaticGameInfo.Region> regionListByDistance, Action<StaticGameInfo.Region, JObject> callback)
	{
		m_Type = type;
		m_BodyString = bodyString;
		m_Uri = AwsLambdaClient.singleton.GetLoginUrlByRegion(region);
		m_Callback = callback;
		m_CurrentRegionIndex = 0;
		m_RegionList = regionListByDistance;
		m_CurrentRegion = region;
	}

	public void Start()
	{
		Debug.LogFormat("AwsLambdaAuthTask.Start: start region = {0}", m_CurrentRegion);
		new BestHttpRequestTask(m_Uri, null, m_BodyString, delegate(string s)
		{
			if (s != null)
			{
				if (AwsLambdaResponseErrorChecker.HasError((string)(m_Result = (JObject)JsonConvert.DeserializeObject(s))["code"]))
				{
					Retry();
				}
				else
				{
					HandleResponseData();
				}
			}
			else
			{
				m_Result = null;
				Retry();
			}
		}).Execute();
	}

	private void Retry()
	{
		m_RetryCount++;
		if (m_RetryCount < 3)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(Start);
		}
		else
		{
			TryNextRegion();
		}
	}

	private void TryNextRegion()
	{
		if (m_Type == Type.FixedRegion)
		{
			HandleResponseData();
		}
		else if (m_RegionList == null)
		{
			Debug.LogErrorFormat("AwsLambdaAuthTask: bad region list for region = {0}", m_CurrentRegion);
			HandleResponseData();
		}
		else if (m_CurrentRegionIndex < m_RegionList.Count)
		{
			m_CurrentRegion = m_RegionList[m_CurrentRegionIndex];
			m_CurrentRegionIndex++;
			m_RetryCount = 0;
			m_Uri = AwsLambdaClient.singleton.GetLoginUrlByRegion(m_CurrentRegion);
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(Start);
		}
		else
		{
			HandleResponseData();
		}
	}

	private void HandleResponseData()
	{
		m_Callback?.Invoke(m_CurrentRegion, m_Result);
	}
}
