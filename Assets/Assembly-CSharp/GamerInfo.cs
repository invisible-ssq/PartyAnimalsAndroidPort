using System;
using System.Collections.Generic;
using System.Text;
using NeoAi;
using UnityEngine;

public class GamerInfo : MonoBehaviour
{
	public interface IIndexChangedCallback
	{
		void OnIndexChanged(GamerInfo gamerInfo);
	}

	public interface ITeamIndexChangedCallback
	{
		void OnTeamIndexChanged(GamerInfo gamerInfo);
	}

	public interface IGamerNameChangedCallback
	{
		void OnGamerNameChanged(GamerInfo gamerInfo);
	}

	public interface ILocalIdChangedCallback
	{
		void OnLocalIdChanged(GamerInfo gamerInfo);
	}

	public interface IAiCtrlTypeChangedCallback
	{
		void OnAiCtrlTypeChanged(GamerInfo gamerInfo);
	}

	public interface IAfkTimeIntChangedCallback
	{
		void OnAfkTimeIntChanged(GamerInfo gamerInfo);
	}

	public interface IIndexInRoomChangedCallback
	{
		void OnIndexInRoomChanged(GamerInfo gamerInfo);
	}

	public interface IAccountIdChangedCallback
	{
		void OnAccountIdAssigned(GamerInfo gamerInfo);
	}

	public interface ILocalIndexChangedCallback
	{
		void OnLocalIndexChanged(GamerInfo gamerInfo);
	}

	public interface IAiDifficultyChangedCallback
	{
		void OnAiDifficultyChanged(GamerInfo gamerInfo);
	}

	public interface IControlGainedChangedCallbacks
	{
		void OnControlGainedChanged(GamerInfo gamerInfo);
	}

	public interface ICharacterAfkCallbacks
	{
		void OnCharacterAfkWarning(GamerInfo gamerInfo);

		void OnCharacterAfk(GamerInfo gamerInfo);
	}

	private HashSet<IIndexChangedCallback> m_IndexChangedCallbacks = new HashSet<IIndexChangedCallback>();

	private HashSet<ITeamIndexChangedCallback> m_TeamIndexChangedCallbacks = new HashSet<ITeamIndexChangedCallback>();

	private HashSet<IGamerNameChangedCallback> m_GamerNameChangedCallbacks = new HashSet<IGamerNameChangedCallback>();

	private HashSet<ILocalIdChangedCallback> m_LocalIdChangedCallbacks = new HashSet<ILocalIdChangedCallback>();

	private HashSet<IAiCtrlTypeChangedCallback> m_AiCtrlTypeChangedCallbacks = new HashSet<IAiCtrlTypeChangedCallback>();

	private HashSet<IAfkTimeIntChangedCallback> m_AfkTimeIntChangedCallbacks = new HashSet<IAfkTimeIntChangedCallback>();

	private int m_Index = 0;

	private int m_TeamIndex = 0;

	private string m_AccountId;

	private string m_SkinName;

	private string m_GamerName;

	private string m_SessionId;

	private int m_LocalId;

	private int m_LocalIndex;

	private GlobalVariables.AiDifficulty m_AiDifficulty = GlobalVariables.AiDifficulty.Normal;

	private bool m_ControlGained = false;

	private WaitingCharacterType m_WaitingCharacterType = WaitingCharacterType.Unknown;

	private AiMainFacade.AiCtrlType m_AiCtrlType = AiMainFacade.AiCtrlType.Unknown;

	private int m_AfkTimeInt = 0;

	private bool m_IsAfkWarning = false;

	private float m_AfkTime;

	private bool m_IsMarkToDestroy;

	private float m_MaxAfkTime = float.MaxValue;

	private int m_IndexInRoom = 0;

	private HashSet<IIndexInRoomChangedCallback> m_IndexInRoomChangedCallbacks = new HashSet<IIndexInRoomChangedCallback>();

