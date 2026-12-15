using System;
using System.Collections.Generic;
using System.Threading;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class CheckQuickMatchTask : AsyncTask<string, QuickMatchResult>
{
	public delegate void MatchMakeTaskCallback(QuickMatchResult result);

	private MatchMakeTaskCallback m_MatchMakeTaskCallback;

	public CheckQuickMatchTask(MatchMakeTaskCallback taskCallback)
	{
		m_MatchMakeTaskCallback = taskCallback;
		if (m_MatchMakeTaskCallback == null)
		{
			Debug.LogErrorFormat("CheckQuickMatchTask.Constructor: callback is null!");
		}
	}

	protected override QuickMatchResult DoInBackground(params string[] param)
	{
		System.Random random = new System.Random();
		string ticketId = param[0];
		Thread.Sleep(random.Next(2, 5) * 1000);
		CheckQuickMatch(ticketId);
		return null;
	}

	protected override void OnPostExecute(QuickMatchResult result)
	{
	}

	private void PostResultToMain(QuickMatchResult result)
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, result);
	}

	private void CallCallback(object result)
	{
		if (m_MatchMakeTaskCallback == null)
		{
			Debug.LogErrorFormat("CheckQuickMatchTask.CallCallback: callback is null!");
		}
		else
		{
			m_MatchMakeTaskCallback((QuickMatchResult)result);
		}
	}

	private void CheckQuickMatch(string ticketId)
	{
		QuickMatchResult result = new QuickMatchResult();
		JArray jArray = new JArray();
		jArray.Add(ticketId);
		try
		{
			AwsLambdaClient.singleton.DescribeMatchmaking(jArray, delegate(JObject response)
			{
				if (response != null)
				{
					JArray jArray2 = (JArray)response["TicketList"];
					if (jArray2.Count == 0)
					{
						Debug.LogErrorFormat("No valid ticket found?");
						result.status = QuickMatchResult.Status.Failed;
					}
					else
					{
						JObject jObject = (JObject)jArray2[0];
						string text = (string)jObject["Status"];
						if (text == "COMPLETED")
						{
							result.status = QuickMatchResult.Status.Success;
							result.matchedPlayers = GetPlayerSessionIdsFromGameSessionConnectionInfo((JObject)jObject["GameSessionConnectionInfo"]);
							result.roomProperty = new HeoGameProperty
							{
								id = (string)jObject["GameSessionConnectionInfo"]["GameSessionArn"],
								ip = (string)jObject["GameSessionConnectionInfo"]["IpAddress"],
								port = (int)jObject["GameSessionConnectionInfo"]["Port"]
							};
							Debug.LogFormat("QuickMatch succeeded, matched session arn = {0}", jObject["GameSessionConnectionInfo"]["GameSessionArn"]);
						}
						else if (text == "FAILED" || text == "TIMED_OUT")
						{
							Debug.LogErrorFormat("Failed to quick match, response is {0}, reason is {1}, message is {2}", text, jObject["StatusReason"], jObject["StatusMessage"]);
							result.status = QuickMatchResult.Status.Failed;
						}
						else
						{
							switch (text)
							{
							default:
								if (!(text == "PLACING"))
								{
									if (text == "CANCELLED")
									{
										result.status = QuickMatchResult.Status.Cancelled;
									}
									else
									{
										Debug.LogErrorFormat("Unhandled ticket status = {0}", text);
										result.status = QuickMatchResult.Status.Failed;
									}
									break;
								}
								goto case "SEARCHING";
							case "SEARCHING":
							case "QUEUED":
							case "REQUIRES_ACCEPTANCE":
								Debug.LogFormat("QuickMatchStatus of {0} is {1}", jObject["TicketId"], text);
								result.status = QuickMatchResult.Status.Searching;
								break;
							}
						}
					}
					PostResultToMain(result);
				}
				else
				{
					Debug.LogErrorFormat("Failed to check quick match status, api response is null");
					result.status = QuickMatchResult.Status.Failed;
					PostResultToMain(result);
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("Failed to check quick match status, exception is {0}", ex);
			result.status = QuickMatchResult.Status.Failed;
			PostResultToMain(result);
		}
	}

	private List<MatchedPlayerSessionInfo> GetPlayerSessionIdsFromGameSessionConnectionInfo(JObject info)
	{
		List<MatchedPlayerSessionInfo> list = new List<MatchedPlayerSessionInfo>();
		JArray jArray = (JArray)info["MatchedPlayerSessions"];
		foreach (JObject item in jArray)
		{
			MatchedPlayerSessionInfo matchedPlayerSessionInfo = new MatchedPlayerSessionInfo();
			matchedPlayerSessionInfo.playerId = (string)item["PlayerId"];
			matchedPlayerSessionInfo.playerSessionId = (string)item["PlayerSessionId"];
			list.Add(matchedPlayerSessionInfo);
		}
		return list;
	}
}
