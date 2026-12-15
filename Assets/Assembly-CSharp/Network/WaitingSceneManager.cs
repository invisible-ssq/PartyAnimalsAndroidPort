using System;
using System.Collections.Generic;
using Network.Account;
using UnityEngine;

namespace Network;

public class WaitingSceneManager : SingletonMonoBehaviour<WaitingSceneManager>, GamerInfoManager.IGamerInfoCallbacks, IEventHandler<ServerEventId>, AccountInfo.IInfoChangedCallbacks
{
	public interface IIsShowAfkWarningChangedCallbacks
	{
		void OnIsShowAfkWarningChanged(bool isShowAfkWarning);
	}

	private HashSet<IIsShowAfkWarningChangedCallbacks> m_IsShowAfkWarningChangedCallbackses = new HashSet<IIsShowAfkWarningChangedCallbacks>();

	public Action coverBlankSlotAction;

	public Dictionary<string, List<WaitingCharacter>> allWaitingCharacters = new Dictionary<string, List<WaitingCharacter>>();

	private List<GamerInfo> m_NewCreatedGamerInfos = new List<GamerInfo>();

	private Action<GamerInfo> m_SpawnWaitingCharacterAction;

	private bool m_ShowAfkWarning = false;

	public float coverBlankSlotInvokeDelayTime = 0.5f;

	private List<GamerInfo> m_Team1ColumnGamerInfos = new List<GamerInfo>();

	private List<GamerInfo> m_Team2ColumnGamerInfos = new List<GamerInfo>();

	public bool isDisabled { get; set; }

	public bool showAfkWarning
	{
		get
		{
			return m_ShowAfkWarning;
		}
		set
		{
			if (m_ShowAfkWarning == value)
			{
				return;
			}
			m_ShowAfkWarning = value;
			Debug.LogFormat("[WaitingSceneManager] new showAfkWarning:{0}", m_ShowAfkWarning);
			foreach (IIsShowAfkWarningChangedCallbacks isShowAfkWarningChangedCallbackse in m_IsShowAfkWarningChangedCallbackses)
			{
				isShowAfkWarningChangedCallbackse.OnIsShowAfkWarningChanged(m_ShowAfkWarning);
			}
		}
	}

	public void AddIsShowAfkWarningChangedCallback(IIsShowAfkWarningChangedCallbacks callbacks)
	{
		m_IsShowAfkWarningChangedCallbackses.Add(callbacks);
	}

	public void RemoveIsShowAfkWarningChangedCallback(IIsShowAfkWarningChangedCallbacks callbacks)
	{
		m_IsShowAfkWarningChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		Debug.Log("[WaitingSceneManager] Awake");
	}

