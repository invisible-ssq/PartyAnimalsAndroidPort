using System.Collections.Generic;
using Network.Account;
using Newtonsoft.Json;

namespace Network.OrchestratorAgent;

public class QuickMatchResult
{
	public enum Status
	{
		Ready,
		Starting,
		Searching,
		Failed,
		Success,
		Cancelled
	}

	public Status status = Status.Ready;

	public HeoGameProperty roomProperty;

	public List<MatchedPlayerSessionInfo> matchedPlayers = new List<MatchedPlayerSessionInfo>();

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}

	public static string GetPlayerSessionIdForCurrentPlayer(List<MatchedPlayerSessionInfo> list)
	{
		foreach (MatchedPlayerSessionInfo item in list)
		{
			if (item.playerId == AccountManager.singleton.accountInfo.id)
			{
				return item.playerSessionId;
			}
		}
		return "";
	}
}
