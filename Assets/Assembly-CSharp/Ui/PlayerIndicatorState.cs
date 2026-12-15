namespace Ui;

public struct PlayerIndicatorState
{
	private enum PlayerIndicatorType
	{
		None = 0,
		Player1 = 1,
		Player2 = 2,
		Player3 = 4,
		Player4 = 8
	}

	private PlayerIndicatorType m_PlayerIndicatorMask;

	public bool this[int playerIndicator]
	{
		get
		{
			return GetPlayerIndicatorState(playerIndicator);
		}
		set
		{
			SetPlayerIndicatorState(playerIndicator, value);
		}
	}

	public void ResetPlayerIndicator()
	{
		m_PlayerIndicatorMask = PlayerIndicatorType.None;
	}

	private bool GetPlayerIndicatorState(int playerIndicator)
	{
		return ((uint)m_PlayerIndicatorMask & (uint)playerIndicator) == (uint)playerIndicator;
	}

	private void SetPlayerIndicatorState(int playerIndicator, bool isShow)
	{
		if (isShow)
		{
			m_PlayerIndicatorMask |= (PlayerIndicatorType)playerIndicator;
		}
		else
		{
			m_PlayerIndicatorMask &= (PlayerIndicatorType)(~playerIndicator);
		}
	}

	public bool isAnyPlayerIndicatorShow()
	{
		return m_PlayerIndicatorMask != PlayerIndicatorType.None;
	}

	public override string ToString()
	{
		return m_PlayerIndicatorMask.ToString();
	}
}