	private void Start()
	{
		coverBlankSlotInvokeDelayTime = (float)SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("CoverBlankSlotAnimTime", 1) * 0.1f;
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				SetSpawnWaitingCharacterAction(SpawnWaitingCharacterOnline);
			}
			else
			{
				SetSpawnWaitingCharacterAction(SpawnWaitingCharacter);
			}
		}
		if (!isDisabled)
		{
			coverBlankSlotAction = CoverBlankSlotActionImpl;
			SingletonMonoBehaviour<GamerInfoManager>.singleton.AddGamerInfoCallback(this);
			for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
			{
				GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
				AddNewCreatedGamerInfos(gamerInfo);
			}
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ToNextTeam, this);
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ToPrevTeam, this);
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ChangeAccountName, this);
		}
		if (AccountManager.singleton != null && AccountManager.singleton.accountInfo != null)
		{
			AccountManager.singleton.accountInfo.AddInfoChangedCallback(this);
		}
	}

	private void Update()
	{
		if (isDisabled)
		{
			return;
		}
		for (int i = 0; i < m_NewCreatedGamerInfos.Count; i++)
		{
			GamerInfo gamerInfo = m_NewCreatedGamerInfos[i];
			if (!string.IsNullOrEmpty(gamerInfo.accountId))
			{
				m_SpawnWaitingCharacterAction?.Invoke(gamerInfo);
				m_NewCreatedGamerInfos.Remove(gamerInfo);
				i--;
			}
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isCoverBlankSlotNeedUpdate && Time.realtimeSinceStartup - SingletonMonoBehaviour<StaticGameInfo>.singleton.markCoverBlankSlotNeedUpdateTime >= coverBlankSlotInvokeDelayTime)
		{
			Debug.LogFormat("[WaitingSceneManager] Update coverBlankSlotAction()");
			SingletonMonoBehaviour<StaticGameInfo>.singleton.isCoverBlankSlotNeedUpdate = false;
			coverBlankSlotAction?.Invoke();
		}
	}

	protected override void OnDestroy()
	{
		foreach (KeyValuePair<string, List<WaitingCharacter>> allWaitingCharacter in allWaitingCharacters)
		{
			for (int i = 0; i < allWaitingCharacter.Value.Count; i++)
			{
				WaitingCharacter waitingCharacter = allWaitingCharacter.Value[i];
				DestroyWaitingCharacter(waitingCharacter);
			}
		}
		allWaitingCharacters.Clear();
		m_IsShowAfkWarningChangedCallbackses.Clear();
		if (!isDisabled)
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamerInfoCallback(this);
			}
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ToNextTeam, this);
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ToPrevTeam, this);
			AutoCreateSingleton<OfflineEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ChangeAccountName, this);
		}
		if (AccountManager.singleton != null && AccountManager.singleton.accountInfo != null)
		{
			AccountManager.singleton.accountInfo.RemoveInfoChangedCallback(this);
		}
	}

	private void SetSpawnWaitingCharacterAction(Action<GamerInfo> action)
	{
		m_SpawnWaitingCharacterAction = action;
	}

	private void SpawnWaitingCharacter(GamerInfo gamerInfo)
	{
		gamerInfo.ResetAfkTime();
		GameObject gameObject = new GameObject();
		WaitingCharacter waitingCharacter = gameObject.AddComponent<WaitingCharacter>();
		waitingCharacter.index = gamerInfo.index;
		if (!allWaitingCharacters.TryGetValue(gamerInfo.accountId, out var value))
		{
			value = new List<WaitingCharacter>();
			allWaitingCharacters.Add(gamerInfo.accountId, value);
		}
		value.Add(waitingCharacter);
	}

	private void SpawnWaitingCharacterOnline(GamerInfo gamerInfo)
	{
		BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.WaitingCharacterNetworkEntity);
		boltEntity.SetScopeAll(inScope: true);
		gamerInfo.ResetAfkTime();
		WaitingCharacter component = boltEntity.GetComponent<WaitingCharacter>();
		component.index = gamerInfo.index;
		string accountId = gamerInfo.accountId;
		if (!allWaitingCharacters.TryGetValue(accountId, out var value))
		{
			value = new List<WaitingCharacter>();
			allWaitingCharacters.Add(accountId, value);
		}
		value.Add(component);
		BoltConnection connection = ServerManager.singleton.GetConnection(accountId);
		if (connection != null)
		{
			Debug.LogFormat("SpawnWaitingCharacter AssignControl accountId:{0}", accountId);
			boltEntity.AssignControl(connection);
		}
	}

	private void DestroyWaitingCharacter(WaitingCharacter waitingCharacter)
	{
		if (waitingCharacter != null)
		{
			Debug.LogFormat("[WaitingSceneManager] DestroyWaitingCharacter waitingCharacter:{0}", waitingCharacter);
			UnityEngine.Object.Destroy(waitingCharacter.gameObject);
		}
	}

	private void AddNewCreatedGamerInfos(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[WaitingSceneManager] AddNewCreatedGamerInfos gamerInfo:{0}", gamerInfo);
		m_NewCreatedGamerInfos.Add(gamerInfo);
	}

	private void CoverBlankSlotActionImpl()
	{
		Debug.LogFormat("[WaitingSceneManager] CoverBlankSlotActionImpl");
		m_Team1ColumnGamerInfos.Clear();
		m_Team2ColumnGamerInfos.Clear();
		for (int i = 0; i < GlobalVariables.kTeam1RoomIndexArray.Length; i++)
		{
			int seatIndex2 = GlobalVariables.kTeam1RoomIndexArray[i];
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Find((GamerInfo x) => x.indexInRoom == seatIndex2);
			if (gamerInfo != null)
			{
				m_Team1ColumnGamerInfos.Add(gamerInfo);
			}
		}
		for (int j = 0; j < GlobalVariables.kTeam2RoomIndexArray.Length; j++)
		{
			int seatIndex = GlobalVariables.kTeam2RoomIndexArray[j];
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Find((GamerInfo x) => x.indexInRoom == seatIndex);
			if (gamerInfo2 != null)
			{
				m_Team2ColumnGamerInfos.Add(gamerInfo2);
			}
		}
		Debug.LogFormat("[WaitingSceneManager] BlankSlotCheck team1Num: {0}, team2Num: {1}", m_Team1ColumnGamerInfos.Count, m_Team2ColumnGamerInfos.Count);
		CoverBlankSlotInEachColumn(m_Team1ColumnGamerInfos, 1);
		CoverBlankSlotInEachColumn(m_Team2ColumnGamerInfos, 2);
	}

	private void CoverBlankSlotInEachColumn(List<GamerInfo> columnGamerInfos, int columnStartIndex)
	{
		if (columnGamerInfos.Count >= 4 || columnGamerInfos.Count <= 0)
		{
			Debug.LogFormat("[WaitingSceneManager] CoverBlankSlotInEachColumn Do not need to cover blank slot, columnStartIndex: {0}, num: {1}", columnStartIndex, columnGamerInfos.Count);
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
		}
		for (int i = 0; i < columnGamerInfos.Count; i++)
		{
			GamerInfo gamerInfo = columnGamerInfos[i];
			int num2 = (gamerInfo.indexInRoom = array[i]);
			Debug.LogFormat("[WaitingSceneManager] CoverBlankSlotInEachColumn Final gamerInfo name: {0}, newRoomIndex: {1}", gamerInfo.gamerName, num2);
		}
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoCreated(GamerInfo gamerInfo)
	{
		AddNewCreatedGamerInfos(gamerInfo);
	}

	void GamerInfoManager.IGamerInfoCallbacks.OnGamerInfoDeleted(GamerInfo gamerInfo)
	{
		string accountId = gamerInfo.accountId;
		List<WaitingCharacter> value = null;
		if (!allWaitingCharacters.TryGetValue(accountId, out value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			WaitingCharacter waitingCharacter = value[i];
			if (waitingCharacter.localId == gamerInfo.localId)
			{
				value.Remove(waitingCharacter);
				if (value.Count == 0)
				{
					allWaitingCharacters.Remove(accountId);
				}
				DestroyWaitingCharacter(waitingCharacter);
				break;
			}
		}
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ServerEventId.ToNextTeam:
		{
			int intParam = eventTemplate.GetIntParam(0);
			GamerInfo gamerInfo2 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(intParam);
			gamerInfo2.indexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetNextTeamFreeIndexInRoomExcludeObserver(gamerInfo2);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			break;
		}
		case ServerEventId.ToPrevTeam:
		{
			int intParam2 = eventTemplate.GetIntParam(0);
			GamerInfo gamerInfo3 = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfo(intParam2);
			gamerInfo3.indexInRoom = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetPrevTeamFreeIndexInRoom(gamerInfo3);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
			break;
		}
		case ServerEventId.ChangeAccountName:
		{
			string stringParam = eventTemplate.GetStringParam(1);
			List<GamerInfo> gamerInfoList = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoList("LocalClientId");
			if (gamerInfoList == null)
			{
				break;
			}
			if (gamerInfoList.Count == 1)
			{
				gamerInfoList[0].gamerName = stringParam;
			}
			else if (gamerInfoList.Count > 1)
			{
				for (int i = 0; i < gamerInfoList.Count; i++)
				{
					GamerInfo gamerInfo = gamerInfoList[i];
					gamerInfo.gamerName = $"{stringParam} · P{gamerInfo.localIndex}";
				}
			}
			break;
		}
		}
	}

	void AccountInfo.IInfoChangedCallbacks.OnDisplayNameChanged(string oriName, string newName)
	{
		EventSender.SendClientToServerEvent(ServerEventId.ChangeAccountName, newName);
	}
}
