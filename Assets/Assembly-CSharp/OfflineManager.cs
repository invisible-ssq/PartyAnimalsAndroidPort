using System.Collections.Generic;
using System.Linq;
using I2.Loc;
using NeoAi;
using Network;
using Network.Account;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OfflineManager : SingletonMonoBehaviour<OfflineManager>, IEventHandler<ServerEventId>, ClientManager.IConnectionStatesCallback
{
	protected override void Awake()
	{
		Debug.Log("[OfflineManager] Awake");
		base.Awake();
		base.gameObject.AddComponent<MapsLoopController>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = new RoomSeatsState(0);
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode = true;
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeRoomIndex, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeRoomIndexInRange, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RemoveGamer, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeAiDifficulty, this);
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (newScene.name == "HallScene")
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void Start()
	{
		AddLocalGamerInfo(0);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner = true;
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.AddConnectionStatesCallback(this);
		}
	}

	protected override void OnDestroy()
	{
		Debug.Log("[OfflineManager] OnDestroy");
		base.OnDestroy();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				Object.Destroy(gamerInfo.gameObject);
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveSelfGamerInfo(gamerInfo);
			}
		}
		SceneManager.activeSceneChanged -= OnActiveSceneChanged;
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode = false;
		}
		if (ClientManager.singleton != null)
		{
			ClientManager.singleton.RemoveConnectionStatesCallback(this);
		}
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeRoomIndex, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeRoomIndexInRange, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RemoveGamer, this);
		AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeAiDifficulty, this);
	}

	private GamerInfo CreateNewGamerInfo(string clientId, int localId)
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton == null || SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= 8)
		{
			return null;
		}
		GameObject gameObject = new GameObject($"GamerInfo-{clientId}-{localId}");
		Object.DontDestroyOnLoad(gameObject);
		GamerInfo gamerInfo = gameObject.AddComponent<GamerInfo>();
		gamerInfo.accountId = clientId;
		gamerInfo.localId = localId;
		gamerInfo.isFirstPlayer = gamerInfo.localId == 0 && clientId == "LocalClientId";
		gamerInfo.localIndex = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetLocalIndex(gamerInfo);
		return gamerInfo;
	}

	public bool CreateNewAiGamerInfo(int indexInRoom)
	{
		int nextValidLocalId = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetNextValidLocalId("AiClientId");
		GamerInfo gamerInfo = CreateNewGamerInfo("AiClientId", nextValidLocalId);
		if (gamerInfo == null)
		{
			return false;
		}
		gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedAi;
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignIndexInRoomToGamerInfo(gamerInfo, indexInRoom, forbidObserver: true);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
		return true;
	}

	public bool AddLocalGamerInfo(int playerId)
	{
		List<GamerInfo> allSelfGamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo;
		if (allSelfGamerInfo.Count >= 4)
		{
			return false;
		}
		GamerInfo gamerInfo = CreateNewGamerInfo("LocalClientId", playerId);
		if (gamerInfo == null)
		{
			return false;
		}
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignIndexInRoomToGamerInfo(gamerInfo, 0, forbidObserver: true);
		gamerInfo.controlGained = true;
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddSelfGamerInfo(gamerInfo);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
		ResetAllLocalGamerInfoName();
		return true;
	}

	public void RemoveLocalGamerInfo(int localId)
	{
		if (localId == 0)
		{
			return;
		}
		List<GamerInfo> allSelfGamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo;
		for (int i = 0; i < allSelfGamerInfo.Count; i++)
		{
			if (allSelfGamerInfo[i].localId == localId)
			{
				GamerInfo gamerInfo = allSelfGamerInfo[i];
				SingletonMonoBehaviour<GamepadManager>.singleton.OnPlayerControllerLost(localId);
				Object.Destroy(gamerInfo.gameObject);
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveSelfGamerInfo(gamerInfo);
				break;
			}
		}
		ResetAllLocalGamerInfoName();
	}

	private void ResetAllLocalGamerInfoName()
	{
		string text = ScriptLocalization.Lobby.PLAYER;
		if (AccountManager.singleton.isAuthenticated && AccountManager.singleton.accountInfo != null && AccountManager.singleton.accountInfo.isOnline)
		{
			text = AccountManager.singleton.accountInfo.displayName;
		}
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count == 1)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo[0];
			gamerInfo.gamerName = text;
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allSelfGamerInfo[i];
			gamerInfo2.gamerName = $"{text} · P{i + 1}";
		}
	}

	private void ChangeRoomIndex(GamerInfo gamerInfo, int indexInRoom)
	{
		if (gamerInfo == null)
		{
			return;
		}
		bool flag = false;
		GamerInfo gamerInfo2 = null;
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo3 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo3.indexInRoom == indexInRoom)
			{
				flag = true;
				gamerInfo2 = gamerInfo3;
				break;
			}
		}
		if (!flag)
		{
			gamerInfo.indexInRoom = indexInRoom;
		}
		else
		{
			int indexInRoom2 = gamerInfo.indexInRoom;
			gamerInfo.indexInRoom = gamerInfo2.indexInRoom;
			gamerInfo2.indexInRoom = indexInRoom2;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
	}

	private void ChangeRoomIndexInRange(GamerInfo gamerInfo, int moveRangeType)
	{
		int index = gamerInfo.index;
		int availableIndex;
		switch (moveRangeType)
		{
		case 1:
			if (!FindAvailableIndexInArray(GlobalVariables.kTeam1RoomIndexArray, out availableIndex))
			{
				Debug.LogErrorFormat("[OfflineManager] Move To Team1 failed, no available slot. gamerIndex: {0}", index);
				return;
			}
			break;
		case 2:
			if (!FindAvailableIndexInArray(GlobalVariables.kTeam2RoomIndexArray, out availableIndex))
			{
				Debug.LogErrorFormat("[OfflineManager] Move To Team2 failed, no available slot. gamerIndex: {0}", index);
				return;
			}
			break;
		default:
			Debug.LogErrorFormat("[OfflineManager] invalid moveRangeType: {0}", moveRangeType);
			return;
		}
		gamerInfo.indexInRoom = availableIndex;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
	}

	private bool FindAvailableIndexInArray(int[] array, out int availableIndex)
	{
		availableIndex = array.ToList().Find((int x) => !IsRoomIndexOccupied(x));
		return availableIndex != 0;
	}

	private bool IsRoomIndexOccupied(int newRoomIndex)
	{
		return SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Any((GamerInfo gamerInfo) => gamerInfo.indexInRoom == newRoomIndex);
	}

	private void RemoveGamer(GamerInfo gamerInfo)
	{
		if (gamerInfo.accountId == "LocalClientId")
		{
			RemoveLocalGamerInfo(gamerInfo.localId);
		}
		else if (gamerInfo.accountId == "AiClientId")
		{
			Object.Destroy(gamerInfo.gameObject);
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ServerEventId.ChangeRoomIndex:
		{
			int intParam3 = eventTemplate.GetIntParam(0);
			int intParam4 = eventTemplate.GetIntParam(1);
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(intParam3);
			ChangeRoomIndex(gamerInfo2, intParam4);
			break;
		}
		case ServerEventId.ChangeRoomIndexInRange:
		{
			int intParam6 = eventTemplate.GetIntParam(0);
			int intParam7 = eventTemplate.GetIntParam(1);
			GamerInfo gamerInfo4 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(intParam6);
			ChangeRoomIndexInRange(gamerInfo4, intParam7);
			break;
		}
		case ServerEventId.RemoveGamer:
		{
			int intParam5 = eventTemplate.GetIntParam(0);
			GamerInfo gamerInfo3 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(intParam5);
			RemoveGamer(gamerInfo3);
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

	void ClientManager.IConnectionStatesCallback.OnConnectSucceeded()
	{
		Object.Destroy(base.gameObject);
	}

	void ClientManager.IConnectionStatesCallback.OnConnectFailed()
	{
	}
}
