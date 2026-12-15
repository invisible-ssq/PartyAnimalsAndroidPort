using Bolt;

namespace Network;

public class MigrateServerInfoNetworkEntity : BaseNetworkEntity<IMigrateServerInfoState>
{
	private MigrateServerInfo m_MigrateServerInfo;

	protected override void Awake()
	{
		base.Awake();
		m_MigrateServerInfo = GetComponent<MigrateServerInfo>();
	}

	private void Update()
	{
		if (m_IsAttached && BoltNetwork.isServer)
		{
			base.state.id = m_MigrateServerInfo.id;
			base.state.ip = m_MigrateServerInfo.ip;
			base.state.port = m_MigrateServerInfo.port;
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
			base.state.AddCallback("id", OnIdChanged);
			base.state.AddCallback("ip", OnIpChanged);
			base.state.AddCallback("port", OnPortChanged);
		}
	}

	private void OnIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IMigrateServerInfoState migrateServerInfoState = (IMigrateServerInfoState)state;
		m_MigrateServerInfo.id = migrateServerInfoState.id;
	}

	private void OnIpChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IMigrateServerInfoState migrateServerInfoState = (IMigrateServerInfoState)state;
		m_MigrateServerInfo.ip = migrateServerInfoState.ip;
	}

	private void OnPortChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IMigrateServerInfoState migrateServerInfoState = (IMigrateServerInfoState)state;
		m_MigrateServerInfo.port = migrateServerInfoState.port;
	}
}
