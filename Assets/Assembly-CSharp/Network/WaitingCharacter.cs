using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Network;

public class WaitingCharacter : MonoBehaviour, GamerInfo.IIndexInRoomChangedCallback, GamerInfo.IAccountIdChangedCallback, GamerInfo.ITeamIndexChangedCallback, GamerInfo.IGamerNameChangedCallback, GamerInfo.ILocalIdChangedCallback
{
	public interface IWaitingCharacterNameChangedCallbacks
	{
		void OnWaitingCharacterNameChanged(WaitingCharacter waitingCharacter);
	}

	public interface WaitingCharacterIsOwnerChangedCallbacks
	{
		void OnWaitingCharacterIsOwnerChanged(bool isOwner);
	}

	public interface IWaitingCharacterTeamNameChangedCallbacks
	{
		void OnWaitingCharacterTeamNameChanged(WaitingCharacter waitingCharacter, string oriWaitingCharacterTeamName);
	}

	public interface IRoomIndexChangedCallbacks
	{
		void OnRoomIndexChanged(int newRoomIndex, WaitingCharacter waitingCharacter);
	}

	private HashSet<IWaitingCharacterNameChangedCallbacks> m_WaitingCharacterNameChangedCallbackses = new HashSet<IWaitingCharacterNameChangedCallbacks>();

	private HashSet<WaitingCharacterIsOwnerChangedCallbacks> m_WaitingCharacterIsOwnerChangedCallbackses = new HashSet<WaitingCharacterIsOwnerChangedCallbacks>();

	private HashSet<IWaitingCharacterTeamNameChangedCallbacks> m_WaitingCharacterTeamNameChangedCallbackses = new HashSet<IWaitingCharacterTeamNameChangedCallbacks>();

	private HashSet<IRoomIndexChangedCallbacks> m_RoomIndexChangedCallbackses = new HashSet<IRoomIndexChangedCallbacks>();

	private GamerInfo m_GamerInfo;

	private int m_Index = 0;

	private int m_TeamIndex = 0;

	private string m_CharacterName;

	private WaitingCharacterType m_WaitingCharacterType = WaitingCharacterType.Unknown;

	private int m_IndexInRoom = 0;

	private string m_TeamName;

	public string m_AccountId;

	public int localId;

	public GamerInfo gamerInfo
	{
		get
		{
			return m_GamerInfo;
		}
		private set
		{
			if (m_GamerInfo != value)
			{
				if (m_GamerInfo != null)
				{
					m_GamerInfo.RemoveIndexInRoomChangedCallback(this);
					m_GamerInfo.RemoveAccountIdChangedCallback(this);
					m_GamerInfo.RemoveTeamIndexChangedCallback(this);
					m_GamerInfo.RemoveGamerNameChangedCallback(this);
					m_GamerInfo.RemoveLocalIdChangedCallback(this);
				}
				m_GamerInfo = value;
				Debug.LogFormat("[WaitingCharacter] new gamerInfo:{0} for WaitingCharacter:{1}", (m_GamerInfo == null) ? "null" : m_GamerInfo.ToString(), this);
				if (m_GamerInfo != null)
				{
					teamIndex = m_GamerInfo.teamIndex;
					characterName = gamerInfo.gamerName;
					accountId = gamerInfo.accountId;
					localId = gamerInfo.localId;
					indexInRoom = gamerInfo.indexInRoom;
					m_GamerInfo.AddIndexInRoomChangedCallback(this);
					m_GamerInfo.AddAccountIdChangedCallback(this);
					m_GamerInfo.AddTeamIndexChangedCallback(this);
					m_GamerInfo.AddGamerNameChangedCallback(this);
					m_GamerInfo.AddLocalIdChangedCallback(this);
				}
			}
		}
	}

	public int index
	{
		get
		{
			return m_Index;
		}
		set
		{
			if (m_Index != value)
			{
				m_Index = value;
				Debug.LogFormat("[WaitingCharacter] new index:{0} for WaitingCharacter:{1}", m_Index, this);
			}
		}
	}

	public int teamIndex
	{
		get
		{
			return m_TeamIndex;
		}
		set
		{
			if (m_TeamIndex != value)
			{
				m_TeamIndex = value;
				Debug.LogFormat("[WaitingCharacter] new teamIndex:{0} for WaitingCharacter:{1}", m_TeamIndex, this);
				teamName = string.Format("{0}{1}", "Team", m_TeamIndex);
			}
		}
	}

	public string characterName
	{
		get
		{
			return m_CharacterName;
		}
		set
		{
			if (!(m_CharacterName != value))
			{
				return;
			}
			string text = m_CharacterName;
			m_CharacterName = value;
			Debug.LogFormat("[WaitingCharacter] new characterName:{0} for WaitingCharacter:{1}", m_CharacterName, this);
			foreach (IWaitingCharacterNameChangedCallbacks waitingCharacterNameChangedCallbackse in m_WaitingCharacterNameChangedCallbackses)
			{
				waitingCharacterNameChangedCallbackse.OnWaitingCharacterNameChanged(this);
			}
		}
	}

	public WaitingCharacterType waitingCharacterType
	{
		get
		{
			return m_WaitingCharacterType;
		}
		private set
		{
			if (m_WaitingCharacterType != value)
			{
				m_WaitingCharacterType = value;
			}
		}
	}

	public int indexInRoom
	{
		get
		{
			return m_IndexInRoom;
		}
		set
		{
			if (m_IndexInRoom == value)
			{
				return;
			}
			m_IndexInRoom = value;
			Debug.LogFormat("[WaitingCharacter] new indexInRoom:{0} for WaitingCharacter:{1}", m_IndexInRoom, this);
			waitingCharacterType = HelperUtil.GetCharacterTypeByRoomIndex(m_IndexInRoom);
			foreach (IRoomIndexChangedCallbacks roomIndexChangedCallbackse in m_RoomIndexChangedCallbackses)
			{
				roomIndexChangedCallbackse.OnRoomIndexChanged(m_IndexInRoom, this);
			}
		}
	}

