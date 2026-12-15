using System;
using System.Collections.Generic;
using NeoAi;
using UnityEngine;

public class GamerInfoManager : SingletonMonoBehaviour<GamerInfoManager>, GamerInfo.IAccountIdChangedCallback, StaticGameInfo.ICurrentMapGameModeTypeChangedCallbacks, GamerInfo.IIndexInRoomChangedCallback, StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks
{
	public interface IGamerInfoCallbacks
	{
		void OnGamerInfoCreated(GamerInfo gamerInfo);

		void OnGamerInfoDeleted(GamerInfo gamerInfo);
	}

	public interface IIsSelfOwnerCallback
	{
		void OnIsSelfOwnerChanged(bool isSelfOwner);
	}

	public interface IAiGamerInfoGeneratedCallback
	{
		void OnAiGamerInfoGenerated(GamerInfo gamerInfo);
	}

	public interface ISelfGamerInfoChangedCallback
	{
		void OnSelfGamerInfoCountChanged(int count);
	}

	public delegate int CalculateTeamIndexSoloDelegate(GamerInfo gamerInfo);

	public delegate int CalculateTeamIndexTeamDelegate(GamerInfo gamerInfo);

	public delegate void SetAiCtrlTypeDelegate(bool isExistAiGamer);

	public delegate bool CheckCalculateTeamIndexContidionDelegate(GamerInfo _gamerInfo);

	private HashSet<IGamerInfoCallbacks> m_GamerInfoCallbackses = new HashSet<IGamerInfoCallbacks>();

	private HashSet<IIsSelfOwnerCallback> m_IsSelfOwnerCallbackses = new HashSet<IIsSelfOwnerCallback>();

	private HashSet<IAiGamerInfoGeneratedCallback> m_AiGamerInfoGeneratedCallbackses = new HashSet<IAiGamerInfoGeneratedCallback>();

	private HashSet<ISelfGamerInfoChangedCallback> m_SelfGamerInfoChangedCallbackses = new HashSet<ISelfGamerInfoChangedCallback>();

	private int m_CurrentAddedCount = 0;

	private Dictionary<string, List<GamerInfo>> m_GamerInfoForConnectionDic = new Dictionary<string, List<GamerInfo>>();

	[NonSerialized]
	public List<GamerInfo> allGamerInfo = new List<GamerInfo>();

	[NonSerialized]
	public List<GamerInfo> allAiGamerInfo = new List<GamerInfo>();

	private int m_CharacterNum = 0;

	private int m_characterNumInTeam1 = 0;

	private int m_CharacterNumInTeam2 = 0;

	private int m_SpectatorNum = 0;

	private CalculateTeamIndexSoloDelegate m_CalculateTeamIndexSoloDelegate;

	private CalculateTeamIndexTeamDelegate m_CalculateTeamIndexTeamDelegate;

	private SetAiCtrlTypeDelegate m_SetAiCtrlTypeDelegate;

	private CheckCalculateTeamIndexContidionDelegate m_CheckCalculateTeamIndexContidionDelegate;

	private bool m_IsExistAiGamer = false;

	private const int kMaxIndex = 15;

	private bool m_AllGamerTeamIndexDirty = false;

	private bool m_IsSelfOwner = false;

	[NonSerialized]
	public List<GamerInfo> allSelfGamerInfo = new List<GamerInfo>();

	public bool isDisabled { get; set; }

	public bool shouldReassignTeam { get; set; }

	public int characterNum
	{
		get
		{
			return m_CharacterNum;
		}
		set
		{
			if (m_CharacterNum != value)
			{
				m_CharacterNum = value;
			}
		}
	}

	public int characterNumInTeam1
	{
		get
		{
			return m_characterNumInTeam1;
		}
		set
		{
			if (m_characterNumInTeam1 != value)
			{
				m_characterNumInTeam1 = value;
			}
		}
	}

	public int characterNumInTeam2
	{
		get
		{
			return m_CharacterNumInTeam2;
		}
		set
		{
			if (m_CharacterNumInTeam2 != value)
			{
				m_CharacterNumInTeam2 = value;
			}
		}
	}

	public int spectatorNum
	{
		get
		{
			return m_SpectatorNum;
		}
		set
		{
			if (m_SpectatorNum != value)
			{
				m_SpectatorNum = value;
			}
		}
	}

