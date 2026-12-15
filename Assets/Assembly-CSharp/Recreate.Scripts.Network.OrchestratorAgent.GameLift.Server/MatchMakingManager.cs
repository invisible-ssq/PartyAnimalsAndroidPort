using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Amazon.GameLift.Model;
using Aws.GameLift.Server.Model;
using Network.OrchestratorAgent;
using Newtonsoft.Json;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class MatchMakingManager : AutoCreateSingleton<MatchMakingManager>
{
	private const string kCurrentIndexKey = "currentIndex";

	private const string kShuffledIndexesKey = "shuffledIndexes";

	private const long kTimeout = 600000000L;

	private static Dictionary<string, string> s_migrateConfigs;

	private static Dictionary<string, string> s_backfillConfigs;

	private string m_CurrentMatchMakingConfig;

	private Dictionary<string, long> m_PendingAccountMatchedTime = new Dictionary<string, long>();

	private Dictionary<string, Aws.GameLift.Server.Model.Player> m_AccountToMatchedPlayer = new Dictionary<string, Aws.GameLift.Server.Model.Player>();

	private BackFillTask m_BackFillTask;

	private string m_GameSessionId;

	public MatchMakingManager()
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(InitStaticMatchMakingConfigsInMainThread);
	}

	private void InitStaticMatchMakingConfigsInMainThread()
	{
		string value = Regex.Match(Application.version, "\\d{4}\\d*").Value;
		s_migrateConfigs = new Dictionary<string, string>
		{
			{ "Dev", "DevNoBackFill" },
			{
				"Test-" + value,
				"TestNoBackFill-" + value
			},
			{ "Test", "TestNoBackFill" },
			{ "DevNoBackFill", "DevNoBackFill" },
			{
				"TestNoBackFill-" + value,
				"TestNoBackFill-" + value
			},
			{ "TestNoBackFill", "TestNoBackFill-" }
		};
		s_backfillConfigs = new Dictionary<string, string>
		{
			{ "Dev", "Dev" },
			{
				"Test-" + value,
				"Test-" + value
			},
			{ "Test", "Test" },
			{ "DevNoBackFill", "Dev" },
			{
				"TestNoBackFill-" + value,
				"Test-" + value
			},
			{ "TestNoBackFill", "Test" }
		};
	}

	private void StartBackFill()
	{
		if (m_BackFillTask != null && m_BackFillTask.status == BackFillTask.Status.Started)
		{
			Debug.LogWarningFormat("[BackFill] a task is already running, cannot start again");
			return;
		}
		s_backfillConfigs.TryGetValue(m_CurrentMatchMakingConfig, out var value);
		m_BackFillTask = new BackFillTask(value, m_GameSessionId);
		m_BackFillTask.Start(m_AccountToMatchedPlayer.Values.ToArray());
	}

	private void UpdateBackFill()
	{
		if (m_BackFillTask == null)
		{
			Debug.LogFormat("[BackFill] No back fill task, can not update");
			return;
		}
		RemoveTimeoutGamers();
		if (m_AccountToMatchedPlayer.Values.Count == 8)
		{
			Debug.LogFormat("[BackFill] Server full, no need to backfill");
		}
		else if (m_AccountToMatchedPlayer.Values.Count == 0)
		{
			if (m_BackFillTask != null && m_BackFillTask.status == BackFillTask.Status.Started)
			{
				m_BackFillTask.Stop();
			}
			Debug.LogFormat("[BackFill] Server empty, no need to backfill");
		}
		else
		{
			StopBackFill();
			StartBackFill();
		}
	}

	public void StopBackFill()
	{
		if (m_BackFillTask == null)
		{
			Debug.LogErrorFormat("[BackFill] StopBackFill failed because m_BackFillTask is null!");
			return;
		}
		Debug.LogFormat("[BackFill] StopBackFill requested");
		m_BackFillTask.Stop();
		m_BackFillTask = null;
	}

	private void RemoveTimeoutGamers()
	{
		long ticks = DateTime.UtcNow.Ticks;
		foreach (Aws.GameLift.Server.Model.Player value in m_AccountToMatchedPlayer.Values)
		{
			if (m_PendingAccountMatchedTime.ContainsKey(value.PlayerId) && ticks - m_PendingAccountMatchedTime[value.PlayerId] > 600000000)
			{
				m_AccountToMatchedPlayer.Remove(value.PlayerId);
			}
		}
	}

	public void OnAccountConnect(string accountId)
	{
		if (m_PendingAccountMatchedTime.ContainsKey(accountId))
		{
			m_PendingAccountMatchedTime.Remove(accountId);
			return;
		}
		Debug.LogErrorFormat("[MatchMakingManager] OnGamerAdded: {0} connected, but we these is no matching time", accountId);
	}

	public void OnAccountDisconnect(string accountId)
	{
		if (m_AccountToMatchedPlayer.ContainsKey(accountId))
		{
			m_AccountToMatchedPlayer.Remove(accountId);
			UpdateBackFill();
		}
		else
		{
			Debug.LogErrorFormat("[MatchMakingManager] OnGamerRemoved: {0} disconnected, but we these is no match data", accountId);
		}
	}

	public void OnMatchDataChanged(string matchmakerData, HeoGameProperty targetGameProperty)
	{
		Debug.LogFormat("[MatchMaking] OnMatchDataChanged: {0}", matchmakerData ?? "null");
		m_GameSessionId = targetGameProperty.id;
		if (matchmakerData == null)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(UpdateMatchedPlayerInMainThread, null);
			return;
		}
		MatchmakerData matchmakerData2 = MatchmakerData.FromJson(matchmakerData);
		foreach (Aws.GameLift.Server.Model.Player player2 in matchmakerData2.Players)
		{
			Amazon.GameLift.Model.Player player = new Amazon.GameLift.Model.Player
			{
				PlayerId = player2.PlayerId,
				Team = player2.Team,
				LatencyInMs = player2.LatencyInMS
			};
			if (player2.PlayerAttributes == null)
			{
				continue;
			}
			player.PlayerAttributes = new Dictionary<string, Amazon.GameLift.Model.AttributeValue>();
			foreach (KeyValuePair<string, Aws.GameLift.Server.Model.AttributeValue> playerAttribute in player2.PlayerAttributes)
			{
				if (playerAttribute.Key == "shuffledIndexes")
				{
					targetGameProperty.mapIndexListStr = JsonConvert.DeserializeObject<string>(playerAttribute.Value.S);
					continue;
				}
				if (playerAttribute.Key == "currentIndex")
				{
					targetGameProperty.currentIndex = (int)playerAttribute.Value.N;
					continue;
				}
				Amazon.GameLift.Model.AttributeValue value = new Amazon.GameLift.Model.AttributeValue
				{
					N = playerAttribute.Value.N,
					S = playerAttribute.Value.S,
					SL = new List<string>(playerAttribute.Value.SL),
					SDM = playerAttribute.Value.SDM
				};
				player.PlayerAttributes.Add(playerAttribute.Key, value);
			}
			if (player2.PlayerAttributes.ContainsKey("shuffledIndexes"))
			{
				player2.PlayerAttributes.Remove("shuffledIndexes");
			}
			if (player2.PlayerAttributes.ContainsKey("currentIndex"))
			{
				player2.PlayerAttributes.Remove("currentIndex");
			}
		}
		m_CurrentMatchMakingConfig = GetMatchMakingConfigName(matchmakerData2);
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(UpdateMatchedPlayerInMainThread, matchmakerData2);
	}

	private void UpdateMatchedPlayerInMainThread(object newMatchData)
	{
		MatchmakerData matchmakerData = (MatchmakerData)newMatchData;
		bool flag = m_AccountToMatchedPlayer.Count == 0;
		if (matchmakerData != null && matchmakerData.Players.Count != 0)
		{
			foreach (Aws.GameLift.Server.Model.Player player in matchmakerData.Players)
			{
				if (!m_AccountToMatchedPlayer.ContainsKey(player.PlayerId))
				{
					m_AccountToMatchedPlayer.Add(player.PlayerId, player);
					m_PendingAccountMatchedTime.Add(player.PlayerId, DateTime.UtcNow.Ticks);
				}
			}
		}
		if (flag)
		{
			StartBackFill();
		}
		else
		{
			UpdateBackFill();
		}
	}

	private string GetMatchMakingConfigName(MatchmakerData data)
	{
		if (data == null)
		{
			Debug.LogErrorFormat("[MatchMaking] GetMatchMakingConfigName failed, because data is null");
			return "";
		}
		string[] array = data.MatchmakingConfigurationArn.Split('/');
		return (array.Length == 0) ? "" : array[array.Length - 1];
	}

	private List<Amazon.GameLift.Model.Player> ConvertToCPlayer(List<Aws.GameLift.Server.Model.Player> players)
	{
		List<Amazon.GameLift.Model.Player> list = new List<Amazon.GameLift.Model.Player>();
		for (int i = 0; i < players.Count; i++)
		{
			Aws.GameLift.Server.Model.Player player = players[i];
			Amazon.GameLift.Model.Player item = new Amazon.GameLift.Model.Player
			{
				PlayerId = player.PlayerId,
				Team = player.Team,
				LatencyInMs = player.LatencyInMS
			};
			list.Add(item);
		}
		return list;
	}

	public void NewMatchMakingRoom(Action<HeoGameProperty> callback)
	{
		Debug.LogFormat("[MatchMakingManager] MigrateServerForQuickMatch, connected players count = {0}", m_AccountToMatchedPlayer.Count);
		List<Aws.GameLift.Server.Model.Player> list = new List<Aws.GameLift.Server.Model.Player>(m_AccountToMatchedPlayer.Values);
		HashSet<string> allAccountIds = ServerAgent.singleton.heoGameProperty.GetAllAccountIds();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			if (!allAccountIds.Contains(list[num].PlayerId))
			{
				list.RemoveAt(num);
			}
		}
		s_migrateConfigs.TryGetValue(m_CurrentMatchMakingConfig, out var value);
		StartMatchmakingRequest startMatchmakingRequest = new StartMatchmakingRequest
		{
			ConfigurationName = value,
			Players = ConvertToCPlayer(list)
		};
		if (startMatchmakingRequest.Players.Count > 0 && !string.IsNullOrEmpty(ServerAgent.singleton.heoGameProperty.mapIndexListStr))
		{
			startMatchmakingRequest.Players[0].PlayerAttributes.Add("shuffledIndexes", new Amazon.GameLift.Model.AttributeValue
			{
				S = JsonConvert.SerializeObject(ServerAgent.singleton.heoGameProperty.mapIndexListStr),
				SL = null,
				SDM = null
			});
			startMatchmakingRequest.Players[0].PlayerAttributes.Add("currentIndex", new Amazon.GameLift.Model.AttributeValue
			{
				N = ServerAgent.singleton.heoGameProperty.currentIndex,
				SL = null,
				SDM = null
			});
		}
		Debug.LogFormat("[MatchMakingManager] MigrateServerForQuickMatch, request = {0}", JsonConvert.SerializeObject(startMatchmakingRequest, Formatting.None, new JsonSerializerSettings
		{
			NullValueHandling = NullValueHandling.Ignore
		}));
		new MatchMakingTask(startMatchmakingRequest, callback).Start();
	}
}
