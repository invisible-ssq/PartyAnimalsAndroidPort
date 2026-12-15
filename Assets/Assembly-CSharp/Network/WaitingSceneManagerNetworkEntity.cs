using System.Collections.Generic;
using System.Linq;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

namespace Network;

public class WaitingSceneManagerNetworkEntity : BaseNetworkEntityWithoutState, ServerManager.IClientConnectionCallbacks, IEventHandler<ServerEventId>, GamepadManager.IPlayerButtonClickedCallbacks
{
	private const float kEndRoomTime = 3600f;

	private StartGame m_StartGame;

	private List<GamerInfo> m_Team1ColumnGamerInfos = new List<GamerInfo>();

	private List<GamerInfo> m_Team2ColumnGamerInfos = new List<GamerInfo>();

	private List<GamerInfo> m_SpectatorColumnGamerInfos = new List<GamerInfo>();

	private float m_RoomStartTime = 0f;

	private float m_AfkTime;

	private float m_MaxAfkTime;

	private float m_AfkWarningTime;

	protected override void Awake()
	{
		base.Awake();
		Debug.Log("[WaitingSceneManagerNetworkEntity] Awake");
		m_MaxAfkTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("MaxAfkTimeInRoom", 300f);
		m_AfkWarningTime = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("AfkWarningTimeInRoom", 30f);
		if (BoltNetwork.isRunning)
		{
			m_RoomStartTime = Time.realtimeSinceStartup;
			if (BoltNetwork.isClient)
			{
				SingletonMonoBehaviour<WaitingSceneManager>.singleton.isDisabled = true;
			}
		}
	}

