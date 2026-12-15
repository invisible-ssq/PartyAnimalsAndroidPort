namespace Network;

public class LobbyDoorsRootNetworkEntity : BaseNetworkEntityWithoutState
{
	private LobbyDoorsRoot m_lobbyDoorsRoot;

	protected override void Awake()
	{
		base.Awake();
		m_lobbyDoorsRoot = GetComponent<LobbyDoorsRoot>();
		if (BoltNetwork.isServer && m_lobbyDoorsRoot != null)
		{
			m_lobbyDoorsRoot.isDisabled = true;
		}
	}
}
