using System;
using Assets.Recreate.Scripts.Network.Account;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class QuickMatchTask
{
	private string m_TicketId;

	private CancelQuickMatchTask m_CancelQuickMatchTask;

	private CheckQuickMatchTask m_CheckQuickMatchTask;

	private Action<StartQuickMatchResult> m_Callback;

	public QuickMatchResult.Status status { get; private set; }

	public bool isProcessing { get; private set; } = false;


	public QuickMatchTask(Action<StartQuickMatchResult> callback)
	{
		m_Callback = callback;
		status = QuickMatchResult.Status.Ready;
	}

	public void StartQuickMatch()
	{
		if (status != 0)
		{
			Debug.LogErrorFormat("QuickMatchTask.StartQuickMatch: failed, because current status is {0}", status);
			isProcessing = false;
			m_Callback(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
			return;
		}
		status = QuickMatchResult.Status.Starting;
		isProcessing = true;
		AwsLambdaClient.singleton.StartMatchmaking(delegate(JObject result)
		{
			if (status == QuickMatchResult.Status.Cancelled)
			{
				Debug.LogFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: User cancelled, ignore response");
				isProcessing = false;
				m_Callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Cancelled));
			}
			else
			{
				if (status == QuickMatchResult.Status.Starting && result != null)
				{
					if (AwsLambdaResponseErrorChecker.HasNoError((string)result["code"]))
					{
						m_TicketId = (string)result["MatchmakingTicket"]["TicketId"];
						Debug.LogFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: current status = {0}, received ticket = {1}", status, m_TicketId);
						m_CheckQuickMatchTask = new CheckQuickMatchTask(delegate(QuickMatchResult checkResult)
						{
							OnQuickMatchStatusUpdated(checkResult, m_Callback);
						});
						m_CheckQuickMatchTask.Execute(m_TicketId);
						status = QuickMatchResult.Status.Searching;
						return;
					}
					if (AwsLambdaResponseErrorChecker.IsPlayerSessionAlreadyExistsError((string)result["code"]))
					{
						Debug.LogFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: reconnect, code = {0}", result["code"]);
						PrepareReconnect(result, m_Callback);
						return;
					}
					if (AwsLambdaResponseErrorChecker.IsInvalidVersionError((string)result["code"]))
					{
						isProcessing = false;
						m_Callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.InvalidVersion));
						return;
					}
					if (AwsLambdaResponseErrorChecker.IsMatchmakingIsProcessingError((string)result["code"]))
					{
						m_TicketId = (string)result["MatchmakingTicket"]["TicketId"];
						Debug.LogFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: matchmaking is processing, ticketId = {0}", m_TicketId);
						m_CheckQuickMatchTask = new CheckQuickMatchTask(delegate(QuickMatchResult checkResult)
						{
							OnQuickMatchStatusUpdated(checkResult, m_Callback);
						});
						m_CheckQuickMatchTask.Execute(m_TicketId);
						status = QuickMatchResult.Status.Searching;
						return;
					}
					Debug.LogErrorFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: bad result = {0}", result);
				}
				Debug.LogErrorFormat("QuickMatchTask.StartQuickMatch.StartMatchmaking: Failed to start quick match, current status = {0}, response = {1}", status, result);
				OnQuickMatchStatusUpdated(new QuickMatchResult
				{
					status = QuickMatchResult.Status.Failed
				}, m_Callback);
			}
		});
	}

	private void PrepareReconnect(JObject playerSession, Action<StartQuickMatchResult> callback)
	{
		Debug.LogFormat("QuickMatchTask.PrepareReconnect: player session = {0}", playerSession);
		isProcessing = false;
		if (playerSession["GameSessionId"] != null)
		{
			LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
			loginToken.sessionId[0] = (string)playerSession["PlayerSessionId"];
			HeoGameProperty heoGameProperty = new HeoGameProperty();
			heoGameProperty.id = (string)playerSession["GameSessionId"];
			heoGameProperty.ip = (string)playerSession["Ip"];
			heoGameProperty.port = (int)playerSession["Port"];
			callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.GamerAlreadyInGame)
			{
				roomProperty = heoGameProperty,
				loginToken = loginToken
			});
		}
		else
		{
			Debug.LogErrorFormat("QuickMatchTask.Reconnect: playerSession is wrong = {0}", playerSession);
			callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
		}
	}

	private void OnQuickMatchStatusUpdated(QuickMatchResult checkResult, Action<StartQuickMatchResult> callback)
	{
		if (status == QuickMatchResult.Status.Cancelled)
		{
			Debug.LogFormat("QuickMatchTask.OnQuickMatchStatusUpdated: Cancel has requested, ignore OnQuickMatchStatusUpdated, checkResult = {0}", checkResult.status);
			isProcessing = false;
			m_Callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Cancelled));
			return;
		}
		switch (checkResult.status)
		{
		case QuickMatchResult.Status.Success:
		{
			Debug.LogFormat("QuickMatchTask.OnQuickMatchStatusUpdated: Match success!, connecting to {0}:{1}", checkResult.roomProperty.ip, checkResult.roomProperty.port);
			status = QuickMatchResult.Status.Success;
			LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
			if (LobbyManager.singleton.isInLobby())
			{
				LobbyManager.singleton.UpdateLobbyInfo(checkResult.roomProperty.id, checkResult.roomProperty.ip, checkResult.roomProperty.port, checkResult.matchedPlayers);
			}
			string playerSessionIdForCurrentPlayer = QuickMatchResult.GetPlayerSessionIdForCurrentPlayer(checkResult.matchedPlayers);
			if (string.IsNullOrEmpty(playerSessionIdForCurrentPlayer))
			{
				Debug.LogErrorFormat("OnQuickMatchStatusUpdated: cannot GetPlayerSessionIdForCurrentPlayer, {0}, {1}", checkResult.matchedPlayers, AccountManager.singleton.accountInfo.id);
			}
			else
			{
				loginToken.sessionId[0] = playerSessionIdForCurrentPlayer;
			}
			ClientAgent.singleton.ConnectRoom(checkResult.roomProperty, loginToken, delegate(ConnectRoomResult result)
			{
				m_TicketId = null;
				isProcessing = false;
				if (result.code == ConnectRoomResult.ConnectRoomResultCode.Connecting)
				{
					callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Success));
				}
				else
				{
					Debug.LogErrorFormat("QuickMatchTask.OnQuickMatchStatusUpdated.ConnectRoom: fail!");
					callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
				}
			});
			break;
		}
		case QuickMatchResult.Status.Cancelled:
			Debug.LogFormat("QuickMatchTask.OnQuickMatchStatusUpdated: match making canceled");
			isProcessing = false;
			if (callback != null)
			{
				status = QuickMatchResult.Status.Failed;
				callback(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
			}
			break;
		case QuickMatchResult.Status.Searching:
			if (status != QuickMatchResult.Status.Searching)
			{
				Debug.LogErrorFormat("QuickMatchTask.OnQuickMatchStatusUpdated: stop check quick match because status is {0}", status);
				isProcessing = false;
				callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
			}
			else
			{
				m_CheckQuickMatchTask.Execute(m_TicketId);
			}
			break;
		case QuickMatchResult.Status.Failed:
			Debug.LogErrorFormat("QuickMatchTask.OnQuickMatchStatusUpdated: start quick match fail! = {0}", checkResult);
			status = QuickMatchResult.Status.Failed;
			isProcessing = false;
			callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
			break;
		default:
			Debug.LogErrorFormat("QuickMatchTask.OnQuickMatchStatusUpdated: Wrong status when checking = {0}", checkResult);
			isProcessing = false;
			callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Error));
			break;
		}
	}

	public void CancelQuickMatch()
	{
		if (status == QuickMatchResult.Status.Cancelled || status == QuickMatchResult.Status.Failed || status == QuickMatchResult.Status.Success)
		{
			Debug.LogErrorFormat("QuickMatchTask.CancelQuickMatch: failed, because current status is {0}", status);
			return;
		}
		status = QuickMatchResult.Status.Cancelled;
		if (m_TicketId == null)
		{
			return;
		}
		AwsLambdaClient.singleton.StopMatchmaking(m_TicketId, delegate
		{
			if (m_CancelQuickMatchTask == null)
			{
				m_CancelQuickMatchTask = new CancelQuickMatchTask(delegate(bool success)
				{
					if (success)
					{
						Debug.LogFormat("QuickMatchTask.CancelQuickMatch: in GameLift succeeded");
					}
					else
					{
						m_TicketId = null;
						Debug.LogErrorFormat("QuickMatchTask.CancelQuickMatch: in GameLift failed.");
					}
				});
			}
			m_CancelQuickMatchTask.Execute(m_TicketId);
		});
		m_Callback?.Invoke(new StartQuickMatchResult(StartQuickMatchResult.StartQuickMatchCode.Cancelled));
	}
}
