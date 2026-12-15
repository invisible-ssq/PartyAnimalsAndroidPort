using System;
using System.Collections.Generic;
using NeoAi;
using Network;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

public class GamerInfoManagerNetworkEntity : MonoBehaviour, GamerInfoManager.IGamerInfoCallbacks, NetworkInfoManager.INetworkTypeChangedCallbacks, IEventHandler<ServerEventId>, ServerManager.IDisconnectAllClientsCallbacks
{
	private bool m_IsOwnerSetted = false;

	private const float kCountingDownDefaultTime = 10f;

	public float m_CountingDownTime;

	[NonSerialized]
	public bool isNeedWaitOriOwner = true;

	private GamerInfoManager m_GamerInfoManager;

	private bool m_EventRegistered = false;

	private List<GamerInfo> m_NewAddedGamerInfo = new List<GamerInfo>();

	private List<GamerInfo> m_ProcessedGamerInfo = new List<GamerInfo>();

	public bool isOwnerSetted
	{
		get
		{
			return m_IsOwnerSetted;
		}
		set
		{
			if (m_IsOwnerSetted != value)
			{
				m_IsOwnerSetted = value;
				Debug.LogFormat("[GamerInfoManagerNetworkEntity] new isOwnerSetted:{0}", m_IsOwnerSetted);
			}
		}
	}

