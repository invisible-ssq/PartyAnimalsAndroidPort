using Bolt;
using NeoAi;
using Network;
using Recreate.Scripts.Network.OrchestratorAgent;
using UnityEngine;

public class GamerInfoNetworkEntity : BaseNetworkEntity<IGamerInfoState>, GamerInfo.IIndexInRoomChangedCallback, GamerInfo.IIndexChangedCallback, GamerInfo.ITeamIndexChangedCallback, GamerInfo.IGamerNameChangedCallback, GamerInfo.ILocalIdChangedCallback, GamerInfo.IAccountIdChangedCallback, GamerInfo.ILocalIndexChangedCallback, GamerInfo.IAiCtrlTypeChangedCallback, GamerInfo.IAfkTimeIntChangedCallback, GamerInfo.IAiDifficultyChangedCallback
{
	private GamerInfo m_GamerInfo;

	private HeoGamer m_HeoGamer;

	public HeoGamer heoGamer
	{
		get
		{
			return m_HeoGamer;
		}
		set
		{
			if (m_HeoGamer != value)
			{
				m_HeoGamer = value;
				if (m_HeoGamer != null)
				{
					m_HeoGamer.roomIndex = m_GamerInfo.indexInRoom;
					m_HeoGamer.teamIndex = m_GamerInfo.teamIndex;
					m_HeoGamer.gamerName = m_GamerInfo.gamerName;
				}
			}
		}
	}

	private void OnDisable()
	{
		UnregisterCallbacks();
	}

	private void OnDestroy()
	{
		if (m_GamerInfo != null)
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveSelfGamerInfo(m_GamerInfo);
			}
			m_GamerInfo.RemoveIndexInRoomChangedCallback(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		m_GamerInfo = GetComponent<GamerInfo>();
		m_GamerInfo.AddIndexInRoomChangedCallback(this);
		m_GamerInfo.AddTeamIndexChangedCallback(this);
		m_GamerInfo.AddGamerNameChangedCallback(this);
		m_GamerInfo.AddLocalIdChangedCallback(this);
		if (BoltNetwork.isClient)
		{
			base.state.AddCallback("index", OnIndexChangedC);
			base.state.AddCallback("teamIndex", OnTeamIndexChangedC);
			base.state.AddCallback("gamerName", OnGamerNameChangedC);
			base.state.AddCallback("localId", OnLocalIdChangedC);
			base.state.AddCallback("clientId", OnClientIdChangedC);
			base.state.AddCallback("aiCtrlType", OnAiCtrlTypeChangedC);
			base.state.AddCallback("afkTimeInt", OnAfkTimeIntChangedC);
			base.state.AddCallback("indexInRoom", OnIndexInRoomChangedC);
			base.state.AddCallback("isFirstPlayer", OnIsFirstPlayerChangedC);
			base.state.AddCallback("aiDifficulty", OnAiDifficultyChangedC);
			base.state.AddCallback("localIndex", OnLocalIndexChangedC);
		}
		else if (BoltNetwork.isServer)
		{
			base.state.index = m_GamerInfo.index;
			base.state.teamIndex = m_GamerInfo.teamIndex;
			base.state.gamerName = m_GamerInfo.gamerName;
			base.state.localId = m_GamerInfo.localId;
			base.state.clientId = m_GamerInfo.accountId;
			base.state.localIndex = m_GamerInfo.localIndex;
			base.state.aiCtrlType = (int)m_GamerInfo.aiCtrlType;
			base.state.afkTimeInt = m_GamerInfo.afkTimeInt;
			base.state.indexInRoom = m_GamerInfo.indexInRoom;
			base.state.aiDifficulty = (int)m_GamerInfo.aiDifficulty;
			base.state.isFirstPlayer = m_GamerInfo.localId == 0;
			m_GamerInfo.AddIndexChangedCallback(this);
			m_GamerInfo.AddAccountIdChangedCallback(this);
			m_GamerInfo.AddLocalIndexChangedCallback(this);
			m_GamerInfo.AddAiCtrlTypeChangedCallback(this);
			m_GamerInfo.AddAfkTimeIntChangedCallback(this);
			m_GamerInfo.AddAiDifficultyChangedCallback(this);
		}
	}

	public override void Detached()
	{
		base.Detached();
		UnregisterCallbacks();
	}

	public override void ControlGained()
	{
		base.ControlGained();
		SingletonMonoBehaviour<GamerInfoManager>.singleton.AddSelfGamerInfo(m_GamerInfo);
		SingletonMonoBehaviour<GamepadManager>.singleton.OnGamerControllerGained(m_GamerInfo);
		m_GamerInfo.controlGained = true;
		if (m_GamerInfo.aiCtrlType == AiMainFacade.AiCtrlType.Ctrl)
		{
			m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedCtrl;
		}
	}

	public override void ControlLost()
	{
		base.ControlLost();
		SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveSelfGamerInfo(m_GamerInfo);
		SingletonMonoBehaviour<GamepadManager>.singleton.OnPlayerControllerLost(m_GamerInfo.localId);
		m_GamerInfo.controlGained = false;
		if (m_GamerInfo.aiCtrlType == AiMainFacade.AiCtrlType.HostedCtrl)
		{
			m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.Ctrl;
		}
	}