	public bool isExistAiGamer
	{
		get
		{
			return m_IsExistAiGamer;
		}
		set
		{
			if (m_IsExistAiGamer != value)
			{
				m_IsExistAiGamer = value;
				Debug.LogFormat("[GamerInfoManager] new isExistAiGamer:{0}", m_IsExistAiGamer);
				m_SetAiCtrlTypeDelegate(m_IsExistAiGamer);
			}
		}
	}

	public bool isSelfOwner
	{
		get
		{
			return m_IsSelfOwner;
		}
		set
		{
			if (m_IsSelfOwner == value)
			{
				return;
			}
			m_IsSelfOwner = value;
			Debug.LogFormat("[GamerInfoManager] new isSelfOwner:{0}", m_IsSelfOwner);
			foreach (IIsSelfOwnerCallback isSelfOwnerCallbackse in m_IsSelfOwnerCallbackses)
			{
				isSelfOwnerCallbackse.OnIsSelfOwnerChanged(m_IsSelfOwner);
			}
		}
	}

	public void AddGamerInfoCallback(IGamerInfoCallbacks callbacks)
	{
		m_GamerInfoCallbackses.Add(callbacks);
	}

	public void RemoveGamerInfoCallback(IGamerInfoCallbacks callbacks)
	{
		m_GamerInfoCallbackses.Remove(callbacks);
	}

	public void AddIsSelfOwnerChangeCallback(IIsSelfOwnerCallback callbacks)
	{
		m_IsSelfOwnerCallbackses.Add(callbacks);
	}

	public void RemoveIsSelfOwnerChangeCallback(IIsSelfOwnerCallback callbacks)
	{
		m_IsSelfOwnerCallbackses.Remove(callbacks);
	}

	public void AddAiGamerInfoGeneratedCallback(IAiGamerInfoGeneratedCallback callbacks)
	{
		m_AiGamerInfoGeneratedCallbackses.Add(callbacks);
	}

	public void RemoveAiGamerInfoGeneratedCallback(IAiGamerInfoGeneratedCallback callbacks)
	{
		m_AiGamerInfoGeneratedCallbackses.Remove(callbacks);
	}

	public void AddSelfGamerInfoChangedCallback(ISelfGamerInfoChangedCallback callbacks)
	{
		m_SelfGamerInfoChangedCallbackses.Add(callbacks);
	}

	public void RemoveSelfGamerInfoChangedCallback(ISelfGamerInfoChangedCallback callbacks)
	{
		m_SelfGamerInfoChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		SetCheckCalculateTeamIndexContidionDelegate(CheckCalculateTeamIndexContidion);
		SetCalculateTeamIndexSoloDelegate(CalculateTeamIndexSolo);
		SetCalculateTeamIndexTeamDelegate(CalculateTeamIndexTeam);
		SetSetAiCtrlTypeDelegate(SetAllGamerInfoAiCtrlType);
		base.gameObject.AddComponent<OtherGamerInfoManager>();
	}

