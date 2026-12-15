using Bolt;
using Ui;

namespace Network;

public class NetworkInfoManagerNetworkEntity : BaseNetworkEntity<INetworkInfoManagerState>, IEventHandler<ClientEventId>
{
	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			BoltEntity component = GetComponent<BoltEntity>();
			ServerManager.singleton.RegisterService(component);
		}
		else if (BoltNetwork.isClient)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.ShowTips, this);
		}
	}

	private void Update()
	{
		if (!m_IsAttached)
		{
			return;
		}
		if (BoltNetwork.isServer)
		{
			base.state.networkType = (int)SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType;
			base.state.gameModeType = (int)SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType;
			base.state.ownerAccountId = SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId;
			base.state.currentMapIndex = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex;
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty != null)
			{
				base.state.id = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id;
				base.state.ip = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ip;
				base.state.port = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.port;
				base.state.pwdHash = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.pwdHash;
				base.state.roomName = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.roomName;
			}
		}
		else if (BoltNetwork.isClient)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapIndex = base.state.currentMapIndex;
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("networkType", OnNetworkTypeChanged);
			base.state.AddCallback("gameModeType", OnGameModeTypeChanged);
			base.state.AddCallback("id", OnIdChanged);
			base.state.AddCallback("ip", OnIpChanged);
			base.state.AddCallback("port", OnPortChanged);
			base.state.AddCallback("pwdHash", OnPwdHashChanged);
			base.state.AddCallback("ownerAccountId", OnOwnerAccountIdChanged);
			base.state.AddCallback("roomName", OnRoomNameChanged);
		}
	}

	private void OnDestroy()
	{
		if (BoltNetwork.isClient)
		{
			AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.ShowTips, this);
		}
	}

	private void OnNetworkTypeChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.networkType = (NetworkInfoManager.NetworkType)networkInfoManagerState.networkType;
	}

	private void OnGameModeTypeChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountSetGameModeType = (GlobalVariables.GameModeType)networkInfoManagerState.gameModeType;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType = (GlobalVariables.GameModeType)networkInfoManagerState.gameModeType;
	}

	private void OnIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id = networkInfoManagerState.id;
	}

	private void OnIpChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.ip = networkInfoManagerState.ip;
	}

	private void OnPortChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.port = networkInfoManagerState.port;
	}

	private void OnPwdHashChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.pwdHash = networkInfoManagerState.pwdHash;
	}

	private void OnOwnerAccountIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.ownerAccountId = networkInfoManagerState.ownerAccountId;
	}

	private void OnRoomNameChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkInfoManagerState networkInfoManagerState = (INetworkInfoManagerState)state;
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.roomName = networkInfoManagerState.roomName;
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId clientEventId, EventParamTemplate eventTemplate)
	{
		if (clientEventId == ClientEventId.ShowTips)
		{
			string stringParam = eventTemplate.GetStringParam(0);
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(stringParam);
		}
	}
}
