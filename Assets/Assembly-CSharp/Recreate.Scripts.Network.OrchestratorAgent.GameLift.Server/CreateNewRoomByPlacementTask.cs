using System;
using System.Collections.Generic;
using Amazon.GameLift.Model;
using Assets.Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;
using Assets.Recreate.Scripts.Network.OrchestratorAgent.Lambda;
using Network.OrchestratorAgent;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class CreateNewRoomByPlacementTask
{
	public enum QueueType
	{
		RoomQueue,
		BattleQueue
	}

	private readonly Action<HeoGameProperty> m_Callback;

	private Dictionary<string, List<string>> m_AccountIdAndPlayerSessionIdMap;

	public CreateNewRoomByPlacementTask(Action<HeoGameProperty> callback)
	{
		m_Callback = callback;
	}

	public void Start(QueueType targetQueueType)
	{
		string placementId = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
		placementId = placementId.Substring(0, 48);
		HeoGameProperty heoGameProperty = new HeoGameProperty(ServerAgent.singleton.heoGameProperty)
		{
			isMigratedRoom = true,
			hadMigrated = false,
			createTime = DateTime.UtcNow.Ticks / 10000000,
			placementId = placementId
		};
		JObject requestBody = new JObject
		{
			["Operation"] = "CreateRoom",
			["MaximumPlayerSessionCount"] = heoGameProperty.maxGamerNum,
			["GameSessionName"] = ServerAgent.singleton.heoGameProperty.Serialize(),
			["GameSessionData"] = JsonConvert.SerializeObject(heoGameProperty.GetAllConnectedGamers()),
			["PlacementId"] = placementId,
			["version"] = DataHelpers.GetVersionNumber(Application.version),
			["GameProperties"] = heoGameProperty.GetJArrayForGameProperties(),
			["PlayerLatencies"] = GeneratePlayerLatencies()
		};
		AwsLambdaClientForServer.singleton.StartGameSessionPlacement(requestBody, delegate(JObject response)
		{
			if (response == null)
			{
				m_Callback(null);
			}
			else
			{
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(WaitForGameSessionPlacementReady, placementId, 1f);
			}
		});
	}

	private JArray GeneratePlayerLatencies()
	{
		return new JArray
		{
			new JObject
			{
				["PlayerId"] = Guid.NewGuid().ToString(),
				["RegionIdentifier"] = ServerAgent.region.SystemName,
				["LatencyInMilliseconds"] = 1
			}
		};
	}

	private JArray GenerateJArrayForDesiredPlayerSessions()
	{
		JArray jArray = new JArray();
		List<HeoGamer> allConnectedGamers = ServerAgent.singleton.heoGameProperty.GetAllConnectedGamers();
		for (int i = 0; i < allConnectedGamers.Count; i++)
		{
			HeoGamer heoGamer = allConnectedGamers[i];
			if (!heoGamer.isAi)
			{
				jArray.Add(new JObject { ["PlayerId"] = heoGamer.accountId });
			}
		}
		return jArray;
	}

	private void WaitForGameSessionPlacementReady(object param)
	{
		string placementId = (string)param;
		Debug.LogFormat("CreateNewRoomByPlacementTask.WaitForGameSessionPlacementReady: placementId = {0}", placementId);
		AwsLambdaClientForServer.singleton.DescribeGameSessionPlacement(placementId, delegate(JObject response)
		{
			if (response == null)
			{
				Debug.LogErrorFormat("DescribeGameSessionPlacement failed.");
				m_Callback(null);
			}
			else
			{
				string text = (string)response["GameSessionPlacement"]["Status"];
				if (text == "PENDING")
				{
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(WaitForGameSessionPlacementReady, placementId, 1f);
				}
				else if (text == "FULFILLED")
				{
					HeoGameProperty param2 = new HeoGameProperty
					{
						id = (string)response["GameSessionPlacement"]["GameSessionId"],
						ip = (string)response["GameSessionPlacement"]["Ip"],
						port = (int)response["GameSessionPlacement"]["Port"]
					};
					GenerateAccountIdAndPlayerSessionIdMap(null);
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(TryFillPlayerSessions, param2, 1f);
				}
				else
				{
					Debug.LogErrorFormat("WaitForGameSessionPlacementReady failed, game session status is {0}", text);
					m_Callback(null);
				}
			}
		});
	}

	private void GenerateAccountIdAndPlayerSessionIdMap(GameSessionPlacement placement)
	{
		m_AccountIdAndPlayerSessionIdMap = new Dictionary<string, List<string>>();
	}

	private Dictionary<string, List<string>> CopyMap(Dictionary<string, List<string>> input)
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		foreach (KeyValuePair<string, List<string>> item in input)
		{
			dictionary.Add(item.Key, new List<string>(item.Value));
		}
		return dictionary;
	}

	private void TryFillPlayerSessions(object param)
	{
		HeoGameProperty property = (HeoGameProperty)param;
		Dictionary<string, List<string>> dictionary = CopyMap(m_AccountIdAndPlayerSessionIdMap);
		List<string> list = new List<string>();
		List<HeoGamer> allConnectedGamers = ServerAgent.singleton.heoGameProperty.GetAllConnectedGamers();
		foreach (HeoGamer item in allConnectedGamers)
		{
			Debug.LogFormat("CreateNewRoomByPlacementTask.TryFillPlayerSessions: new gamer = {0}", item);
			if (item.isAi)
			{
				continue;
			}
			if (dictionary.ContainsKey(item.accountId))
			{
				List<string> list2 = dictionary[item.accountId];
				if (list2.Count > 0)
				{
					Debug.LogFormat("CreateNewRoomByPlacementTask.TryFillPlayerSessions: sessionId = {0} for accountId = {1}", list2[0], item.accountId);
					list2.RemoveAt(0);
				}
				else
				{
					Debug.LogWarningFormat("CreateNewRoomByPlacementTask.TryFillPlayerSessions: cannot find playerSessionId for accountId = {0}", item.accountId);
					list.Add(item.accountId);
				}
			}
			else
			{
				Debug.LogWarningFormat("CreateNewRoomByPlacementTask.TryFillPlayerSessions: cannot find playerSessionId list for accountId = {0}", item.accountId);
				list.Add(item.accountId);
			}
		}
		if (list.Count > 0)
		{
			Debug.LogFormat("CreateNewRoomByPlacementTask.TryFillPlayerSessions: need create playerSessionId for {0}", list.Join(","));
			CreatePlayerSessionsForAccountIds(property.id, list, delegate(List<KeyValuePair<string, string>> playSessionIdsMap)
			{
				if (playSessionIdsMap == null)
				{
					m_Callback(null);
				}
				else
				{
					foreach (KeyValuePair<string, string> item2 in playSessionIdsMap)
					{
						if (!m_AccountIdAndPlayerSessionIdMap.ContainsKey(item2.Key))
						{
							m_AccountIdAndPlayerSessionIdMap.Add(item2.Key, new List<string>());
						}
						m_AccountIdAndPlayerSessionIdMap[item2.Key].Add(item2.Value);
					}
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(TryFillPlayerSessions, property);
				}
			});
		}
		else
		{
			FillPlayerSessions(property);
		}
	}

	private void FillPlayerSessions(HeoGameProperty property)
	{
		List<HeoGamer> allConnectedGamers = ServerAgent.singleton.heoGameProperty.GetAllConnectedGamers();
		foreach (HeoGamer item in allConnectedGamers)
		{
			HeoGamer heoGamer = new HeoGamer(item);
			Debug.LogFormat("CreateNewRoomByPlacementTask.FillPlayerSessions: new gamer = {0}", heoGamer);
			if (heoGamer.isAi)
			{
				property.AddGamer(heoGamer);
				continue;
			}
			if (m_AccountIdAndPlayerSessionIdMap.ContainsKey(heoGamer.accountId))
			{
				List<string> list = m_AccountIdAndPlayerSessionIdMap[heoGamer.accountId];
				if (list.Count > 0)
				{
					Debug.LogFormat("CreateNewRoomByPlacementTask.FillPlayerSessions: set sessionId = {0} to accountId = {1}", list[0], heoGamer.accountId);
					heoGamer.sessionId = list[0];
					list.RemoveAt(0);
					property.AddGamer(heoGamer);
					continue;
				}
				Debug.LogErrorFormat("CreateNewRoomByPlacementTask.FillPlayerSessions: playerSessionId list is empty, accountId = {0}", heoGamer.accountId);
				m_Callback(null);
				return;
			}
			Debug.LogErrorFormat("CreateNewRoomByPlacementTask.FillPlayerSessions: cannot find playerSessionId list by accountId = {0}", heoGamer.accountId);
			m_Callback(null);
			return;
		}
		m_Callback(property);
	}

	private void CreatePlayerSessionsForAccountIds(string gameSessionId, List<string> accountIds, Action<List<KeyValuePair<string, string>>> callback)
	{
		List<KeyValuePair<string, string>> r = new List<KeyValuePair<string, string>>();
		int inProgressGamerCount = accountIds.Count;
		bool noError = true;
		foreach (string accountId in accountIds)
		{
			CreatePlayerSessionRequest request = new CreatePlayerSessionRequest
			{
				PlayerId = accountId,
				GameSessionId = gameSessionId
			};
			new CreatePlayerSessionByServerTask(request, delegate(CreatePlayerSessionResponse response)
			{
				if (response == null)
				{
					Debug.LogErrorFormat("CreateNewRoomByPlacementTask.CreatePlayerSessionsForAccountIds:fail to create player session for accountId = {0}", accountId);
					noError = false;
				}
				else
				{
					r.Add(new KeyValuePair<string, string>(response.PlayerSession.PlayerId, response.PlayerSession.PlayerSessionId));
				}
				int num = inProgressGamerCount - 1;
				inProgressGamerCount = num;
				if (num == 0)
				{
					callback(noError ? r : null);
				}
			}).Start();
		}
	}

	private string GetQueueName(QueueType targetType, string queueName)
	{
		if (targetType == QueueType.BattleQueue)
		{
			if (queueName.Contains("Room"))
			{
				return queueName.Replace("Room", "Battle");
			}
			if (queueName.Contains("Battle"))
			{
				return queueName;
			}
			Debug.LogErrorFormat("CreateNewRoomByPlacementTask.GetQueueName: bad queueName = {0},target type = {1}", queueName, targetType);
			return queueName;
		}
		if (queueName.Contains("Battle"))
		{
			return queueName.Replace("Battle", "Room");
		}
		if (queueName.Contains("Room"))
		{
			return queueName;
		}
		Debug.LogErrorFormat("CreateNewRoomByPlacementTask.GetQueueName: bad queueName = {0},target type = {1}", queueName, targetType);
		return queueName;
	}
}
