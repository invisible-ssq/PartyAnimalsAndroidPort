using Network.Account;

public class UpdatePlayerStateTask
{
	private AccountInfo.State m_State;

	private bool m_IsProcessing = false;

	private bool m_HasNewState = false;

	public void Start(AccountInfo.State state)
	{
		if (m_IsProcessing)
		{
			if (m_State != state)
			{
				m_HasNewState = true;
			}
			m_State = state;
		}
		else
		{
			m_State = state;
			UpdateState();
		}
	}

	private void UpdateState()
	{
	}
}