	public string teamName
	{
		get
		{
			return m_TeamName;
		}
		private set
		{
			if (!(m_TeamName != value))
			{
				return;
			}
			string oriWaitingCharacterTeamName = m_TeamName;
			m_TeamName = value;
			foreach (IWaitingCharacterTeamNameChangedCallbacks waitingCharacterTeamNameChangedCallbackse in m_WaitingCharacterTeamNameChangedCallbackses)
			{
				waitingCharacterTeamNameChangedCallbackse.OnWaitingCharacterTeamNameChanged(this, oriWaitingCharacterTeamName);
			}
		}
	}

	public string accountId
	{
		get
		{
			return m_AccountId;
		}
		set
		{
			m_AccountId = value;
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && value == "LocalClientId")
			{
				SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Add(this);
			}
		}
	}

	public void AddWaitingCharacterNameChangedCallback(IWaitingCharacterNameChangedCallbacks callbacks)
	{
		m_WaitingCharacterNameChangedCallbackses.Add(callbacks);
	}

	public void RemoveWaitingCharacterNameChangedCallback(IWaitingCharacterNameChangedCallbacks callbacks)
	{
		m_WaitingCharacterNameChangedCallbackses.Remove(callbacks);
	}

	public void AddWaitingCharacterIsOwnerChangeCallback(WaitingCharacterIsOwnerChangedCallbacks callbacks)
	{
		m_WaitingCharacterIsOwnerChangedCallbackses.Add(callbacks);
	}

	public void RemoveWaitingCharacterIsOwnerChangeCallback(WaitingCharacterIsOwnerChangedCallbacks callbacks)
	{
		m_WaitingCharacterIsOwnerChangedCallbackses.Remove(callbacks);
	}

	public void AddWaitingCharacterTeamNameChangedCallback(IWaitingCharacterTeamNameChangedCallbacks callbacks)
	{
		m_WaitingCharacterTeamNameChangedCallbackses.Add(callbacks);
	}

	public void RemoveWaitingCharacterTeamNameChangedCallback(IWaitingCharacterTeamNameChangedCallbacks callbacks)
	{
		m_WaitingCharacterTeamNameChangedCallbackses.Remove(callbacks);
	}

	public void AddRoomIndexChangeCallback(IRoomIndexChangedCallbacks callbacks)
	{
		m_RoomIndexChangedCallbackses.Add(callbacks);
	}

	public void RemoveRoomIndexChangeCallback(IRoomIndexChangedCallbacks callbacks)
	{
		m_RoomIndexChangedCallbackses.Remove(callbacks);
	}

	protected void Awake()
	{
		Debug.LogFormat("[WaitingCharacter] Awake, this:{0}", this);
		if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton == null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.allWaitingCharacterReserved.Add(this);
		}
		else
		{
			SingletonMonoBehaviour<WaitingCharacterManager>.singleton.AddNewWaitingCharacter(this);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (index <= 0 || !(this.gamerInfo == null) || !(SingletonMonoBehaviour<GamerInfoManager>.singleton != null))
		{
			return;
		}
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.index == index)
			{
				this.gamerInfo = gamerInfo;
				break;
			}
		}
	}

	private void OnDestroy()
	{
		Debug.LogFormat("[WaitingCharacter] OnDestroy, this:{0}", this);
		index = -1;
		gamerInfo = null;
		m_WaitingCharacterNameChangedCallbackses.Clear();
		m_WaitingCharacterIsOwnerChangedCallbackses.Clear();
		m_WaitingCharacterTeamNameChangedCallbackses.Clear();
		m_RoomIndexChangedCallbackses.Clear();
		if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton != null)
		{
			SingletonMonoBehaviour<WaitingCharacterManager>.singleton.RemoveWaitingCharacter(this);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode && SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Contains(this))
			{
				SingletonMonoBehaviour<WaitingCharacterManager>.singleton.waitingCharacterSelfs.Remove(this);
			}
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[index:{0}", index);
		stringBuilder.AppendFormat(", characterName:{0}", characterName);
		stringBuilder.AppendFormat(", accountId:{0}", accountId);
		stringBuilder.AppendFormat(", localId:{0}", localId);
		stringBuilder.AppendFormat(", teamIndex:{0}", teamIndex);
		if (gamerInfo == null)
		{
			stringBuilder.AppendFormat(", gamerInfo:null");
		}
		else
		{
			stringBuilder.AppendFormat(", gamerInfo:{0}", gamerInfo);
		}
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	void GamerInfo.IIndexInRoomChangedCallback.OnIndexInRoomChanged(GamerInfo gamerInfo)
	{
		indexInRoom = gamerInfo.indexInRoom;
	}

	void GamerInfo.IAccountIdChangedCallback.OnAccountIdAssigned(GamerInfo gamerInfo)
	{
		if (gamerInfo != null)
		{
			accountId = gamerInfo.accountId;
		}
	}

	void GamerInfo.ITeamIndexChangedCallback.OnTeamIndexChanged(GamerInfo gamerInfo)
	{
		teamIndex = gamerInfo.teamIndex;
	}

	void GamerInfo.IGamerNameChangedCallback.OnGamerNameChanged(GamerInfo gamerInfo)
	{
		characterName = gamerInfo.gamerName;
	}

	void GamerInfo.ILocalIdChangedCallback.OnLocalIdChanged(GamerInfo gamerInfo)
	{
		localId = gamerInfo.localId;
	}
}
