using Amazon.GameLift;
using Amazon.GameLift.Model;
using Aws.GameLift.Server.Model;
using Newtonsoft.Json;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class BackFillTask
{
	public enum Status
	{
		Created,
		Started,
		Stopping,
		Stopped
	}

	public Status status = Status.Created;

	private string m_ConfigArn;

	private string m_GameSessionArn;

	private Aws.GameLift.Server.Model.Player[] m_Players;

	private string m_BackFillTicket;

	public BackFillTask(string configArn, string gameSessionArn)
	{
		m_ConfigArn = configArn;
		m_GameSessionArn = gameSessionArn;
	}

	public void Start(Aws.GameLift.Server.Model.Player[] players)
	{
		if (status == Status.Started)
		{
			Debug.LogErrorFormat("[BackFillTask] is already started. Ticket = {0}", m_BackFillTicket);
			return;
		}
		m_Players = players;
		StartBackFill();
		status = Status.Started;
		Debug.LogFormat("[BackFillTask] STARTED, players = {0}", JsonConvert.SerializeObject(m_Players));
	}

	public void Stop()
	{
		if (status != Status.Started)
		{
			Debug.LogErrorFormat("[BackFillTask] request stop failed, current status = {0}", status);
		}
		else
		{
			Debug.LogFormat("[BackFillTask] is STOPPING");
			StopBackFill();
			status = Status.Stopping;
		}
	}

	private void StartBackFill()
	{
		Aws.GameLift.Server.Model.StartMatchBackfillRequest request = new Aws.GameLift.Server.Model.StartMatchBackfillRequest
		{
			MatchmakingConfigurationArn = m_ConfigArn,
			GameSessionArn = m_GameSessionArn,
			Players = m_Players
		};
		AwsRestApiHelper.StartBackFill(request, delegate(string ticket)
		{
			if (ticket == null)
			{
				Debug.LogErrorFormat("StartBackFill failed, no ticket is received");
			}
			else
			{
				Debug.LogFormat("StartBackFill, received ticketId = {0}", ticket);
				m_BackFillTicket = ticket;
				CheckBackFill(ticket);
			}
		});
	}

	private void StopBackFill()
	{
		Debug.LogFormat("stop this backfill: ticket = {0}", m_BackFillTicket ?? "null");
		StopMatchmakingRequest request = new StopMatchmakingRequest
		{
			TicketId = m_BackFillTicket
		};
		AwsRestApiHelper.StopMatchMaking(request, delegate(string s)
		{
			if (s == null)
			{
				Debug.LogErrorFormat("[BackFillTask] StopBackFill request failed");
			}
			else
			{
				Debug.LogFormat("[BackFillTask] StopBackFill request succeeded");
			}
		});
	}

	private void CheckBackFill(object ticket)
	{
		string ticketId = (string)ticket;
		DescribeMatchmakingRequest request = new DescribeMatchmakingRequest
		{
			TicketIds = { ticketId }
		};
		AwsRestApiHelper.CheckQuickMatch(request, delegate(DescribeMatchmakingResponse response)
		{
			if (response == null)
			{
				Debug.LogErrorFormat("[BackFillTask] Failed to check back fill, response is null");
				status = Status.Stopped;
			}
			else if (response.TicketList.Count <= 0)
			{
				Debug.LogErrorFormat("[BackFillTask] Failed to check back fill, response ticket list is empty");
				status = Status.Stopped;
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.COMPLETED)
			{
				Debug.LogFormat("[BackFillTask] back fill succeeded, ticketId = {0}", ticketId);
				status = Status.Stopped;
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.CANCELLED)
			{
				Debug.LogFormat("[BackFillTask] backfill cancelled, ticket = {0}, task status = {1}", ticketId, status);
				status = Status.Stopped;
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.PLACING)
			{
				Debug.LogFormat("[BackFillTask] backfill is placing, ticket = {0}, task status = {1}", ticketId, status);
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CheckBackFill, ticket, 1f);
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.REQUIRES_ACCEPTANCE || response.TicketList[0].Status == MatchmakingConfigurationStatus.QUEUED || response.TicketList[0].Status == MatchmakingConfigurationStatus.SEARCHING)
			{
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CheckBackFill, ticket, 5f);
			}
			else if (response.TicketList[0].Status == MatchmakingConfigurationStatus.FAILED)
			{
				Debug.LogErrorFormat("[BackFillTask] back fill failed, received response = {0}, current task status = {1}", JsonConvert.SerializeObject(response), status);
				status = Status.Stopped;
			}
			else
			{
				Debug.LogErrorFormat("[BackFillTask] Unknown status, received response = {0}", JsonConvert.SerializeObject(response));
				status = Status.Stopped;
			}
		});
	}
}
