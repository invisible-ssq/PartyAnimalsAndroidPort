namespace Network;

public class AccountInfoInGameNetworkEntity : BaseNetworkEntity<IAccountInfoInGameState>
{
	private AccountInfoInGame m_AccountInfoInGame;

	protected override void Awake()
	{
		base.Awake();
		m_AccountInfoInGame = GetComponent<AccountInfoInGame>();
	}

	private void Update()
	{
		if (m_IsAttached)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
			{
				base.state.accountId = m_AccountInfoInGame.accountId;
				base.state.skinSource = (int)m_AccountInfoInGame.skinSource;
			}
			else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				m_AccountInfoInGame.accountId = base.state.accountId;
				m_AccountInfoInGame.skinSource = (AccountInfoInGame.SkinSourceType)base.state.skinSource;
			}
		}
	}
}