	private HashSet<IAccountIdChangedCallback> m_AccountIdChangedCallbacks = new HashSet<IAccountIdChangedCallback>();

	private HashSet<ILocalIndexChangedCallback> m_LocalIndexChangedCallbacks = new HashSet<ILocalIndexChangedCallback>();

	private HashSet<IAiDifficultyChangedCallback> m_AiDifficultyChangedCallbacks = new HashSet<IAiDifficultyChangedCallback>();

	private HashSet<IControlGainedChangedCallbacks> m_ControlGainedChangedCallbackses = new HashSet<IControlGainedChangedCallbacks>();

	private HashSet<ICharacterAfkCallbacks> m_CharacterAfkCallbackses = new HashSet<ICharacterAfkCallbacks>();

	public int index
	{
		get
		{
			return m_Index;
		}
		set
		{
			if (m_Index == value)
			{
				return;
			}
			if (m_Index > 0)
			{
				Debug.LogErrorFormat("[GamerInfo] index has already been set, gamerInfo:{0}, value:{1}", this, value);
				return;
			}
			m_Index = value;
			Debug.LogFormat("[GamerInfo] index:{0} this:{1}", m_Index, this);
			foreach (IIndexChangedCallback indexChangedCallback in m_IndexChangedCallbacks)
			{
				indexChangedCallback.OnIndexChanged(this);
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
			if (m_TeamIndex == value)
			{
				return;
			}
			m_TeamIndex = value;
			Debug.LogFormat("[GamerInfo] teamIndex:{0} this:{1}", m_TeamIndex, this);
			foreach (ITeamIndexChangedCallback teamIndexChangedCallback in m_TeamIndexChangedCallbacks)
			{
				teamIndexChangedCallback.OnTeamIndexChanged(this);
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
			if (!(value != m_AccountId))
			{
				return;
			}
			if (m_AccountId != null)
			{
				Debug.LogError("Another accountId has already been set");
			}
			m_AccountId = value;
			Debug.LogFormat("[GamerInfo] accountId:{0} this:{1}", m_AccountId, this);
			foreach (IAccountIdChangedCallback accountIdChangedCallback in m_AccountIdChangedCallbacks)
			{
				accountIdChangedCallback.OnAccountIdAssigned(this);
			}
		}
	}

	public string skinName
	{
		get
		{
			return m_SkinName;
		}
		set
		{
			if (m_SkinName != value)
			{
				m_SkinName = value;
				Debug.LogFormat("[GamerInfo] new skinName:{0} for gamerInfo:{1}", m_SkinName, this);
			}
		}
	}

	public string gamerName
	{
		get
		{
			return m_GamerName;
		}
		set
		{
			if (!(m_GamerName != value))
			{
				return;
			}
			m_GamerName = value;
			Debug.LogFormat("[GamerInfo] gamerName:{0} this:{1}", m_GamerName, this);
			foreach (IGamerNameChangedCallback gamerNameChangedCallback in m_GamerNameChangedCallbacks)
			{
				try
				{
					gamerNameChangedCallback.OnGamerNameChanged(this);
				}
				catch (Exception arg)
				{
					Debug.LogError($"[GamerInfo] gamerName exception:{arg}");
				}
			}
		}
	}

	public string sessionId
	{
		get
		{
			return m_SessionId;
		}
		set
		{
			if (m_SessionId != value)
			{
				m_SessionId = value;
				Debug.LogFormat("[GamerInfo] new sessionId:{0} for GamerInfo:{1}", m_SessionId, this);
			}
		}
	}

	public int localId
	{
		get
		{
			return m_LocalId;
		}
		set
		{
			m_LocalId = value;
			Debug.LogFormat("[GamerInfo] localId:{0} this:{1}", m_LocalId, this);
			foreach (ILocalIdChangedCallback localIdChangedCallback in m_LocalIdChangedCallbacks)
			{
				localIdChangedCallback.OnLocalIdChanged(this);
			}
		}
	}

	public int localIndex
	{
		get
		{
			return m_LocalIndex;
		}
		set
		{
			if (m_LocalIndex == value)
			{
				return;
			}
			m_LocalIndex = value;
			Debug.LogFormat("[GamerInfo] localIndex:{0} this:{1}", m_LocalIndex, this);
			foreach (ILocalIndexChangedCallback localIndexChangedCallback in m_LocalIndexChangedCallbacks)
			{
				localIndexChangedCallback.OnLocalIndexChanged(this);
			}
		}
	}

	public GlobalVariables.AiDifficulty aiDifficulty
	{
		get
		{
			return m_AiDifficulty;
		}
		set
		{
			if (m_AiDifficulty == value)
			{
				return;
			}
			m_AiDifficulty = value;
			Debug.LogFormat("[GamerInfo] new aiDifficulty:{0} for GamerInfo:{1}", m_AiDifficulty, this);
			foreach (IAiDifficultyChangedCallback aiDifficultyChangedCallback in m_AiDifficultyChangedCallbacks)
			{
				aiDifficultyChangedCallback.OnAiDifficultyChanged(this);
			}
		}
	}

	public bool controlGained
	{
		get
		{
			return m_ControlGained;
		}
		set
		{
			if (m_ControlGained == value)
			{
				return;
			}
			m_ControlGained = value;
			Debug.LogFormat("[GamerInfo] new controlGained:{0} for GamerInfo:{1}", m_ControlGained, this);
			foreach (IControlGainedChangedCallbacks controlGainedChangedCallbackse in m_ControlGainedChangedCallbackses)
			{
				controlGainedChangedCallbackse.OnControlGainedChanged(this);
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

	public AiMainFacade.AiCtrlType aiCtrlType
	{
		get
		{
			return m_AiCtrlType;
		}
		set
		{
			if (!SingletonMonoBehaviour<GamerInfoManager>.singleton.isExistAiGamer)
			{
				value = AiMainFacade.AiCtrlType.Unknown;
			}
			if (m_AiCtrlType == value)
			{
				return;
			}
			m_AiCtrlType = value;
			Debug.LogFormat("[GamerInfo] aiCtrlType:{0} this:{1}", m_AiCtrlType, this);
			foreach (IAiCtrlTypeChangedCallback aiCtrlTypeChangedCallback in m_AiCtrlTypeChangedCallbacks)
			{
				aiCtrlTypeChangedCallback.OnAiCtrlTypeChanged(this);
			}
		}
	}

	public int afkTimeInt
	{
		get
		{
			return m_AfkTimeInt;
		}
		set
		{
			if (m_AfkTimeInt == value)
			{
				return;
			}
			m_AfkTimeInt = value;
			Debug.LogFormat("[GamerInfo] afkTimeInt:{0} this:{1}", m_AfkTimeInt, this);
			foreach (IAfkTimeIntChangedCallback afkTimeIntChangedCallback in m_AfkTimeIntChangedCallbacks)
			{
				afkTimeIntChangedCallback.OnAfkTimeIntChanged(this);
			}
		}
	}

	public bool isAfkWarning
	{
		get
		{
			return m_IsAfkWarning;
		}
		set
		{
			if (m_IsAfkWarning == value)
			{
				return;
			}
			m_IsAfkWarning = value;
			Debug.LogFormat("new isAfkWarning:{0} for gamerInfo:{1}", m_IsAfkWarning, this);
			foreach (ICharacterAfkCallbacks characterAfkCallbackse in m_CharacterAfkCallbackses)
			{
				characterAfkCallbackse.OnCharacterAfkWarning(this);
			}
		}
	}

	public float afkTime
	{
		get
		{
			return m_AfkTime;
		}
		set
		{
			if (Mathf.Approximately(m_AfkTime, value))
			{
				return;
			}
			m_AfkTime = value;
			isAfkWarning = m_AfkTime >= m_AfkWarningTime;
			if (!(m_AfkTime >= m_MaxAfkTime))
			{
				return;
			}
			foreach (ICharacterAfkCallbacks characterAfkCallbackse in m_CharacterAfkCallbackses)
			{
				characterAfkCallbackse.OnCharacterAfk(this);
			}
			m_AfkTime = float.MinValue;
		}
	}

	public bool isMarkToDestroy
	{
		get
		{
			return m_IsMarkToDestroy;
		}
		set
		{
			if (m_IsMarkToDestroy != value)
			{
				m_IsMarkToDestroy = value;
				Debug.LogFormat("[GamerInfo] isMarkToDestroy:{0}", m_IsMarkToDestroy);
			}
		}
	}

	private float m_AfkWarningTime => m_MaxAfkTime - 30f;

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
			Debug.LogFormat("[GamerInfo] indexInRoom:{0} this:{1}", m_IndexInRoom, this);
			waitingCharacterType = HelperUtil.GetCharacterTypeByRoomIndex(m_IndexInRoom);
			SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignTeamToGamerInfo(this);
			foreach (IIndexInRoomChangedCallback indexInRoomChangedCallback in m_IndexInRoomChangedCallbacks)
			{
				indexInRoomChangedCallback.OnIndexInRoomChanged(this);
			}
		}
	}

	public int indexInRoomC
	{
		set
		{
			if (m_IndexInRoom == value)
			{
				return;
			}
			int num = m_IndexInRoom;
			m_IndexInRoom = value;
			Debug.LogFormat("[GamerInfo] new indexInRoom:{0} for GamerInfo:{1}", m_IndexInRoom, this);
			waitingCharacterType = HelperUtil.GetCharacterTypeByRoomIndex(m_IndexInRoom);
			foreach (IIndexInRoomChangedCallback indexInRoomChangedCallback in m_IndexInRoomChangedCallbacks)
			{
				indexInRoomChangedCallback.OnIndexInRoomChanged(this);
			}
		}
	}

	public bool isFirstPlayer { get; set; }

	public bool isDirty { get; set; }

	public void AddIndexChangedCallback(IIndexChangedCallback callback)
	{
		m_IndexChangedCallbacks.Add(callback);
	}

	public void RemoveIndexChangedCallback(IIndexChangedCallback callback)
	{
		m_IndexChangedCallbacks.Remove(callback);
	}

	public void AddTeamIndexChangedCallback(ITeamIndexChangedCallback callback)
	{
		m_TeamIndexChangedCallbacks.Add(callback);
	}

	public void RemoveTeamIndexChangedCallback(ITeamIndexChangedCallback callback)
	{
		m_TeamIndexChangedCallbacks.Remove(callback);
	}

	public void AddGamerNameChangedCallback(IGamerNameChangedCallback callback)
	{
		m_GamerNameChangedCallbacks.Add(callback);
	}

	public void RemoveGamerNameChangedCallback(IGamerNameChangedCallback callback)
	{
		m_GamerNameChangedCallbacks.Remove(callback);
	}

	public void AddLocalIdChangedCallback(ILocalIdChangedCallback callback)
	{
		m_LocalIdChangedCallbacks.Add(callback);
	}

	public void RemoveLocalIdChangedCallback(ILocalIdChangedCallback callback)
	{
		m_LocalIdChangedCallbacks.Remove(callback);
	}

	public void AddAiCtrlTypeChangedCallback(IAiCtrlTypeChangedCallback callback)
	{
		m_AiCtrlTypeChangedCallbacks.Add(callback);
	}

	public void RemoveAiCtrlTypeChangedCallback(IAiCtrlTypeChangedCallback callback)
	{
		m_AiCtrlTypeChangedCallbacks.Remove(callback);
	}

	public void AddAfkTimeIntChangedCallback(IAfkTimeIntChangedCallback callback)
	{
		m_AfkTimeIntChangedCallbacks.Add(callback);
	}

	public void RemoveAfkTimeIntChangedCallback(IAfkTimeIntChangedCallback callback)
	{
		m_AfkTimeIntChangedCallbacks.Remove(callback);
	}

	public void AddIndexInRoomChangedCallback(IIndexInRoomChangedCallback callback)
	{
		m_IndexInRoomChangedCallbacks.Add(callback);
	}

	public void RemoveIndexInRoomChangedCallback(IIndexInRoomChangedCallback callback)
	{
		m_IndexInRoomChangedCallbacks.Remove(callback);
	}

	public void AddAccountIdChangedCallback(IAccountIdChangedCallback callback)
	{
		m_AccountIdChangedCallbacks.Add(callback);
	}

	public void RemoveAccountIdChangedCallback(IAccountIdChangedCallback callback)
	{
		m_AccountIdChangedCallbacks.Remove(callback);
	}

	public void AddLocalIndexChangedCallback(ILocalIndexChangedCallback callback)
	{
		m_LocalIndexChangedCallbacks.Add(callback);
	}

	public void RemoveLocalIndexChangedCallback(ILocalIndexChangedCallback callback)
	{
		m_LocalIndexChangedCallbacks.Remove(callback);
	}

	public void AddAiDifficultyChangedCallback(IAiDifficultyChangedCallback callback)
	{
		m_AiDifficultyChangedCallbacks.Add(callback);
	}

	public void RemoveAiDifficultyChangedCallback(IAiDifficultyChangedCallback callback)
	{
		m_AiDifficultyChangedCallbacks.Remove(callback);
	}

	public void AddControlGainedChangedCallback(IControlGainedChangedCallbacks callbacks)
	{
		m_ControlGainedChangedCallbackses.Add(callbacks);
	}

	public void RemoveControlGainedChangedCallback(IControlGainedChangedCallbacks callbacks)
	{
		m_ControlGainedChangedCallbackses.Remove(callbacks);
	}

	public void AddCharacterAfkCallback(ICharacterAfkCallbacks callbacks, float maxAfkTime)
	{
		m_CharacterAfkCallbackses.Add(callbacks);
		m_MaxAfkTime = maxAfkTime;
	}

	public void RemoveCharacterAfkCallback(ICharacterAfkCallbacks callbacks)
	{
		m_CharacterAfkCallbackses.Remove(callbacks);
	}

	private void Awake()
	{
		Debug.LogFormat("[GamerInfo] new gamerInfo {0} added", this);
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddNewGamer(this);
	}

	private void OnDestroy()
	{
		Debug.LogFormat("[GamerInfo] gamerInfo:{0} destroyed", this);
		m_IndexChangedCallbacks.Clear();
		m_TeamIndexChangedCallbacks.Clear();
		m_GamerNameChangedCallbacks.Clear();
		m_AiDifficultyChangedCallbacks.Clear();
		m_LocalIdChangedCallbacks.Clear();
		m_AiCtrlTypeChangedCallbacks.Clear();
		m_AfkTimeIntChangedCallbacks.Clear();
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveGamer(this);
		}
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.MarkCoverBlankSlotNeedUpdate();
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[gamerName:{0}", gamerName);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		stringBuilder.AppendFormat(", index:{0}", index);
		stringBuilder.AppendFormat(", clientId:{0}", accountId);
		stringBuilder.AppendFormat(", localId:{0}", localId);
		stringBuilder.AppendFormat(", indexInRoom:{0}", indexInRoom);
		stringBuilder.AppendFormat(", teamIndex:{0}", teamIndex);
		stringBuilder.AppendFormat(", isFirstPlayer:{0}", isFirstPlayer);
		return stringBuilder.ToString();
	}

	public void ResetAfkTime()
	{
		afkTime = 0f;
	}

	public void SetUpGamerInfo(string accountId, int localIndex, int roomIndex)
	{
		base.gameObject.name = gamerName + "GamerInfo";
		this.accountId = accountId;
		localId = localIndex;
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AssignIndexInRoomToGamerInfo(this, roomIndex);
	}
}