	private void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && !SingletonMonoBehaviour<NetworkInfoManager>.singleton.isLanMode && !ServerManager.singleton.isServerEnded && Time.realtimeSinceStartup - m_RoomStartTime > 3600f)
		{
			ServerManager.singleton.isServerEnded = true;
			ServerAgent.singleton.EndServer();
		}
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			return;
		}
		if (!KMInput.anyKeyDown && KMInput.GetAxis("Mouse X") + KMInput.GetAxis("Mouse Y") == 0f)
		{
			m_AfkTime += Time.deltaTime;
			if (m_AfkTime >= m_MaxAfkTime)
			{
				EventSender.SendClientToServerEvent(ServerEventId.ExitGame, StatusCode.AwayFromKeyboard_Room_Server.ToString());
				m_AfkTime -= 2f;
			}
		}
		else
		{
			m_AfkTime = 0f;
		}
		if (m_AfkTime >= m_MaxAfkTime - m_AfkWarningTime - 1f)
		{
			SingletonMonoBehaviour<WaitingSceneManager>.singleton.showAfkWarning = true;
		}
		else
		{
			SingletonMonoBehaviour<WaitingSceneManager>.singleton.showAfkWarning = false;
		}
	}

	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<WaitingSceneManager>.singleton.coverBlankSlotAction = CoverBlankSlotActionImpl;
			foreach (KeyValuePair<string, BoltConnection> item in ServerManager.singleton.clientIdToConnectionDic)
			{
				ClientConnectedImpl(item.Value);
			}
			ServerManager.singleton.AddClientConnectionCallbacks(this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.AddLocalCharacter, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.SetPrivateRoom, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RemoveGamer, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RemoveAllAccountGamer, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.CloseSeat, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.OpenSeat, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeRoomIndex, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeRoomIndexInRange, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ToNextTeam, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ToPrevTeam, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeAccountName, this);
			HelperUtil.BoltInstantiateScopeAll(BoltPrefabs.MigrateServerInfoNetworkEntity);
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddPlayerButtonClickedCallbacks(this);
		}
		GameObject gameObject = new GameObject("StartGame");
		m_StartGame = gameObject.AddComponent<StartGame>();
	}

	private void OnDestroy()
	{
		if (BoltNetwork.isServer)
		{
			if (ServerManager.singleton != null)
			{
				ServerManager.singleton.RemoveClientConnectionCallback(this);
			}
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.AddLocalCharacter, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.SetPrivateRoom, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RemoveGamer, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RemoveAllAccountGamer, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.CloseSeat, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.OpenSeat, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeRoomIndex, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeRoomIndexInRange, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ToNextTeam, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ToPrevTeam, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeAccountName, this);
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemovePlayerButtonClickedCallbacks(this);
		}
	}

	private void SyncAllWaitingCharactersToConnection(BoltConnection boltConnection)
	{
		Debug.LogFormat("[WaitingSceneManagerNetworkEntity] allWaitingCharacters.Count:{0}.", SingletonMonoBehaviour<WaitingSceneManager>.singleton.allWaitingCharacters.Count);
		foreach (KeyValuePair<string, List<WaitingCharacter>> allWaitingCharacter in SingletonMonoBehaviour<WaitingSceneManager>.singleton.allWaitingCharacters)
		{
			Debug.LogFormat("[WaitingSceneManagerNetworkEntity] accountId:{0}, waitingCharacter count:{1}.", allWaitingCharacter.Key, allWaitingCharacter.Value.Count);
			for (int i = 0; i < allWaitingCharacter.Value.Count; i++)
			{
				WaitingCharacter waitingCharacter = allWaitingCharacter.Value[i];
				if (waitingCharacter == null)
				{
					Debug.LogErrorFormat("[WaitingSceneManagerNetworkEntity] SyncAllWaitingCharactersToConnection waitingCharacter is null.");
					continue;
				}
				BoltEntity component = waitingCharacter.GetComponent<BoltEntity>();
				component.SetScope(boltConnection, inScope: true);
			}
		}
	}

	private bool FindAvailableIndexInArray(int[] array, RoomSeatsState roomSeatsState, out int availableIndex)
	{
		availableIndex = array.ToList().Find((int x) => !roomSeatsState.GetClosedState(x - 1) && !IsRoomIndexOccupied(x));
		return availableIndex != 0;
	}

	private bool IsRoomIndexOccupied(int newRoomIndex)
	{
		return SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Any((GamerInfo gamerInfo) => gamerInfo.indexInRoom == newRoomIndex);
	}

	public void ClientConnectedImpl(BoltConnection boltConnection)
	{
		SyncAllWaitingCharactersToConnection(boltConnection);
	}

	private void CoverBlankSlotActionImpl()
	{
		Debug.LogFormat("[WaitingSceneManagerNetworkEntity] CoverBlankSlotActionImpl");
		m_Team1ColumnGamerInfos.Clear();
		m_Team2ColumnGamerInfos.Clear();
		m_SpectatorColumnGamerInfos.Clear();
		for (int i = 0; i < GlobalVariables.kTeam1RoomIndexArray.Length; i++)
		{
			int seatIndex3 = GlobalVariables.kTeam1RoomIndexArray[i];
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Find((GamerInfo x) => x.indexInRoom == seatIndex3);
			if (gamerInfo != null)
			{
				m_Team1ColumnGamerInfos.Add(gamerInfo);
			}
		}
		for (int j = 0; j < GlobalVariables.kTeam2RoomIndexArray.Length; j++)
		{
			int seatIndex2 = GlobalVariables.kTeam2RoomIndexArray[j];
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Find((GamerInfo x) => x.indexInRoom == seatIndex2);
			if (gamerInfo2 != null)
			{
				m_Team2ColumnGamerInfos.Add(gamerInfo2);
			}
		}
		for (int k = 0; k < GlobalVariables.kSpectatorRoomIndexArray.Length; k++)
		{
			int seatIndex = GlobalVariables.kSpectatorRoomIndexArray[k];
			GamerInfo gamerInfo3 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Find((GamerInfo x) => x.indexInRoom == seatIndex);
			if (gamerInfo3 != null)
			{
				m_SpectatorColumnGamerInfos.Add(gamerInfo3);
			}
		}
		Debug.LogFormat("[ServerManager] m_Team1ColumnGamerInfos: {0}, m_Team2ColumnGamerInfos: {1}, m_SpectatorColumnGamerInfos: {2}", m_Team1ColumnGamerInfos.Count, m_Team2ColumnGamerInfos.Count, m_SpectatorColumnGamerInfos.Count);
		HeoGameProperty heoGameProperty = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty;
		RoomSeatsState roomSeatsState = new RoomSeatsState(heoGameProperty.closedSeatsMask);
		CoverBlankSlotInEachColumn(m_Team1ColumnGamerInfos, 1, roomSeatsState);
		CoverBlankSlotInEachColumn(m_Team2ColumnGamerInfos, 2, roomSeatsState);
		CoverBlankSlotInEachColumn(m_SpectatorColumnGamerInfos, 9, roomSeatsState);
	}

	private void CoverBlankSlotInEachColumn(List<GamerInfo> columnGamerInfos, int columnStartIndex, RoomSeatsState roomSeatsState)
	{
		if (columnGamerInfos.Count >= roomSeatsState.GetMaxCharacterNumInColumn(columnStartIndex) || columnGamerInfos.Count <= 0)
		{
			Debug.LogFormat("[ServerManager] CoverBlankSlotInEachColumn Do not need to cover blank slot columnStartIndex: {0}, columnGamerInfos.Count: {1}, roomSeatsState: {2}", columnStartIndex, columnGamerInfos.Count, roomSeatsState.ToString());
			return;
		}
		int[] array;
		switch (columnStartIndex)
		{
		default:
			return;
		case 1:
			array = GlobalVariables.kTeam1RoomIndexArray;
			break;
		case 2:
			array = GlobalVariables.kTeam2RoomIndexArray;
			break;
		case 9:
			array = GlobalVariables.kSpectatorRoomIndexArray;
			break;
		}
		int num = -1;
		for (int i = 0; i < columnGamerInfos.Count; i++)
		{
			GamerInfo gamerInfo = columnGamerInfos[i];
			for (int j = num + 1; j < array.Length; j++)
			{
				int newRoomIndex = array[j];
				bool closedState = roomSeatsState.GetClosedState(newRoomIndex - 1);
				bool flag = columnGamerInfos.Exists((GamerInfo x) => x.indexInRoom == newRoomIndex && gamerInfo.indexInRoom != newRoomIndex);
				Debug.LogFormat("[ServerManager] CoverBlankSlotInEachColumn isClosed: {0}, hasTakenByOthers: {1}, newRoomIndex: {2}", closedState, flag, newRoomIndex);
				if (!closedState && !flag)
				{
					gamerInfo.indexInRoom = newRoomIndex;
					num = j;
					Debug.LogFormat("[ServerManager] CoverBlankSlotInEachColumn Final gamerInfo name: {0}, newRoomIndex: {1}", gamerInfo.gamerName, newRoomIndex);
					break;
				}
			}
		}
	}

	void ServerManager.IClientConnectionCallbacks.OnClientConnected(BoltConnection boltConnection)
	{
		ClientConnectedImpl(boltConnection);
	}

	void ServerManager.IClientConnectionCallbacks.OnClientDisconnected(BoltConnection boltConnection)
	{
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		if (m_StartGame != null && m_StartGame.loadGameSceneStarted)
		{
			return;
		}
		string stringParam = eventTemplate.GetStringParam(0);
		BoltConnection boltConnection = null;
		List<WaitingCharacter> value = null;
		List<GamerInfo> list = null;
		int num = 0;
		HeoGameProperty heoGameProperty = null;
		switch (eventId)
		{
		case ServerEventId.AddLocalCharacter:
		{
			boltConnection = ServerManager.singleton.GetConnection(stringParam);
			int intParam2 = eventTemplate.GetIntParam(0);
			if (!SingletonMonoBehaviour<WaitingSceneManager>.singleton.allWaitingCharacters.TryGetValue(stringParam, out value))
			{
				break;
			}
			if (value.Count < 4)
			{
				if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNum)
				{
					Debug.Log("[WaitingSceneManager] Room is full, cancel add local player");
				}
				else
				{
					ServerManager.singleton.AddNewLocalPlayer(boltConnection, intParam2);
				}
			}
			else
			{
				Debug.LogErrorFormat("Local character's num is already {0}", 4);
			}
			break;
		}
		case ServerEventId.SetPrivateRoom:
		{
			list = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(stringParam);
			bool flag = false;
			for (int j = 0; j < list.Count; j++)
			{
				GamerInfo gamerInfo2 = list[j];
				if (gamerInfo2.accountId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
			string stringParam3 = eventTemplate.GetStringParam(1);
			Debug.LogFormat("[WaitingSceneManager] clone before:{0}", SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			heoGameProperty = new HeoGameProperty(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
			if (stringParam3 == bool.FalseString)
			{
				heoGameProperty.pwdHash = string.Empty;
				Debug.LogFormat("[WaitingSceneManager] clone after:{0}", heoGameProperty);
				ServerAgent.singleton.UpdateGameProperty(heoGameProperty, delegate(bool success)
				{
					Debug.LogFormat("[WaitingSceneManager] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
				});
				break;
			}
			HeoGameProperty.CalcPwdHash(stringParam3, delegate(string hash)
			{
				heoGameProperty.pwdHash = hash;
				Debug.LogFormat("[WaitingSceneManager] clone after:{0}", heoGameProperty);
				ServerAgent.singleton.UpdateGameProperty(heoGameProperty, delegate(bool success)
				{
					Debug.LogFormat("[WaitingSceneManager] UpdateGameProperty result:{0}, new heoGameProperty:{1}", success, SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty);
				});
			});
			break;
		}
		case ServerEventId.RemoveGamer:
			num = eventTemplate.GetIntParam(0);
			ServerManager.singleton.RemoveGamerForClient(num, stringParam);
			break;
		case ServerEventId.RemoveAllAccountGamer:
		{
			string stringParam4 = eventTemplate.GetStringParam(1);
			ServerManager.singleton.RemoveAllAccountGamer(stringParam4);
			break;
		}
		case ServerEventId.CloseSeat:
			if (stringParam == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId)
			{
				int seatIndex2 = eventTemplate.GetIntParam(0) - 1;
				ServerManager.SetRoomSeatState(seatIndex2, isClosed: true);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			}
			break;
		case ServerEventId.OpenSeat:
			if (stringParam == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId)
			{
				int seatIndex = eventTemplate.GetIntParam(0) - 1;
				ServerManager.SetRoomSeatState(seatIndex, isClosed: false);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			}
			break;
		case ServerEventId.ChangeRoomIndex:
		{
			num = eventTemplate.GetIntParam(0);
			int intParam = eventTemplate.GetIntParam(1);
			heoGameProperty = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty;
			if (!new RoomSeatsState(heoGameProperty.closedSeatsMask).GetClosedState(intParam - 1))
			{
				bool flag2 = false;
				GamerInfo gamerInfo3 = null;
				for (int k = 0; k < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; k++)
				{
					GamerInfo gamerInfo4 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[k];
					if (gamerInfo4.indexInRoom == intParam)
					{
						flag2 = true;
						gamerInfo3 = gamerInfo4;
						break;
					}
				}
				if (!flag2)
				{
					GamerInfo gamerInfo5 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(num);
					if (gamerInfo5 != null)
					{
						gamerInfo5.indexInRoom = intParam;
					}
				}
				else if (stringParam == SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId || stringParam == gamerInfo3.accountId)
				{
					GamerInfo gamerInfo6 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(num);
					if (gamerInfo6 != null && (gamerInfo6.indexInRoom < 9 || !(gamerInfo3.accountId == "AiClientId")))
					{
						int indexInRoom = gamerInfo6.indexInRoom;
						gamerInfo6.indexInRoom = gamerInfo3.indexInRoom;
						gamerInfo3.indexInRoom = indexInRoom;
					}
				}
				SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			}
			else
			{
				Debug.LogErrorFormat("[WaitingSceneManager] newRoomIndex:{0} is closed", intParam);
			}
			break;
		}
		case ServerEventId.ChangeRoomIndexInRange:
		{
			num = eventTemplate.GetIntParam(0);
			int intParam3 = eventTemplate.GetIntParam(1);
			heoGameProperty = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty;
			RoomSeatsState roomSeatsState = new RoomSeatsState(heoGameProperty.closedSeatsMask);
			int availableIndex;
			switch (intParam3)
			{
			case 1:
				if (!FindAvailableIndexInArray(GlobalVariables.kTeam1RoomIndexArray, roomSeatsState, out availableIndex))
				{
					Debug.LogFormat("[WaitingSceneManager] Move To Team1 failed, no available slot. gamerIndex: {0}", num);
					return;
				}
				break;
			case 2:
				if (!FindAvailableIndexInArray(GlobalVariables.kTeam2RoomIndexArray, roomSeatsState, out availableIndex))
				{
					Debug.LogFormat("[WaitingSceneManager] Move To Team2 failed, no available slot. gamerIndex: {0}", num);
					return;
				}
				break;
			case 3:
				if (!FindAvailableIndexInArray(GlobalVariables.kTeam1RoomIndexArray.Concat(GlobalVariables.kTeam2RoomIndexArray).ToArray(), roomSeatsState, out availableIndex))
				{
					Debug.LogFormat("[WaitingSceneManager] Move To Players failed, no available slot. gamerIndex: {0}", num);
					return;
				}
				break;
			case 4:
				if (!FindAvailableIndexInArray(GlobalVariables.kSpectatorRoomIndexArray, roomSeatsState, out availableIndex))
				{
					Debug.LogFormat("[WaitingSceneManager] Move To Spectators failed, no available slot. gamerIndex: {0}", num);
					return;
				}
				break;
			default:
				Debug.LogErrorFormat("[WaitingSceneManager] invalid moveRangeType: {0}", intParam3);
				return;
			}
			GamerInfo gamerInfo9 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(num);
			if (gamerInfo9 != null)
			{
				gamerInfo9.indexInRoom = availableIndex;
			}
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			break;
		}
		case ServerEventId.ToNextTeam:
		{
			num = eventTemplate.GetIntParam(0);
			bool flag4 = true;
			GamerInfo gamerInfo8 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(num);
			gamerInfo8.indexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetNextTeamFreeIndexInRoom(gamerInfo8);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			break;
		}
		case ServerEventId.ToPrevTeam:
		{
			num = eventTemplate.GetIntParam(0);
			bool flag3 = true;
			GamerInfo gamerInfo7 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(num);
			gamerInfo7.indexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetPrevTeamFreeIndexInRoom(gamerInfo7);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			break;
		}
		case ServerEventId.ChangeAccountName:
		{
			string stringParam2 = eventTemplate.GetStringParam(1);
			list = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList(stringParam);
			if (list != null)
			{
				if (list.Count == 1)
				{
					list[0].gamerName = stringParam2;
				}
				else if (list.Count > 1)
				{
					for (int i = 0; i < list.Count; i++)
					{
						GamerInfo gamerInfo = list[i];
						gamerInfo.gamerName = $"{stringParam2} · P{gamerInfo.localIndex}";
					}
				}
			}
			boltConnection = ServerManager.singleton.GetConnection(stringParam);
			if (boltConnection != null)
			{
				LoginToken loginToken = (LoginToken)boltConnection.AcceptToken;
				loginToken.name = stringParam2;
			}
			break;
		}
		}
	}

	void GamepadManager.IPlayerButtonClickedCallbacks.OnPlayerButtonClicked(int playerId, bool isPopupButtonSupported)
	{
		m_AfkTime = 0f;
	}
}
