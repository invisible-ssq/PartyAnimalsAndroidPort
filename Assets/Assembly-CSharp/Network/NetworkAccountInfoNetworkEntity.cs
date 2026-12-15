using Bolt;

namespace Network;

public class NetworkAccountInfoNetworkEntity : BaseNetworkEntity<INetworkAccountInfoState>
{
	private NetworkAccountInfo m_NetworkAccountInfo;

	protected override void Awake()
	{
		base.Awake();
		m_NetworkAccountInfo = GetComponent<NetworkAccountInfo>();
	}

	private void Update()
	{
		if (m_IsAttached && BoltNetwork.isServer)
		{
			base.state.accountId = m_NetworkAccountInfo.accountId;
			base.state.invitationToken = m_NetworkAccountInfo.invitationToken;
			for (int i = 0; i < 4; i++)
			{
				base.state.sessionId[i] = m_NetworkAccountInfo.sessionId[i];
			}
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
			base.state.AddCallback("accountId", OnAccountIdChanged);
			base.state.AddCallback("invitationToken", OnInvitationTokenChanged);
			base.state.AddCallback("sessionId[]", OnSessionIdChanged);
		}
	}

	private void OnAccountIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkAccountInfoState networkAccountInfoState = (INetworkAccountInfoState)state;
		m_NetworkAccountInfo.accountId = networkAccountInfoState.accountId;
	}

	private void OnInvitationTokenChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		INetworkAccountInfoState networkAccountInfoState = (INetworkAccountInfoState)state;
		m_NetworkAccountInfo.invitationToken = networkAccountInfoState.invitationToken;
	}

	private void OnSessionIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		int index = arrayIndices[0];
		INetworkAccountInfoState networkAccountInfoState = (INetworkAccountInfoState)state;
		m_NetworkAccountInfo.SetGamerSessionId(index, networkAccountInfoState.sessionId[index]);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.SetGamerSessionId(index, networkAccountInfoState.sessionId[index]);
	}
}
