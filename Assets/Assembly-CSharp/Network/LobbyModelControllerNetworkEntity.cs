namespace Network;

public class LobbyModelControllerNetworkEntity : BaseNetworkEntityWithoutState
{
	private LobbyModelController m_lobbyModelController;

	protected override void Awake()
	{
		base.Awake();
		m_lobbyModelController = GetComponent<LobbyModelController>();
		if (BoltNetwork.isServer && m_lobbyModelController != null)
		{
			m_lobbyModelController.isDisabled = true;
		}
	}
}