	private void Start()
	{
		m_GamerInfoManager = GetComponent<GamerInfoManager>();
		m_GamerInfoManager.AddGamerInfoCallback(this);
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.AddNetworkTypeChangeCallback(this);
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
			{
				m_GamerInfoManager.shouldReassignTeam = true;
			}
			else
			{
				m_GamerInfoManager.shouldReassignTeam = false;
			}
		}
		if (BoltNetwork.isServer)
		{
			ServerManager.singleton.AddServerSceneDisconnectAllClientsCallbacksCallbacks(this);
			m_GamerInfoManager.SetCalculateTeamIndexSoloDelegate(CalculateTeamIndexSolo);
			m_GamerInfoManager.SetCalculateTeamIndexTeamDelegate(CalculateTeamIndexTeam);
			m_GamerInfoManager.SetCheckCalculateTeamIndexContidionDelegate(CheckCalculateTeamIndexContidion);
			m_GamerInfoManager.SetSetAiCtrlTypeDelegate(SetAllGamerInfoAiCtrlType);
		}
	}

	private bool CheckCalculateTeamIndexContidion(GamerInfo _gamerInfo)
	{
		if (_gamerInfo.waitingCharacterType == WaitingCharacterType.Spectator)
		{
			return false;
		}
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.MatchMode)
		{
			if (gameModeTeamType == GlobalVariables.GameModeTeamType.Unknown)
			{
				return false;
			}
			return true;
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
		{
			return SingletonMonoBehaviour<GamerInfoManager>.singleton.CheckCalculateTeamIndexContidion(_gamerInfo);
		}
		throw new Exception("networkType is null.");
	}

	private void Update()
	{
		if (BoltNetwork.isClient && !m_GamerInfoManager.isDisabled)
		{
			m_GamerInfoManager.isDisabled = true;
		}
		if (BoltNetwork.isServer)
		{
			if (!m_EventRegistered)
			{
				m_EventRegistered = true;
				AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeOwner, this);
				AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeAiDifficulty, this);
			}
			if (SingletonMonoBehaviour<OtherGamerInfoManager>.singleton != null)
			{
				UnityEngine.Object.Destroy(SingletonMonoBehaviour<OtherGamerInfoManager>.singleton);
			}
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType == NetworkInfoManager.NetworkType.RoomMode)
			{
				if (m_GamerInfoManager.allGamerInfo.Count - m_GamerInfoManager.allAiGamerInfo.Count <= 0)
				{
					isOwnerSetted = false;
					if (isNeedWaitOriOwner)
					{
						ResetCountingDownTime();
					}
					else
					{
						m_CountingDownTime = 0f;
					}
				}
				else
				{
					m_CountingDownTime -= Time.deltaTime;
				}
				if (!isOwnerSetted)
				{
					string ownerId = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ownerId;
					if (string.IsNullOrEmpty(ownerId))
					{
						if (m_GamerInfoManager.allGamerInfo.Count > 0)
						{
							GamerInfo gamerInfo = m_GamerInfoManager.allGamerInfo[0];
							string accountId = gamerInfo.accountId;
							if (!string.IsNullOrEmpty(accountId))
							{
								BoltConnection connection = ServerManager.singleton.GetConnection(accountId);
								if (connection != null)
								{
									LoginToken loginToken = (LoginToken)connection.AcceptToken;
									SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = gamerInfo.accountId;
									GlobalVariables.GameModeType gameModeType = (GlobalVariables.GameModeType)loginToken.gameModeType;
									SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType = gameModeType;
									SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.reselectCharacterEveryGame = true;
									SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ownerId = accountId;
									if (gameModeType == GlobalVariables.GameModeType.RandomSolo || gameModeType == GlobalVariables.GameModeType.RandomTeam)
									{
										int[] mapIndexList = HelperUtil.GenerateRandomMapList(gameModeType);
										SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.mapIndexListStr = HelperUtil.MapIndexListToStr(mapIndexList);
									}
									else
									{
										SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.mapIndexListStr = HelperUtil.ShuffleMapIndexListStr(loginToken.sceneName);
									}
									SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.UpdateCurMapId(0);
									SingletonMonoBehaviour<MapsLoopController>.singleton.SetRoomInfo(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
									ServerAgent.singleton.UpdateGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty, delegate(bool success)
									{
										Debug.LogFormat("[GamerInfoManagerNetworkEntity] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
									});
									isOwnerSetted = true;
									isNeedWaitOriOwner = false;
								}
								else
								{
									Debug.LogErrorFormat("[GamerInfoManagerNetworkEntity] GetConnection return null for accountId:{0}", accountId);
								}
							}
						}
					}
					else if (m_CountingDownTime > 0f)
					{
						for (int i = 0; i < m_GamerInfoManager.allGamerInfo.Count; i++)
						{
							GamerInfo gamerInfo2 = m_GamerInfoManager.allGamerInfo[i];
							if (gamerInfo2.accountId == ownerId)
							{
								SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = gamerInfo2.accountId;
								isOwnerSetted = true;
								isNeedWaitOriOwner = false;
								break;
							}
						}
					}
					else
					{
						for (int j = 0; j < m_GamerInfoManager.allGamerInfo.Count; j++)
						{
							GamerInfo gamerInfo3 = m_GamerInfoManager.allGamerInfo[j];
							if (!(gamerInfo3.accountId == "AiClientId"))
							{
								SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = gamerInfo3.accountId;
								EventSender.SendServerToSpecialClientEvent(ClientEventId.ChangeToOwner, SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId);
								isOwnerSetted = true;
								isNeedWaitOriOwner = false;
								break;
							}
						}
					}
				}
			}
			m_ProcessedGamerInfo.Clear();
			for (int k = 0; k < m_NewAddedGamerInfo.Count; k++)
			{
				GamerInfo gamerInfo4 = m_NewAddedGamerInfo[k];
				if (string.IsNullOrEmpty(gamerInfo4.accountId))
				{
					continue;
				}
				BoltConnection connection2 = ServerManager.singleton.GetConnection(gamerInfo4.accountId);
				if (connection2 == null)
				{
					continue;
				}
				LoginToken loginToken2 = (LoginToken)connection2.AcceptToken;
				List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(gamerInfo4.accountId);
				if (gamerInfoList.Count == 1)
				{
					gamerInfo4.gamerName = loginToken2.name;
				}
				else
				{
					for (int l = 0; l < gamerInfoList.Count; l++)
					{
						GamerInfo gamerInfo5 = gamerInfoList[l];
						gamerInfo5.gamerName = $"{loginToken2.name} · P{l + 1}";
					}
				}
				m_ProcessedGamerInfo.Add(gamerInfo4);
			}
			for (int m = 0; m < m_ProcessedGamerInfo.Count; m++)
			{
				GamerInfo item = m_ProcessedGamerInfo[m];
				m_NewAddedGamerInfo.Remove(item);
			}
		}
		else
		{
			if (!BoltNetwork.isClient)
			{
				return;
			}
			bool isSelfOwner = false;
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count > 0)
			{
				GamerInfo gamerInfo6 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo[0];
				if (gamerInfo6.accountId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId)
				{
					isSelfOwner = true;
				}
			}
			SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner = isSelfOwner;
		}
	}

	private void OnDestroy()
	{
		if (BoltNetwork.isServer && m_EventRegistered)
		{
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeOwner, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeAiDifficulty, this);
		}
		if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<NetworkInfoManager>.singleton.RemoveNetworkTypeChangeCallback(this);
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
			SingletonMonoBehaviour<GamerInfoManager>.singleton.isDisabled = false;
		}
		if (ServerManager.singleton != null)
		{
			ServerManager.singleton.RemoveDisconnectAllClientsCallbacksCallbacks(this);
		}
	}

	public void OnNetworkTypeChanged(NetworkInfoManager.NetworkType networkType)
	{
		if (networkType == NetworkInfoManager.NetworkType.MatchMode)
		{
			m_GamerInfoManager.shouldReassignTeam = true;
		}
		else
		{
			m_GamerInfoManager.shouldReassignTeam = false;
		}
	}

	private void SetAllGamerInfoAiCtrlType(bool isExistAiGamer)
	{
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			AiMainFacade.AiCtrlType aiCtrlType = AiMainFacade.AiCtrlType.Unknown;
			if (isExistAiGamer)
			{
				if (BoltNetwork.isServer)
				{
					aiCtrlType = ((gamerInfo.accountId == "AiClientId") ? AiMainFacade.AiCtrlType.HostedAi : AiMainFacade.AiCtrlType.Ctrl);
				}
				else if (BoltNetwork.isClient)
				{
					aiCtrlType = ((!(gamerInfo.accountId == "AiClientId")) ? ((!gamerInfo.controlGained) ? AiMainFacade.AiCtrlType.Ctrl : AiMainFacade.AiCtrlType.HostedCtrl) : AiMainFacade.AiCtrlType.Ai);
				}
			}
			gamerInfo.aiCtrlType = aiCtrlType;
		}
	}

	public void ResetCountingDownTime()
	{
		m_CountingDownTime = 10f;
	}

	private int CalculateTeamIndexSolo(GamerInfo _gamerInfo)
	{
		int i = 0;
		HashSet<int> hashSet = new HashSet<int>();
		List<HeoGamer> allGamers = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetAllGamers();
		for (int j = 0; j < allGamers.Count; j++)
		{
			HeoGamer heoGamer = allGamers[j];
			hashSet.Add(heoGamer.teamIndex);
			Debug.LogFormat("[GamerInfoManagerNetworkEntity] CalculateTeamIndexImpl occupied teamIndex:{0}", heoGamer.teamIndex);
		}
		for (; hashSet.Contains(i); i++)
		{
		}
		return i;
	}

	private int CalculateTeamIndexTeam(GamerInfo _gamerInfo)
	{
		int result = 0;
		int num = 0;
		int num2 = 0;
		HeoGamer gamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(_gamerInfo.accountId, _gamerInfo.sessionId);
		if (gamer != null && gamer.isReserved)
		{
			result = gamer.teamIndex;
		}
		else
		{
			List<HeoGamer> allGamers = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetAllGamers();
			for (int i = 0; i < allGamers.Count; i++)
			{
				gamer = allGamers[i];
				if (_gamerInfo.accountId != "AiClientId" && gamer.accountId == _gamerInfo.accountId && gamer.sessionId != _gamerInfo.sessionId)
				{
					result = gamer.teamIndex;
					break;
				}
				if (gamer.teamIndex == 1)
				{
					num++;
				}
				else if (gamer.teamIndex == 2)
				{
					num2++;
				}
			}
			if (num > num2)
			{
				result = 2;
			}
		}
		return result;
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ServerEventId.ChangeOwner:
		{
			int intParam = eventTemplate.GetIntParam(0);
			for (int j = 0; j < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; j++)
			{
				GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[j];
				if (gamerInfo2.indexInRoom == intParam && gamerInfo2.accountId != "AiClientId")
				{
					SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = gamerInfo2.accountId;
					EventSender.SendServerToSpecialClientEvent(ClientEventId.ChangeToOwner, SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId);
				}
			}
			break;
		}
		case ServerEventId.ChangeAiDifficulty:
		{
			int intParam = eventTemplate.GetIntParam(0);
			int intParam2 = eventTemplate.GetIntParam(1);
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allAiGamerInfo[i];
				if (gamerInfo.indexInRoom == intParam)
				{
					gamerInfo.aiDifficulty = (GlobalVariables.AiDifficulty)intParam2;
					break;
				}
			}
			break;
		}
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
		if (BoltNetwork.isServer)
		{
			m_NewAddedGamerInfo.Add(gamerInfo);
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		if (!BoltNetwork.isServer)
		{
			return;
		}
		if (gamerInfo.accountId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId && m_GamerInfoManager.allGamerInfo.Count > 0)
		{
			bool flag = false;
			GamerInfo gamerInfo2 = null;
			for (int i = 0; i < m_GamerInfoManager.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo3 = m_GamerInfoManager.allGamerInfo[i];
				if (gamerInfo3.accountId == gamerInfo.accountId)
				{
					flag = true;
					break;
				}
				if (gamerInfo3.accountId != "AiClientId")
				{
					gamerInfo2 = gamerInfo3;
				}
			}
			if (!flag && gamerInfo2 != null)
			{
				SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = gamerInfo2.accountId;
				EventSender.SendServerToSpecialClientEvent(ClientEventId.ChangeToOwner, SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId);
			}
		}
		if (m_NewAddedGamerInfo.Contains(gamerInfo))
		{
			m_NewAddedGamerInfo.Remove(gamerInfo);
		}
		if (string.IsNullOrEmpty(gamerInfo.accountId))
		{
			return;
		}
		BoltConnection connection = ServerManager.singleton.GetConnection(gamerInfo.accountId);
		if (connection == null)
		{
			return;
		}
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(gamerInfo.accountId);
		if (gamerInfoList == null)
		{
			return;
		}
		if (gamerInfoList.Count == 1)
		{
			gamerInfoList[0].gamerName = loginToken.name;
			return;
		}
		for (int j = 0; j < gamerInfoList.Count; j++)
		{
			GamerInfo gamerInfo4 = gamerInfoList[j];
			gamerInfo4.gamerName = $"{loginToken.name} · P{j + 1}";
		}
	}

	void ServerManager.IDisconnectAllClientsCallbacks.OnDisconnectAllClients(StatusCode statusCode)
	{
		if (statusCode == StatusCode.MigrateServer_Server && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.isLanMode)
		{
			isNeedWaitOriOwner = true;
		}
	}
}
