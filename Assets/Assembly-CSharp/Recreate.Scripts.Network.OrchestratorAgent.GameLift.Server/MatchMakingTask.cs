using System;
using System.Collections.Generic;
using Amazon.GameLift;
using Amazon.GameLift.Model;
using Network.OrchestratorAgent;
using Newtonsoft.Json;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class MatchMakingTask
{
	private float kTimeout = 10f;

	private StartMatchmakingRequest m_Request;

	private Action<HeoGameProperty> m_Callback;

	private float m_StartTime;

	public MatchMakingTask(StartMatchmakingRequest request, Action<HeoGameProperty> callback)
	{
		m_Request = request;
		m_Callback = callback;
	}

	public void Start()
	{
		m_StartTime = Time.time;
		AwsRestApiHelper.StartQuickMatch(m_Request, delegate(StartMatchmakingResponse response)
		{
			if (response == null)
			{
				Debug.LogErrorFormat("[MatchMakingTask] failed, response of start is null");
				m_Callback(null);
			}
			else
			{
				DescribeMatchMaking(response.MatchmakingTicket.TicketId);
			}
		});
	}

	private void DescribeMatchMaking(object ticket)
	{
		string ticketId = (string)ticket;
		DescribeMatchmakingRequest request = new DescribeMatchmakingRequest
		{
			TicketIds = { ticketId }
		};
		AwsRestApiHelper.CheckQuickMatch(request, delegate(DescribeMatchmakingResponse response)
		{
			if (response == null || response.TicketList.Count == 0)
			{
				Debug.LogErrorFormat("[MatchMakingTask] DescribeMatchMaking failed, response is null");
				m_Callback(null);
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.COMPLETED)
			{
				Debug.LogFormat("[MatchMakingTask] MatchMaking succeeded, ticketId = {0}", ticketId);
				OnMatchMakingSucceeded(response);
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.CANCELLED)
			{
				Debug.LogFormat("[MatchMakingTask] MatchMaking cancelled, ticket = {0}", ticketId);
				m_Callback(null);
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.PLACING)
			{
				Debug.LogFormat("[MatchMakingTask] MatchMaking is placing, ticket = {0}", ticketId);
				if (Time.time - m_StartTime > kTimeout)
				{
					Debug.LogErrorFormat("[MatchMakingTask] matching making time out.");
					m_Callback(null);
				}
				else
				{
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(DescribeMatchMaking, ticket, 1f);
				}
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.REQUIRES_ACCEPTANCE || response.TicketList[0].Status == MatchmakingConfigurationStatus.QUEUED || response.TicketList[0].Status == MatchmakingConfigurationStatus.SEARCHING)
			{
				if (Time.time - m_StartTime > kTimeout)
				{
					Debug.LogErrorFormat("[MatchMakingTask] matching making time out.");
					m_Callback(null);
				}
				else
				{
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(DescribeMatchMaking, ticket, 1f);
				}
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.FAILED)
			{
				Debug.LogErrorFormat("[MatchMakingTask] MatchMaking failed, received response = {0}", JsonConvert.SerializeObject(response));
				m_Callback(null);
			}
			else
			{
				Debug.LogErrorFormat("[MatchMakingTask] Unknown status, received response = {0}", JsonConvert.SerializeObject(response));
				m_Callback(null);
			}
		});
	}

	private void OnMatchMakingSucceeded(DescribeMatchmakingResponse response)
	{
		HeoGameProperty heoGameProperty = new HeoGameProperty
		{
			id = response.TicketList[0].GameSessionConnectionInfo.GameSessionArn,
			ip = response.TicketList[0].GameSessionConnectionInfo.IpAddress,
			port = response.TicketList[0].GameSessionConnectionInfo.Port,
			isLanMode = false,
			isRoomMode = false
		};
		List<MatchedPlayerSession> matchedPlayerSessions = response.TicketList[0].GameSessionConnectionInfo.MatchedPlayerSessions;
		foreach (MatchedPlayerSession item in matchedPlayerSessions)
		{
			HeoGamer gamer = new HeoGamer(item.PlayerId, 0)
			{
				sessionId = item.PlayerSessionId
			};
			heoGameProperty.AddGamer(gamer);
		}
		m_Callback(heoGameProperty);
	}
}