	private void OnIndexChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.index = gamerInfoState.index;
	}

	private void OnTeamIndexChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.teamIndex = gamerInfoState.teamIndex;
	}

	private void OnAiCtrlTypeChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		switch ((AiMainFacade.AiCtrlType)gamerInfoState.aiCtrlType)
		{
		case AiMainFacade.AiCtrlType.Ctrl:
			if (m_GamerInfo.controlGained)
			{
				m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.HostedCtrl;
			}
			else
			{
				m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.Ctrl;
			}
			break;
		case AiMainFacade.AiCtrlType.HostedAi:
			m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.Ai;
			break;
		case AiMainFacade.AiCtrlType.Unknown:
			m_GamerInfo.aiCtrlType = AiMainFacade.AiCtrlType.Unknown;
			break;
		}
	}

	private void OnGamerNameChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.gamerName = gamerInfoState.gamerName;
	}

	private void OnLocalIdChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.localId = gamerInfoState.localId;
		if (base.entity.hasControl)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.OnGamerLocalIdChanged(m_GamerInfo);
		}
	}

	private void OnClientIdChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.accountId = gamerInfoState.clientId;
	}

	private void OnAfkTimeIntChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.afkTimeInt = gamerInfoState.afkTimeInt;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SetAfkTimeInt(m_GamerInfo.localId, m_GamerInfo.afkTimeInt);
	}

	private void OnIndexInRoomChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.indexInRoomC = gamerInfoState.indexInRoom;
	}

	private void OnIsFirstPlayerChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.isFirstPlayer = gamerInfoState.isFirstPlayer;
	}

	private void OnAiDifficultyChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.aiDifficulty = (GlobalVariables.AiDifficulty)gamerInfoState.aiDifficulty;
	}

	private void OnLocalIndexChangedC(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IGamerInfoState gamerInfoState = (IGamerInfoState)state;
		m_GamerInfo.localIndex = gamerInfoState.localIndex;
	}

	public void SetHeoGamerTeamIndex()
	{
		if (BoltNetwork.isServer)
		{
			HeoGamer gamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(m_GamerInfo.accountId, m_GamerInfo.sessionId);
			if (gamer != null)
			{
				gamer.teamIndex = m_GamerInfo.teamIndex;
				return;
			}
			Debug.LogErrorFormat("[GamerInfoNetworkEntity] SetHeoGamerTeamIndex, heoGamer does not exist, accountId:{0}, sessionId:{1}", m_GamerInfo.accountId, m_GamerInfo.sessionId);
		}
	}

	private void FindCorrespondingHeoGamer()
	{
		if (BoltNetwork.isServer)
		{
			heoGamer = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.GetGamer(m_GamerInfo.accountId, m_GamerInfo.localId);
		}
	}

	private void UnregisterCallbacks()
	{
		if (m_GamerInfo != null)
		{
			m_GamerInfo.RemoveIndexInRoomChangedCallback(this);
			m_GamerInfo.RemoveIndexChangedCallback(this);
			m_GamerInfo.RemoveTeamIndexChangedCallback(this);
			m_GamerInfo.RemoveGamerNameChangedCallback(this);
			m_GamerInfo.RemoveLocalIdChangedCallback(this);
			m_GamerInfo.RemoveAccountIdChangedCallback(this);
			m_GamerInfo.RemoveLocalIndexChangedCallback(this);
			m_GamerInfo.RemoveAiCtrlTypeChangedCallback(this);
			m_GamerInfo.RemoveAfkTimeIntChangedCallback(this);
			m_GamerInfo.RemoveAiDifficultyChangedCallback(this);
		}
	}

	void GamerInfo.IIndexInRoomChangedCallback.OnIndexInRoomChanged(GamerInfo gamerInfo)
	{
		if (heoGamer != null)
		{
			heoGamer.roomIndex = gamerInfo.indexInRoom;
		}
		if (BoltNetwork.isServer)
		{
			base.state.indexInRoom = gamerInfo.indexInRoom;
		}
	}

	void GamerInfo.IIndexChangedCallback.OnIndexChanged(GamerInfo gamerInfo)
	{
		base.state.index = gamerInfo.index;
	}

	void GamerInfo.ITeamIndexChangedCallback.OnTeamIndexChanged(GamerInfo gamerInfo)
	{
		if (heoGamer != null)
		{
			heoGamer.teamIndex = gamerInfo.teamIndex;
		}
		if (BoltNetwork.isServer)
		{
			base.state.teamIndex = gamerInfo.teamIndex;
		}
	}

	void GamerInfo.IGamerNameChangedCallback.OnGamerNameChanged(GamerInfo gamerInfo)
	{
		if (heoGamer != null)
		{
			heoGamer.gamerName = gamerInfo.gamerName;
		}
		if (BoltNetwork.isServer && m_IsAttached)
		{
			base.state.gamerName = gamerInfo.gamerName;
		}
	}

	void GamerInfo.ILocalIdChangedCallback.OnLocalIdChanged(GamerInfo gamerInfo)
	{
		FindCorrespondingHeoGamer();
		if (BoltNetwork.isServer)
		{
			base.state.localId = gamerInfo.localId;
			base.state.isFirstPlayer = gamerInfo.localId == 0;
		}
	}

	void GamerInfo.IAccountIdChangedCallback.OnAccountIdAssigned(GamerInfo gamerInfo)
	{
		base.state.clientId = gamerInfo.accountId;
	}

	void GamerInfo.ILocalIndexChangedCallback.OnLocalIndexChanged(GamerInfo gamerInfo)
	{
		base.state.localIndex = gamerInfo.localIndex;
	}

	void GamerInfo.IAiCtrlTypeChangedCallback.OnAiCtrlTypeChanged(GamerInfo gamerInfo)
	{
		base.state.aiCtrlType = (int)gamerInfo.aiCtrlType;
	}

	void GamerInfo.IAfkTimeIntChangedCallback.OnAfkTimeIntChanged(GamerInfo gamerInfo)
	{
		base.state.afkTimeInt = gamerInfo.afkTimeInt;
	}

	void GamerInfo.IAiDifficultyChangedCallback.OnAiDifficultyChanged(GamerInfo gamerInfo)
	{
		base.state.aiDifficulty = (int)gamerInfo.aiDifficulty;
	}
}
