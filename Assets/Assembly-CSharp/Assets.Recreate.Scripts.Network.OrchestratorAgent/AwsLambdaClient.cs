using System;
using System.Collections.Generic;
using System.Linq;
using SystemConfig;
using Amazon;
using Assets.Recreate.Scripts.Network.Account;
using Network.Account;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network;
using Recreate.Scripts.Network.Account;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Rsa;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent;

internal class AwsLambdaClient
{
	protected static AwsLambdaClient s_Singleton;

	private JObject m_Config = null;

	private bool m_IsRefreshingJwt = false;

	private List<AwsLambdaRequestMission> m_RequestCacheList = new List<AwsLambdaRequestMission>();

	public static AwsLambdaClient singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				s_Singleton = new AwsLambdaClient();
			}
			return s_Singleton;
		}
	}

	private Uri LoginUri { get; set; }

	private Uri ServerLogicUri { get; set; }

	private string Jwt { get; set; }

	private AwsLambdaClientInfo ClientInfo { get; set; }

	public Action<string> needReloginCallback { private get; set; }

	private JObject serverConfig
	{
		get
		{
			JObject jObject = new JObject();
			string regionString = GetRegionString(SingletonMonoBehaviour<StaticGameInfo>.singleton.region);
			string key = SingletonMonoBehaviour<StaticGameInfo>.singleton.stage switch
			{
				StaticGameInfo.Stage.Product => "Prod", 
				StaticGameInfo.Stage.Test => "Test", 
				_ => "Dev", 
			};
			jObject["Enable"] = m_Config["Steam"][regionString][key]["Enable"];
			string key2 = (string)m_Config["Steam"][regionString][key]["NoticeKey"];
			jObject["Notice"] = GetNoticeByLanguage((JObject)m_Config["Notices"][key2]);
			return jObject;
		}
	}

	public AwsLambdaClient()
	{
		ClientInfo = new AwsLambdaClientInfo();
	}

	public void GetServerInfo(Action<ServerInfoResult> callback)
	{
		new GetConfigTask(delegate(string configResponse)
		{
			ServerInfoResult result = new ServerInfoResult();
			if (string.IsNullOrEmpty(configResponse))
			{
				Debug.LogErrorFormat("GetServerInfo: error = {0}", configResponse);
				result.code = ServerInfoResult.ServerInfoResultCode.Error;
				callback?.Invoke(result);
			}
			else
			{
				m_Config = (JObject)JsonConvert.DeserializeObject(configResponse);
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.region == StaticGameInfo.Region.Unknown)
				{
					new GetLocationTask((JArray)m_Config["LocationService"][GetStageString(SingletonMonoBehaviour<StaticGameInfo>.singleton.stage)], delegate(string locationResult)
					{
						Debug.LogFormat("GetServerInfo.GetLocationTask: {0}", locationResult);
						HandleLocation(locationResult);
						result.code = ServerInfoResult.ServerInfoResultCode.Success;
						result.isServerAvailable = bool.Parse((string)serverConfig["Enable"]);
						result.serverNotice = (string)serverConfig["Notice"];
						callback?.Invoke(result);
					}).Start();
				}
				else
				{
					result.code = ServerInfoResult.ServerInfoResultCode.Success;
					result.isServerAvailable = bool.Parse((string)serverConfig["Enable"]);
					result.serverNotice = (string)serverConfig["Notice"];
					callback?.Invoke(result);
				}
			}
		}).Start();
	}

	public void Auth(string sessionTicket, string userId, string role, Action<JObject> callback)
	{
		if (m_Config != null)
		{
			ContinueAuth(sessionTicket, userId, role, callback);
			return;
		}
		new GetConfigTask(delegate(string configResponse)
		{
			if (string.IsNullOrEmpty(configResponse))
			{
				Debug.LogErrorFormat("Auth: Get url config error = {0}", configResponse);
				callback?.Invoke(null);
			}
			else
			{
				m_Config = (JObject)JsonConvert.DeserializeObject(configResponse);
				ContinueAuth(sessionTicket, userId, role, callback);
			}
		}).Start();
	}

	public void AuthByQueueTicket(Action<JObject> callback)
	{
		if (!ClientInfo.isInQueue)
		{
			Debug.LogErrorFormat("AuthByQueueTicket: client is not in queue!");
			callback(null);
			return;
		}
		JObject jObject = new JObject();
		if (ClientInfo.isInQueue)
		{
			jObject["queueTicket"] = ClientInfo.queueTicket;
		}
		else
		{
			jObject["sessionTicket"] = ClientInfo.authRequest["sessionTicket"];
			if (!string.IsNullOrEmpty((string)jObject["sessionTicket"]))
			{
				jObject["appId"] = AutoCreateSingleton<SteamScript>.singleton.GetAppId();
			}
			jObject["userId"] = ClientInfo.authRequest["userId"];
			jObject["role"] = ClientInfo.authRequest["role"];
		}
		jObject["version"] = DataHelpers.GetVersionNumber(Application.version);
		if (ClientInfo.authRequest["redPill"] != null)
		{
			long num = DataHelpers.ConvertDateTimeToJsTime(DateTime.UtcNow);
			jObject["redPill"] = ClientInfo.authRequest["redPill"];
			jObject["localTime"] = num;
		}
		string bodyString = jObject.ToString();
		new AwsLambdaAuthTask(AwsLambdaAuthTask.Type.FixedRegion, bodyString, SingletonMonoBehaviour<StaticGameInfo>.singleton.region, null, delegate(StaticGameInfo.Region region, JObject result)
		{
			HandleAuthData(result, callback);
		}).Start();
	}

	private void ContinueAuth(string sessionTicket, string userId, string role, Action<JObject> callback)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.region == StaticGameInfo.Region.Unknown)
		{
			new GetLocationTask((JArray)m_Config["LocationService"][GetStageString(SingletonMonoBehaviour<StaticGameInfo>.singleton.stage)], delegate(string result)
			{
				Debug.LogFormat("GetLocationTask: {0}", result);
				HandleLocation(result);
				ContinueAuth2(sessionTicket, userId, role, callback);
			}).Start();
		}
		else
		{
			ContinueAuth2(sessionTicket, userId, role, callback);
		}
	}

	private void ContinueAuth2(string sessionTicket, string userId, string role, Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["sessionTicket"] = sessionTicket;
		if (!string.IsNullOrEmpty(sessionTicket))
		{
			jObject["appId"] = AutoCreateSingleton<SteamScript>.singleton.GetAppId();
		}
		jObject["userId"] = userId;
		jObject["role"] = role;
		jObject["version"] = DataHelpers.GetVersionNumber(Application.version);
		string redPillKey = HelperUtil.GetRedPillKey();
		if (!string.IsNullOrEmpty(redPillKey))
		{
			if (!RSAUtils.PubKeyExist())
			{
				jObject["redPill"] = redPillKey;
			}
			else
			{
				long num = DataHelpers.ConvertDateTimeToJsTime(DateTime.UtcNow);
				jObject["localTime"] = num;
				jObject["redPill"] = RSAUtils.SignData(num.ToString(), redPillKey);
				jObject["signer"] = RSAUtils.GetSigner();
			}
		}
		ClientInfo.authRequest = (JObject)jObject.DeepClone();
		string bodyString = jObject.ToString();
		new AwsLambdaAuthTask(AwsLambdaAuthTask.Type.FlexRegion, bodyString, SingletonMonoBehaviour<StaticGameInfo>.singleton.region, LocationManager.GetRegionListByDistance(SingletonMonoBehaviour<StaticGameInfo>.singleton.region, GetRegionPositions()), delegate(StaticGameInfo.Region region, JObject result)
		{
			if (region != SingletonMonoBehaviour<StaticGameInfo>.singleton.region)
			{
				Debug.LogFormat("Region updated by login: {0}", region);
				UpdateInfoByRegion(region);
			}
			HandleAuthData(result, callback);
		}).Start();
	}

	private void HandleAuthData(JObject data, Action<JObject> callback)
	{
		Debug.LogFormat("Auth data received: {0}", data);
		if (data == null)
		{
			ClientInfo.isInQueue = false;
			callback?.Invoke(null);
			return;
		}
		if (AwsLambdaResponseErrorChecker.HasError((string)data["code"]))
		{
			ClientInfo.isInQueue = false;
			JObject jObject = (JObject)data.DeepClone();
			jObject["serverConfig"] = serverConfig;
			jObject["targetData"] = new JObject();
			jObject["targetData"]["code"] = data["code"];
			callback?.Invoke(jObject);
			return;
		}
		if (AwsLambdaResponseErrorChecker.IsInQueue((string)data["code"]))
		{
			ClientInfo.isInQueue = true;
			ClientInfo.queueTicket = (string)data["queueTicket"];
			JObject jObject2 = (JObject)data.DeepClone();
			jObject2["serverConfig"] = serverConfig;
			jObject2["targetData"] = new JObject();
			jObject2["targetData"]["code"] = data["code"];
			jObject2["targetData"]["ticket"] = data["ticket"];
			jObject2["targetData"]["queueTicket"] = data["queueTicket"];
			jObject2["targetData"]["queuePosition"] = data["queuePosition"];
			jObject2["targetData"]["estimateTime"] = data["estimateTime"];
			callback?.Invoke(jObject2);
			return;
		}
		ClientInfo.isInQueue = false;
		JObject jObject3 = (JObject)data.DeepClone();
		if (data["region"] != null)
		{
			ClientInfo.SetRegion((string)data["region"]);
		}
		jObject3["serverConfig"] = serverConfig;
		Jwt = (string)data["jwt"];
		jObject3["targetData"] = new JObject();
		jObject3["targetData"]["code"] = "0";
		jObject3["targetData"]["userId"] = jObject3["userId"];
		jObject3["targetData"]["now"] = jObject3["now"];
		jObject3["targetData"]["roomQueueName"] = jObject3["roomQueueName"];
		jObject3["targetData"]["fleets"] = jObject3["fleets"];
		callback?.Invoke(jObject3);
	}

	private void RefreshJwt()
	{
		Debug.LogFormat("RefreshJwt");
		m_IsRefreshingJwt = true;
		string value = (string)ClientInfo.authRequest["redPill"];
		if (!string.IsNullOrEmpty(value))
		{
			long num = DataHelpers.ConvertDateTimeToJsTime(DateTime.UtcNow);
			ClientInfo.authRequest["localTime"] = num;
		}
		if (AccountManager.singleton.authChannel == AccountManager.AuthChannel.STEAM)
		{
			new GetSteamSessionTicketTask(delegate(string ticket)
			{
				if (string.IsNullOrEmpty(ticket))
				{
					m_RequestCacheList.Clear();
					needReloginCallback?.Invoke(null);
				}
				else
				{
					ClientInfo.authRequest["sessionTicket"] = ticket;
					ContinueRefreshJwt();
				}
			}).Start();
		}
		else
		{
			ContinueRefreshJwt();
		}
	}

	private void ContinueRefreshJwt()
	{
		string postBody = ClientInfo.authRequest.ToString();
		new BestHttpRequestForAwsTask(LoginUri, null, postBody, delegate(string s)
		{
			m_IsRefreshingJwt = false;
			if (s == null)
			{
				m_RequestCacheList.Clear();
				needReloginCallback?.Invoke(null);
			}
			else
			{
				JObject jObject = (JObject)JsonConvert.DeserializeObject(s);
				if (AwsLambdaResponseErrorChecker.HasNoError((string)jObject["code"]))
				{
					Jwt = (string)jObject["jwt"];
					ContinueRequests();
				}
				else
				{
					m_RequestCacheList.Clear();
					needReloginCallback?.Invoke(s);
				}
			}
		}).Execute();
	}

	private void ContinueRequests()
	{
		while (m_RequestCacheList.Count > 0)
		{
			AwsLambdaRequestMission awsLambdaRequestMission = m_RequestCacheList[0];
			m_RequestCacheList.RemoveAt(0);
			Requesting(awsLambdaRequestMission.request, awsLambdaRequestMission.callback);
		}
	}

	public void CreateRoom(string placementId, int maximumPlayerSessionCount, string gameSessionName, Action<JObject> callback)
	{
		JObject jObject = new JObject
		{
			["Operation"] = "CreateRoom",
			["MaximumPlayerSessionCount"] = maximumPlayerSessionCount,
			["GameSessionName"] = gameSessionName,
			["PlacementId"] = placementId,
			["version"] = DataHelpers.GetVersionNumber(Application.version)
		};
		JArray jArray = new JArray();
		JObject item = new JObject
		{
			["Key"] = "isRoomMode",
			["Value"] = true.ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "queueName",
			["Value"] = AccountManager.singleton.accountInfo.roomQueueName
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "guid",
			["Value"] = Guid.NewGuid().ToString("N")
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "createTime",
			["Value"] = (DateTime.UtcNow.Ticks / 10000000).ToString()
		};
		jArray.Add(item);
		item = new JObject
		{
			["Key"] = "placementId",
			["Value"] = placementId
		};
		jArray.Add(item);
		jObject["GameProperties"] = jArray;
		jObject["PlayerLatencies"] = GetPlayerLatencies();
		PrepareRequest(jObject, callback);
	}

	private JArray GetPlayerLatencies()
	{
		List<KeyValuePair<RegionEndpoint, int>> pings = GameLiftPingHelper.singleton.GetPings();
		JArray jArray = new JArray();
		string id = AccountManager.singleton.accountInfo.id;
		if (pings != null)
		{
			foreach (KeyValuePair<RegionEndpoint, int> item in pings)
			{
				JObject jObject = new JObject();
				jObject["RegionIdentifier"] = item.Key.SystemName;
				jObject["PlayerId"] = id;
				jObject["LatencyInMilliseconds"] = GameLiftPingHelper.singleton.GetPing(item.Key);
				jArray.Add(jObject);
			}
		}
		return jArray;
	}

	public void RefreshCognito(RegionEndpoint region, Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "GetCognitoId";
		PrepareRequest(jObject, callback);
	}

	public void CreatePlayerSession(string gameSessionId, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "CreatePlayerSession",
			["GameSessionId"] = gameSessionId,
			["UserId"] = AccountManager.singleton.accountInfo.id,
			["Version"] = DataHelpers.GetVersionNumber(Application.version)
		};
		PrepareRequest(request, callback);
	}

	public void GetBasicData(Action<JObject> callback)
	{
		JObject request = new JObject { ["Operation"] = "GetBasicData" };
		PrepareRequest(request, callback);
	}

	public void GetBasicData(List<string> ids, Action<JObject> callback)
	{
		JObject jObject = new JObject { ["Operation"] = "GetBasicData" };
		JArray jArray = new JArray();
		for (int i = 0; i < ids.Count; i++)
		{
			jArray.Add(ids[i]);
		}
		jObject["UserIds"] = jArray;
		PrepareRequest(jObject, callback);
	}

	public void ChangeDisplayName(string displayName, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "ChangeDisplayName",
			["DisplayName"] = displayName
		};
		PrepareRequest(request, callback);
	}

	public void ChangeAvatar(int avatarId, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "ChangeAvatar",
			["AvatarId"] = avatarId
		};
		PrepareRequest(request, callback);
	}

	public void ListRoom(int skip, int count, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "ListRoom",
			["skip"] = skip,
			["count"] = count
		};
		PrepareRequest(request, callback);
	}

	public void ListP2PRoom(int skip, int count, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "ListLocalRoom",
			["skip"] = skip,
			["count"] = count
		};
		PrepareRequest(request, callback);
	}

	private void PrepareRequest(JObject request, Action<JObject> callback)
	{
		if (m_IsRefreshingJwt)
		{
			m_RequestCacheList.Add(new AwsLambdaRequestMission
			{
				request = request,
				callback = callback
			});
		}
		else
		{
			Requesting(request, callback);
		}
	}

	private void Requesting(JObject request, Action<JObject> callback)
	{
		try
		{
			Debug.LogFormat("Requesting: {0}", request);
			string postBody = request.ToString();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("jwt", Jwt);
			if (request["Operation"] != null && (string)request["Operation"] == "CreateRoom")
			{
				new BestHttpRequestTask(ServerLogicUri, dictionary, postBody, delegate(string s)
				{
					if (s == null)
					{
						callback?.Invoke(null);
					}
					else
					{
						JObject jObject2 = (JObject)JsonConvert.DeserializeObject(s);
						if (AwsLambdaResponseErrorChecker.IsJwtExpiredError((string)jObject2["code"]))
						{
							m_RequestCacheList.Add(new AwsLambdaRequestMission
							{
								request = request,
								callback = callback
							});
							RefreshJwt();
						}
						else
						{
							callback?.Invoke(jObject2);
						}
					}
				}).Execute();
				return;
			}
			new BestHttpRequestForAwsTask(ServerLogicUri, dictionary, postBody, delegate(string s)
			{
				if (s == null)
				{
					callback?.Invoke(null);
				}
				else
				{
					JObject jObject = (JObject)JsonConvert.DeserializeObject(s);
					if (AwsLambdaResponseErrorChecker.IsJwtExpiredError((string)jObject["code"]))
					{
						m_RequestCacheList.Add(new AwsLambdaRequestMission
						{
							request = request,
							callback = callback
						});
						RefreshJwt();
					}
					else
					{
						callback?.Invoke(jObject);
					}
				}
			}).Execute();
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("AwsLambdaClient.Requesting: exception = {0}, {1}", ex.GetType(), ex.Message);
		}
	}

	private string GetNoticeByLanguage(JObject noticeObject)
	{
		return AutoCreateSingleton<DisplayConfig>.singleton.language switch
		{
			Language.ChineseSimplified => (string)noticeObject["zhs"], 
			Language.ChineseTraditional => (string)noticeObject["zht"], 
			_ => (string)noticeObject["en"], 
		};
	}

	private void HandleLocation(string location)
	{
		string commandLine = Environment.CommandLine;
		Debug.LogFormat("CommandLine: {0}", commandLine);
		string[] source = commandLine.Split(' ');
		if (source.Contains("--region-cn"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Cn;
			Debug.Log("HandleLocation: now in Cn region by command");
		}
		else if (source.Contains("--region-cn-west"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.CnWest;
			Debug.Log("HandleLocation: now in CnWest region by command");
		}
		else if (source.Contains("--region-na"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Na;
			Debug.Log("HandleLocation: now in Na region by command");
		}
		else if (source.Contains("--region-sa"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Sa;
			Debug.Log("HandleLocation: now in Sa region by command");
		}
		else if (source.Contains("--region-as"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.As;
			Debug.Log("HandleLocation: now in As region by command");
		}
		else if (source.Contains("--region-eu"))
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Eu;
			Debug.Log("HandleLocation: now in Eu region by command");
		}
		else if (string.IsNullOrEmpty(location))
		{
			List<KeyValuePair<RegionEndpoint, int>> pings = GameLiftPingHelper.singleton.GetPings();
			if (pings != null && pings.Count > 0 && pings[0].Value != int.MaxValue)
			{
				RegionEndpoint key = pings[0].Key;
				StaticGameInfo.Region region = GetGatewayRegionByPingRegion(key);
				if (region == StaticGameInfo.Region.Unknown)
				{
					region = StaticGameInfo.Region.Na;
				}
				SingletonMonoBehaviour<StaticGameInfo>.singleton.region = region;
				Debug.LogFormat("HandleLocation: now in region by ping, {0}, {1}", pings[0].Key, pings[0].Value);
			}
			else
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Na;
				if (pings == null || pings.Count == 0)
				{
					Debug.LogFormat("HandleLocation: now in Na region by ping, all ping overtime!");
				}
				else
				{
					Debug.LogFormat("HandleLocation: now in Na region by ping, first region is {0}, ping is {1}", pings[0].Key, pings[0].Value);
				}
			}
		}
		else
		{
			List<StaticGameInfo.Region> gatewaysByLocation = GetGatewaysByLocation(location);
			if (gatewaysByLocation.Count > 1)
			{
				Debug.LogFormat("HandleLocation: multiple gateways = {0}", GatewaysToString(gatewaysByLocation));
				List<KeyValuePair<RegionEndpoint, int>> pings2 = GameLiftPingHelper.singleton.GetPings();
				if (pings2 != null && pings2.Count > 0 && pings2[0].Value != int.MaxValue)
				{
					RegionEndpoint key2 = pings2[0].Key;
					StaticGameInfo.Region gatewayRegionByPingRegion = GetGatewayRegionByPingRegion(key2);
					StaticGameInfo.Region region2 = StaticGameInfo.Region.Unknown;
					foreach (StaticGameInfo.Region item in gatewaysByLocation)
					{
						if (item == gatewayRegionByPingRegion)
						{
							region2 = item;
							break;
						}
					}
					if (region2 == StaticGameInfo.Region.Unknown)
					{
						Debug.LogErrorFormat("HandleLocation: gateways do not have region by ping = {0}", gatewayRegionByPingRegion);
						SingletonMonoBehaviour<StaticGameInfo>.singleton.region = gatewaysByLocation[0];
					}
					else
					{
						SingletonMonoBehaviour<StaticGameInfo>.singleton.region = region2;
					}
				}
				else
				{
					SingletonMonoBehaviour<StaticGameInfo>.singleton.region = gatewaysByLocation[0];
				}
			}
			else if (gatewaysByLocation.Count == 1)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.region = gatewaysByLocation[0];
			}
			else
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.region = StaticGameInfo.Region.Na;
			}
		}
		UpdateInfoByRegion(SingletonMonoBehaviour<StaticGameInfo>.singleton.region);
	}

	private StaticGameInfo.Region GetGatewayRegionByPingRegion(RegionEndpoint endpoint)
	{
		string systemName = endpoint.SystemName;
		foreach (JProperty item in (IEnumerable<JToken>)m_Config["Steam"])
		{
			string name = item.Name;
			JArray jArray = (JArray)item.Value["PingRegions"];
			foreach (JToken item2 in jArray)
			{
				string text = (string)item2;
				if (systemName == text)
				{
					Debug.LogFormat("GetGatewayRegionByPingRegion: ping endpoint = {0}, gateway = {1}", endpoint, name);
					return ConvertStringToRegion(name);
				}
			}
		}
		Debug.LogErrorFormat("GetGatewayRegionByPingRegion: cannot find gateway for ping endpoint = {0}", endpoint);
		return StaticGameInfo.Region.Unknown;
	}

	private List<StaticGameInfo.Region> GetGatewaysByLocation(string location)
	{
		List<StaticGameInfo.Region> list = new List<StaticGameInfo.Region>();
		foreach (JProperty item in (IEnumerable<JToken>)m_Config["Steam"])
		{
			string name = item.Name;
			JObject jObject = (JObject)item.Value;
			if ((string)jObject["Location"]["Region"] == location)
			{
				list.Add(ConvertStringToRegion(name));
			}
		}
		Debug.LogFormat("GetGatewaysByLocation: location = {0}, gateways = {1}", location, GatewaysToString(list));
		return list;
	}

	private void UpdateInfoByRegion(StaticGameInfo.Region region)
	{
		Debug.LogFormat("UpdateInfoByRegion: region = {0}", region);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.region = region;
		string stageString = GetStageString(SingletonMonoBehaviour<StaticGameInfo>.singleton.stage);
		string regionString = GetRegionString(region);
		LoginUri = new Uri((string)m_Config["Steam"][regionString][stageString]["LoginUrl"]);
		ServerLogicUri = new Uri((string)m_Config["Steam"][regionString][stageString]["LogicUrl"]);
	}

	public Uri GetLoginUrlByRegion(StaticGameInfo.Region region)
	{
		string stageString = GetStageString(SingletonMonoBehaviour<StaticGameInfo>.singleton.stage);
		string regionString = GetRegionString(region);
		return new Uri((string)m_Config["Steam"][regionString][stageString]["LoginUrl"]);
	}

	private string GetRegionString(StaticGameInfo.Region region)
	{
		switch (region)
		{
		case StaticGameInfo.Region.Cn:
			return "CN";
		case StaticGameInfo.Region.CnWest:
			return "CNWest";
		case StaticGameInfo.Region.Na:
			return "NA";
		case StaticGameInfo.Region.Sa:
			return "SA";
		case StaticGameInfo.Region.As:
			return "AS";
		case StaticGameInfo.Region.Eu:
			return "EU";
		default:
			Debug.LogErrorFormat("GetConfigRegionString: bad region = {0}", region);
			return "NA";
		}
	}

	private StaticGameInfo.Region ConvertStringToRegion(string s)
	{
		switch (s)
		{
		case "CN":
			return StaticGameInfo.Region.Cn;
		case "CNWest":
			return StaticGameInfo.Region.CnWest;
		case "NA":
			return StaticGameInfo.Region.Na;
		case "SA":
			return StaticGameInfo.Region.Sa;
		case "AS":
			return StaticGameInfo.Region.As;
		case "EU":
			return StaticGameInfo.Region.Eu;
		default:
			Debug.LogErrorFormat("ConvertStringToRegion: bad region string = {0}", s);
			return StaticGameInfo.Region.Na;
		}
	}

	private string GetStageString(StaticGameInfo.Stage stage)
	{
		return stage switch
		{
			StaticGameInfo.Stage.Product => "Prod", 
			StaticGameInfo.Stage.Test => "Test", 
			_ => "Dev", 
		};
	}

	public void StartMatchmaking(Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "StartMatchmaking";
		jObject["ConfigurationName"] = "Dev";
		JArray jArray = new JArray();
		if (LobbyManager.singleton.isInLobby())
		{
			List<string> memberIds = LobbyManager.singleton.GetMemberIds();
			foreach (string item2 in memberIds)
			{
				JObject item = new JObject { ["PlayerId"] = item2 };
				jArray.Add(item);
			}
		}
		else
		{
			JObject jObject2 = new JObject { ["PlayerId"] = AccountManager.singleton.accountInfo.id };
			JObject jObject3 = new JObject();
			List<KeyValuePair<RegionEndpoint, int>> pings = GameLiftPingHelper.singleton.GetPings();
			if (pings != null && pings.Count > 1)
			{
				jObject3[pings[0].Key.SystemName] = pings[0].Value;
			}
			jObject2["LatencyInMs"] = jObject3;
			jArray.Add(jObject2);
		}
		jObject["Players"] = jArray;
		PrepareRequest(jObject, callback);
	}

	public void StopMatchmaking(string ticketId, Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "StopMatchmaking";
		jObject["TicketId"] = ticketId;
		PrepareRequest(jObject, callback);
	}

	public void DescribeMatchmaking(JArray ticketIds, Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "DescribeMatchmaking";
		jObject["TicketIds"] = ticketIds;
		PrepareRequest(jObject, callback);
	}

	public void DescribeGameSession(string gameSessionId, Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "DescribeGameSession";
		jObject["GameSessionId"] = gameSessionId;
		PrepareRequest(jObject, callback);
	}

	public void DescribeGameSessionPlacement(string placementId, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "DescribeRoomPlacement",
			["PlacementId"] = placementId
		};
		PrepareRequest(request, callback);
	}

	public void StopGameSessionPlacement(string placementId, Action<JObject> callback)
	{
		JObject request = new JObject
		{
			["Operation"] = "StopRoomPlacement",
			["PlacementId"] = placementId
		};
		PrepareRequest(request, callback);
	}

	public void CheckPlayerSession(Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "CheckPlayerSession";
		PrepareRequest(jObject, callback);
	}

	public void ClearPlayerSession(Action<JObject> callback)
	{
		JObject jObject = new JObject();
		jObject["Operation"] = "ClearPlayerSession";
		PrepareRequest(jObject, callback);
	}

	private string GatewaysToString(List<StaticGameInfo.Region> list)
	{
		string text = "";
		foreach (StaticGameInfo.Region item in list)
		{
			text = text + item.ToString() + ",";
		}
		return text;
	}

	private List<KeyValuePair<StaticGameInfo.Region, Tuple<float, float>>> GetRegionPositions()
	{
		List<KeyValuePair<StaticGameInfo.Region, Tuple<float, float>>> list = new List<KeyValuePair<StaticGameInfo.Region, Tuple<float, float>>>();
		foreach (JProperty item in (IEnumerable<JToken>)m_Config["Steam"])
		{
			StaticGameInfo.Region key = ConvertStringToRegion(item.Name);
			Tuple<float, float> value = new Tuple<float, float>((float)item.Value["Location"]["Lat"], (float)item.Value["Location"]["Long"]);
			list.Add(new KeyValuePair<StaticGameInfo.Region, Tuple<float, float>>(key, value));
		}
		return list;
	}
}