	private void Start()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddAccountSetGameModeTypeChangeCallback(this);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddCurrentMapGameModeTypeChangeCallback(this);
	}

	public void UpdateLogic()
	{
		if (m_AllGamerTeamIndexDirty)
		{
			ReassignAllGamerTeam();
			m_AllGamerTeamIndexDirty = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		Debug.LogFormat("[GamerInfoManager] OnDestroy");
		allSelfGamerInfo.Clear();
		m_GamerInfoForConnectionDic.Clear();
		m_GamerInfoCallbackses.Clear();
		m_IsSelfOwnerCallbackses.Clear();
		m_AiGamerInfoGeneratedCallbackses.Clear();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveAccountSetGameModeTypeChangeCallback(this);
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveCurrentMapGameModeTypeChangeCallback(this);
		}
	}

	private void AddNewGamerToDic(GamerInfo gamerInfo)
	{
		string accountId = gamerInfo.accountId;
		if (!string.IsNullOrEmpty(accountId))
		{
			if (!m_GamerInfoForConnectionDic.ContainsKey(accountId))
			{
				List<GamerInfo> value = new List<GamerInfo>();
				m_GamerInfoForConnectionDic.Add(accountId, value);
			}
			m_GamerInfoForConnectionDic[accountId].Add(gamerInfo);
		}
	}

	private void RemoveGamerInfoFromDic(GamerInfo gamerInfo)
	{
		string accountId = gamerInfo.accountId;
		if (!string.IsNullOrEmpty(accountId) && m_GamerInfoForConnectionDic.ContainsKey(accountId))
		{
			if (m_GamerInfoForConnectionDic[accountId].Contains(gamerInfo))
			{
				m_GamerInfoForConnectionDic[accountId].Remove(gamerInfo);
			}
			if (m_GamerInfoForConnectionDic[accountId].Count == 0)
			{
				m_GamerInfoForConnectionDic.Remove(accountId);
			}
		}
	}

	public void AddNewGamer(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[GamerInfoManager] AddNewGamer gamerInfo:{0}", gamerInfo);
		gamerInfo.AddIndexInRoomChangedCallback(this);
		allGamerInfo.Add(gamerInfo);
		CaculateAllNums();
		if (!isDisabled)
		{
			m_CurrentAddedCount++;
			gamerInfo.index = GetFreeIndex();
		}
		if (gamerInfo.accountId == "AiClientId")
		{
			AddAiGamerInfo(gamerInfo);
		}
		gamerInfo.AddAccountIdChangedCallback(this);
		foreach (IGamerInfoCallbacks gamerInfoCallbackse in m_GamerInfoCallbackses)
		{
			gamerInfoCallbackse.OnGamerInfoCreated(gamerInfo);
		}
	}

	public void RemoveGamer(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[GamerInfoManager] RemoveGamer:{0}", gamerInfo);
		RemoveGamerInfoFromDic(gamerInfo);
		gamerInfo.RemoveIndexInRoomChangedCallback(this);
		if (!isDisabled && gamerInfo.accountId != "AiClientId")
		{
			List<GamerInfo> gamerInfoList = GetGamerInfoList(gamerInfo.accountId);
			if (gamerInfoList != null)
			{
				int localIndex = gamerInfo.localIndex;
				for (int i = 0; i < gamerInfoList.Count; i++)
				{
					if (gamerInfoList[i].localIndex > localIndex)
					{
						gamerInfoList[i].localIndex--;
					}
				}
			}
		}
		if (allGamerInfo.Contains(gamerInfo))
		{
			allGamerInfo.Remove(gamerInfo);
			CaculateAllNums();
		}
		if (gamerInfo.accountId == "AiClientId")
		{
			RemoveAiGamerInfo(gamerInfo);
		}
		foreach (IGamerInfoCallbacks gamerInfoCallbackse in m_GamerInfoCallbackses)
		{
			gamerInfoCallbackse.OnGamerInfoDeleted(gamerInfo);
		}
	}

	public List<GamerInfo> GetGamerInfoList(string clientId)
	{
		if (string.IsNullOrEmpty(clientId))
		{
			Debug.LogFormat("[GamerInfoManager] Required clientId is empty");
			return null;
		}
		if (m_GamerInfoForConnectionDic.ContainsKey(clientId))
		{
			return m_GamerInfoForConnectionDic[clientId];
		}
		Debug.LogFormat("[GamerInfoManager] Required clientId:\"{0}\" doesn't exist in dictionary", clientId);
		return null;
	}

	public bool ClientIdExist(string clientId)
	{
		return m_GamerInfoForConnectionDic.ContainsKey(clientId);
	}

	void GamerInfo.IAccountIdChangedCallback.OnAccountIdAssigned(GamerInfo gamerInfo)
	{
		AddNewGamerToDic(gamerInfo);
		if (gamerInfo.accountId == "AiClientId")
		{
			AddAiGamerInfo(gamerInfo);
		}
	}

	public void AssignTeamToGamerInfo(GamerInfo gamerInfo)
	{
		int teamIndex = CalculateTeamIndex(gamerInfo);
		gamerInfo.teamIndex = teamIndex;
	}

	public void SetAllGamerInfoAiCtrlType(bool isExistAiGamer)
	{
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (isExistAiGamer)
			{
				if (gamerInfo.accountId == "AiClientId")
				{
					gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedAi;
				}
				else
				{
					gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedCtrl;
				}
			}
			else
			{
				gamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.Unknown;
			}
		}
	}

	public void AssignIndexInRoomToGamerInfo(GamerInfo gamerInfo, int indexInRoom, bool forbidObserver = false)
	{
		if (indexInRoom > 12)
		{
			Debug.LogErrorFormat("[GamerInfoManager] indexInRoom: {0} is invalid", indexInRoom);
		}
		gamerInfo.indexInRoom = GetFreeIndexInRoom(indexInRoom, forbidObserver);
	}

	private int GetUsedIndexInRoomMask()
	{
		int num = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (gamerInfo.indexInRoom != 0)
			{
				num |= 1 << gamerInfo.indexInRoom;
			}
		}
		for (int j = 0; j < 12; j++)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[j])
			{
				int num2 = j + 1;
				num |= 1 << num2;
			}
		}
		return num;
	}

	private bool GetVaildRoomIndex(int[] optionalRoomIndexArray, int usedOrClosedRoomIndexMask, out int validRoomIndex)
	{
		validRoomIndex = 0;
		foreach (int num in optionalRoomIndexArray)
		{
			if ((usedOrClosedRoomIndexMask & (1 << num)) == 0)
			{
				validRoomIndex = num;
				return true;
			}
		}
		return false;
	}

	private bool IsTeam1LessEqualTeam2()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (gamerInfo.indexInRoom > 0 && gamerInfo.indexInRoom <= 8)
			{
				if (gamerInfo.indexInRoom % 2 == 1)
				{
					num++;
				}
				else if (gamerInfo.indexInRoom % 2 == 0)
				{
					num2++;
				}
			}
		}
		return num <= num2;
	}

	public List<GamerInfo> GetAllGamerInfoByTeamIndex(int teamIndex)
	{
		List<GamerInfo> list = new List<GamerInfo>();
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (gamerInfo.teamIndex == teamIndex)
			{
				list.Add(gamerInfo);
			}
		}
		return list;
	}

	private int[] GetAllOptionalRoomIndexArray(bool forbidObserver)
	{
		int[] array = null;
		if (forbidObserver)
		{
			array = new int[8];
			int num = 0;
			Array.Copy(GlobalVariables.kTeam1RoomIndexArray, 0, array, num, GlobalVariables.kTeam1RoomIndexArray.Length);
			num += GlobalVariables.kTeam1RoomIndexArray.Length;
			Array.Copy(GlobalVariables.kTeam2RoomIndexArray, 0, array, num, GlobalVariables.kTeam2RoomIndexArray.Length);
			num += GlobalVariables.kTeam2RoomIndexArray.Length;
			Array.Sort(array);
		}
		else
		{
			array = new int[12];
			int num2 = 0;
			Array.Copy(GlobalVariables.kTeam1RoomIndexArray, 0, array, num2, GlobalVariables.kTeam1RoomIndexArray.Length);
			num2 += GlobalVariables.kTeam1RoomIndexArray.Length;
			Array.Copy(GlobalVariables.kTeam2RoomIndexArray, 0, array, num2, GlobalVariables.kTeam2RoomIndexArray.Length);
			num2 += GlobalVariables.kTeam2RoomIndexArray.Length;
			Array.Copy(GlobalVariables.kSpectatorRoomIndexArray, 0, array, num2, GlobalVariables.kSpectatorRoomIndexArray.Length);
			Array.Sort(array);
		}
		return array;
	}

	private int GetFreeIndexInRoom(int indexInRoom, bool forbidObserver)
	{
		int usedIndexInRoomMask = GetUsedIndexInRoomMask();
		int validRoomIndex = 0;
		if (indexInRoom > 0)
		{
			if ((usedIndexInRoomMask & (1 << indexInRoom)) == 0)
			{
				return indexInRoom;
			}
			if (!forbidObserver && indexInRoom >= 9)
			{
				if (GetVaildRoomIndex(GlobalVariables.kSpectatorRoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
				{
					return validRoomIndex;
				}
				if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
				{
					if (IsTeam1LessEqualTeam2())
					{
						if (GetVaildRoomIndex(GlobalVariables.kTeam1RoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
						{
							return validRoomIndex;
						}
					}
					else if (GetVaildRoomIndex(GlobalVariables.kTeam2RoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
					{
						return validRoomIndex;
					}
				}
			}
			else if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
			{
				if (indexInRoom % 2 == 1)
				{
					if (GetVaildRoomIndex(GlobalVariables.kTeam1RoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
					{
						return validRoomIndex;
					}
				}
				else if (GetVaildRoomIndex(GlobalVariables.kTeam2RoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
				{
					return validRoomIndex;
				}
			}
		}
		else if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType))
		{
			if (IsTeam1LessEqualTeam2())
			{
				return GetFreeIndexInRoom(1, forbidObserver);
			}
			return GetFreeIndexInRoom(2, forbidObserver);
		}
		int[] allOptionalRoomIndexArray = GetAllOptionalRoomIndexArray(forbidObserver);
		if (GetVaildRoomIndex(allOptionalRoomIndexArray, usedIndexInRoomMask, out validRoomIndex))
		{
			return validRoomIndex;
		}
		return 0;
	}

	public int GetNextTeamFreeIndexInRoom(GamerInfo gamerInfo)
	{
		int usedIndexInRoomMask = GetUsedIndexInRoomMask();
		bool flag = HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		if (gamerInfo.waitingCharacterType == WaitingCharacterType.Spectator)
		{
			return gamerInfo.indexInRoom;
		}
		if (flag)
		{
			if (gamerInfo.teamIndex == 1)
			{
				int[] kTeam2RoomIndexArray = GlobalVariables.kTeam2RoomIndexArray;
				foreach (int num in kTeam2RoomIndexArray)
				{
					if ((usedIndexInRoomMask & (1 << num)) == 0)
					{
						return num;
					}
				}
				int[] kSpectatorRoomIndexArray = GlobalVariables.kSpectatorRoomIndexArray;
				foreach (int num2 in kSpectatorRoomIndexArray)
				{
					if ((usedIndexInRoomMask & (1 << num2)) == 0)
					{
						return num2;
					}
				}
			}
			if (gamerInfo.teamIndex == 2)
			{
				int[] kSpectatorRoomIndexArray2 = GlobalVariables.kSpectatorRoomIndexArray;
				foreach (int num3 in kSpectatorRoomIndexArray2)
				{
					if ((usedIndexInRoomMask & (1 << num3)) == 0)
					{
						return num3;
					}
				}
			}
		}
		else
		{
			int[] kSpectatorRoomIndexArray3 = GlobalVariables.kSpectatorRoomIndexArray;
			foreach (int num4 in kSpectatorRoomIndexArray3)
			{
				if ((usedIndexInRoomMask & (1 << num4)) == 0)
				{
					return num4;
				}
			}
		}
		return gamerInfo.indexInRoom;
	}

	public int GetPrevTeamFreeIndexInRoom(GamerInfo gamerInfo)
	{
		int usedIndexInRoomMask = GetUsedIndexInRoomMask();
		bool flag = HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		if (gamerInfo.indexInRoom >= 9)
		{
			if (flag)
			{
				int[] kTeam2RoomIndexArray = GlobalVariables.kTeam2RoomIndexArray;
				foreach (int num in kTeam2RoomIndexArray)
				{
					if ((usedIndexInRoomMask & (1 << num)) == 0)
					{
						return num;
					}
				}
				int[] kTeam1RoomIndexArray = GlobalVariables.kTeam1RoomIndexArray;
				foreach (int num2 in kTeam1RoomIndexArray)
				{
					if ((usedIndexInRoomMask & (1 << num2)) == 0)
					{
						return num2;
					}
				}
			}
			else
			{
				for (int k = 1; k < 9; k++)
				{
					if ((usedIndexInRoomMask & (1 << k)) == 0)
					{
						return k;
					}
				}
			}
		}
		else if (flag && gamerInfo.indexInRoom % 2 == 0)
		{
			int[] kTeam1RoomIndexArray2 = GlobalVariables.kTeam1RoomIndexArray;
			foreach (int num3 in kTeam1RoomIndexArray2)
			{
				if ((usedIndexInRoomMask & (1 << num3)) == 0)
				{
					return num3;
				}
			}
		}
		return gamerInfo.indexInRoom;
	}

	public int GetNextTeamFreeIndexInRoomExcludeObserver(GamerInfo gamerInfo)
	{
		int usedIndexInRoomMask = GetUsedIndexInRoomMask();
		if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType) && gamerInfo.teamIndex == 1)
		{
			int[] kTeam2RoomIndexArray = GlobalVariables.kTeam2RoomIndexArray;
			foreach (int num in kTeam2RoomIndexArray)
			{
				if ((usedIndexInRoomMask & (1 << num)) == 0)
				{
					return num;
				}
			}
		}
		return gamerInfo.indexInRoom;
	}

	public bool IsIndexInRoomUsed(int indexInRoom)
	{
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (gamerInfo.indexInRoom == indexInRoom)
			{
				return true;
			}
		}
		return false;
	}

	public int RemainGamersCount()
	{
		return allGamerInfo.Count;
	}

	public bool IsRoomModeCouldStart()
	{
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (gamerInfo.waitingCharacterType == WaitingCharacterType.Player)
			{
				hashSet.Add(gamerInfo.teamIndex);
			}
		}
		return hashSet.Count >= 2;
	}

	private void ReassignAllGamerTeam()
	{
		foreach (GamerInfo item in allGamerInfo)
		{
			item.teamIndex = 0;
		}
		foreach (GamerInfo item2 in allGamerInfo)
		{
			AssignTeamToGamerInfo(item2);
		}
	}

	public void AddSelfGamerInfo(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[GamerInfoManager] AddSelfGamerInfo gamerInfo:{0}", gamerInfo);
		if (!allSelfGamerInfo.Contains(gamerInfo))
		{
			allSelfGamerInfo.Add(gamerInfo);
		}
		foreach (ISelfGamerInfoChangedCallback selfGamerInfoChangedCallbackse in m_SelfGamerInfoChangedCallbackses)
		{
			selfGamerInfoChangedCallbackse.OnSelfGamerInfoCountChanged(allSelfGamerInfo.Count);
		}
	}

	public void RemoveSelfGamerInfo(GamerInfo gamerInfo)
	{
		if (allSelfGamerInfo.Contains(gamerInfo))
		{
			Debug.LogFormat("[GamerInfoManager] RemoveSelfGamerInfo gamerInfo:{0}", gamerInfo);
			allSelfGamerInfo.Remove(gamerInfo);
		}
		foreach (ISelfGamerInfoChangedCallback selfGamerInfoChangedCallbackse in m_SelfGamerInfoChangedCallbackses)
		{
			selfGamerInfoChangedCallbackse.OnSelfGamerInfoCountChanged(allSelfGamerInfo.Count);
		}
	}

	public int GetCalculateTeamType()
	{
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		GlobalVariables.GameModeTeamType gameModeTeamType2 = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType);
		int num = 0;
		switch (gameModeTeamType2)
		{
		case GlobalVariables.GameModeTeamType.Solo:
			return 0;
		case GlobalVariables.GameModeTeamType.Team:
			if (gameModeTeamType == GlobalVariables.GameModeTeamType.Random)
			{
				return 2;
			}
			return 1;
		default:
			return gameModeTeamType switch
			{
				GlobalVariables.GameModeTeamType.Solo => 0, 
				GlobalVariables.GameModeTeamType.Team => 1, 
				GlobalVariables.GameModeTeamType.Random => 2, 
				_ => throw new ArgumentException("CalculateTeamIndexImpl exception."), 
			};
		}
	}

	public bool CheckCalculateTeamIndexContidion(GamerInfo _gamerInfo)
	{
		if (_gamerInfo.waitingCharacterType == WaitingCharacterType.Spectator)
		{
			return false;
		}
		GlobalVariables.GameModeTeamType gameModeTeamType = HelperUtil.GetGameModeTeamType(SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType);
		return gameModeTeamType != GlobalVariables.GameModeTeamType.Unknown;
	}

	public int CalculateTeamIndexByRoomIndex(GamerInfo _gamerInfo)
	{
		if (_gamerInfo.indexInRoom % 2 == 1)
		{
			return 1;
		}
		return 2;
	}

	private int CalculateTeamIndex(GamerInfo _gamerInfo)
	{
		int num = 0;
		if (!m_CheckCalculateTeamIndexContidionDelegate(_gamerInfo))
		{
			return 0;
		}
		return GetCalculateTeamType() switch
		{
			0 => (_gamerInfo.waitingCharacterType != WaitingCharacterType.Player) ? m_CalculateTeamIndexSoloDelegate(_gamerInfo) : _gamerInfo.indexInRoom, 
			1 => (_gamerInfo.waitingCharacterType != WaitingCharacterType.Player) ? m_CalculateTeamIndexTeamDelegate(_gamerInfo) : CalculateTeamIndexByRoomIndex(_gamerInfo), 
			2 => CalculateTeamIndexByRoomIndex(_gamerInfo), 
			_ => throw new Exception("CalculateTeamIndexImpl exception."), 
		};
	}

	public void SetCalculateTeamIndexSoloDelegate(CalculateTeamIndexSoloDelegate calculateTeamIndexSoloDelegate)
	{
		m_CalculateTeamIndexSoloDelegate = calculateTeamIndexSoloDelegate;
	}

	public void SetCalculateTeamIndexTeamDelegate(CalculateTeamIndexTeamDelegate calculateTeamIndexTeamDelegate)
	{
		m_CalculateTeamIndexTeamDelegate = calculateTeamIndexTeamDelegate;
	}

	public void SetSetAiCtrlTypeDelegate(SetAiCtrlTypeDelegate setAiCtrlTypeDelegate)
	{
		m_SetAiCtrlTypeDelegate = setAiCtrlTypeDelegate;
	}

	public void SetCheckCalculateTeamIndexContidionDelegate(CheckCalculateTeamIndexContidionDelegate checkCalculateTeamIndexContidionDelegate)
	{
		m_CheckCalculateTeamIndexContidionDelegate = checkCalculateTeamIndexContidionDelegate;
	}

	private int GetFreeIndex()
	{
		int num = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			num |= 1 << gamerInfo.index;
		}
		for (int j = 1; j <= 15; j++)
		{
			if ((num & (1 << j)) == 0)
			{
				return j;
			}
		}
		Debug.LogError("[GamerInfoManager] all available indexes are used up");
		return m_CurrentAddedCount;
	}

	public GamerInfo GetGamerInfo(int gamerIndex)
	{
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			if (gamerIndex == allGamerInfo[i].index)
			{
				return allGamerInfo[i];
			}
		}
		return null;
	}

	public GamerInfo GetGamerInfoByRoomIndex(int roomIndex)
	{
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			if (roomIndex == allGamerInfo[i].indexInRoom)
			{
				return allGamerInfo[i];
			}
		}
		return null;
	}

	public GamerInfo GetGamerInfoByTeamIndex(int teamIndex)
	{
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			if (teamIndex == allGamerInfo[i].teamIndex)
			{
				return allGamerInfo[i];
			}
		}
		return null;
	}

	public bool IsSelfObserverMode()
	{
		if (allSelfGamerInfo.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < allSelfGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allSelfGamerInfo[i];
			if (gamerInfo.indexInRoom < 9)
			{
				return false;
			}
		}
		return true;
	}

	public int GetSelfCharacterNum()
	{
		int num = 0;
		for (int i = 0; i < allSelfGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allSelfGamerInfo[i];
			if (gamerInfo.indexInRoom < 9)
			{
				num++;
			}
		}
		return Mathf.Max(1, num);
	}

	private void AddAiGamerInfo(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[GamerInfoManager] AddAiGamerInfo, gamerInfo:{0}", gamerInfo);
		allAiGamerInfo.Add(gamerInfo);
		if (!isDisabled)
		{
			gamerInfo.gamerName = allAiGamerInfo.Count.ToString();
		}
		isExistAiGamer = true;
		foreach (IAiGamerInfoGeneratedCallback aiGamerInfoGeneratedCallbackse in m_AiGamerInfoGeneratedCallbackses)
		{
			aiGamerInfoGeneratedCallbackse.OnAiGamerInfoGenerated(gamerInfo);
		}
	}

	private void RemoveAiGamerInfo(GamerInfo gamerInfo)
	{
		Debug.LogFormat("[GamerInfoManager] RemoveAiGamerInfo, gamerInfo:{0}", gamerInfo);
		allAiGamerInfo.Remove(gamerInfo);
		if (allAiGamerInfo.Count == 0)
		{
			isExistAiGamer = false;
		}
		if (!isDisabled)
		{
			for (int i = 0; i < allAiGamerInfo.Count; i++)
			{
				allAiGamerInfo[i].gamerName = (i + 1).ToString();
			}
		}
	}

	public GamerInfo GetSelfGamer(int localId)
	{
		for (int i = 0; i < allSelfGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allSelfGamerInfo[i];
			if (gamerInfo.localId == localId)
			{
				return gamerInfo;
			}
		}
		return null;
	}

	public int GetSelfLocalId(int index)
	{
		if (index >= 0 && index < allSelfGamerInfo.Count)
		{
			return allSelfGamerInfo[index].localId;
		}
		return 0;
	}

	public int GetNextValidLocalId(string accountId)
	{
		List<GamerInfo> list = new List<GamerInfo>();
		if (ClientIdExist(accountId))
		{
			list = GetGamerInfoList(accountId);
		}
		int result = list.Count;
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num |= 1 << list[i].localId;
		}
		for (int j = 0; j < 12; j++)
		{
			if ((num & (1 << j)) == 0)
			{
				result = j;
				break;
			}
		}
		return result;
	}

	private int CalculateTeamIndexSolo(GamerInfo _gamerInfo)
	{
		int result = 0;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (_gamerInfo.accountId != "AiClientId" && gamerInfo.accountId == _gamerInfo.accountId && gamerInfo != _gamerInfo)
			{
				result = gamerInfo.teamIndex;
				break;
			}
			if (gamerInfo.teamIndex == 1)
			{
				num++;
			}
			else if (gamerInfo.teamIndex == 2)
			{
				num2++;
			}
		}
		if (num > num2)
		{
			result = 2;
		}
		return result;
	}

	private int CalculateTeamIndexTeam(GamerInfo _gamerInfo)
	{
		int i = 0;
		HashSet<int> hashSet = new HashSet<int>();
		for (int j = 0; j < allGamerInfo.Count; j++)
		{
			GamerInfo gamerInfo = allGamerInfo[j];
			hashSet.Add(gamerInfo.teamIndex);
		}
		for (; hashSet.Contains(i); i++)
		{
		}
		return i;
	}

	public int GetAccountIdCountExceptAi()
	{
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (!string.IsNullOrEmpty(gamerInfo.accountId) && gamerInfo.accountId != "AiClientId" && gamerInfo.accountId != "LocalClientId")
			{
				hashSet.Add(gamerInfo.accountId);
			}
		}
		return hashSet.Count;
	}

	public int GetCharacterNum()
	{
		int num = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			WaitingCharacterType characterTypeByRoomIndex = HelperUtil.GetCharacterTypeByRoomIndex(gamerInfo.indexInRoom);
			if (characterTypeByRoomIndex == WaitingCharacterType.Player)
			{
				num++;
			}
		}
		return num;
	}

	public int GetObserverNum()
	{
		int num = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			WaitingCharacterType characterTypeByRoomIndex = HelperUtil.GetCharacterTypeByRoomIndex(gamerInfo.indexInRoom);
			if (characterTypeByRoomIndex == WaitingCharacterType.Spectator)
			{
				num++;
			}
		}
		return num;
	}

	public int GetLocalIndex(GamerInfo gamerInfo)
	{
		List<GamerInfo> gamerInfoList = GetGamerInfoList(gamerInfo.accountId);
		if (gamerInfoList == null)
		{
			return 1;
		}
		int num = 0;
		for (int i = 0; i < gamerInfoList.Count; i++)
		{
			if (gamerInfoList[i].localIndex > num)
			{
				num = gamerInfoList[i].localIndex;
			}
		}
		return num + 1;
	}

	public int GetValidIndexInRoom(bool isPlayer, int teamIndex)
	{
		List<int> list = null;
		if (isPlayer)
		{
			switch (teamIndex)
			{
			case 1:
				list = new List<int> { 1, 3, 5, 7 };
				break;
			case 2:
				list = new List<int> { 2, 4, 6, 8 };
				break;
			}
		}
		else
		{
			list = new List<int> { 9, 10, 11, 12 };
		}
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			list.Remove(gamerInfo.indexInRoom);
		}
		for (int j = 0; j < list.Count; j++)
		{
			int num = list[j];
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState.GetClosedState(num - 1))
			{
				list.RemoveAt(j);
				j--;
			}
		}
		if (list.Count > 0)
		{
			return list[0];
		}
		return 0;
	}

	private void CaculateAllNums()
	{
		characterNum = 0;
		characterNumInTeam1 = 0;
		characterNumInTeam2 = 0;
		spectatorNum = 0;
		for (int i = 0; i < allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = allGamerInfo[i];
			if (!(gamerInfo != null))
			{
				continue;
			}
			if (gamerInfo.indexInRoom <= 8)
			{
				characterNum++;
				if (gamerInfo.indexInRoom % 2 == 1)
				{
					characterNumInTeam1++;
				}
				else
				{
					characterNumInTeam2++;
				}
			}
			else
			{
				spectatorNum++;
			}
		}
	}

	void GamerInfo.IIndexInRoomChangedCallback.OnIndexInRoomChanged(GamerInfo gamerInfo)
	{
		CaculateAllNums();
	}

	void StaticGameInfo.ICurrentMapGameModeTypeChangedCallbacks.OnCurrentMapGameModeTypeChanged(GlobalVariables.GameModeType oriGameModeType, GlobalVariables.GameModeType gameModeType)
	{
		if (!isDisabled)
		{
			m_AllGamerTeamIndexDirty = true;
		}
	}

	void StaticGameInfo.IAccountSetGameModeTypeChangedCallbacks.OnAccountSetGameModeTypeChanged(GlobalVariables.GameModeType oriModeType, GlobalVariables.GameModeType gameModeType)
	{
		if (!isDisabled)
		{
			m_AllGamerTeamIndexDirty = true;
		}
	}
}
