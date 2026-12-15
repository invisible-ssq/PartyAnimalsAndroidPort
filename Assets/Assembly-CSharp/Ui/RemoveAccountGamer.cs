using Network;

namespace Ui;

public class RemoveAccountGamer : CharacterUiItemBase
{
	private WaitingCharacter m_WaitingCharacter;

	public WaitingCharacter waitingCharacter
	{
		get
		{
			return m_WaitingCharacter;
		}
		set
		{
			if (m_WaitingCharacter != value)
			{
				m_WaitingCharacter = value;
			}
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (BoltNetwork.isRunning)
		{
			EventSender.SendClientToServerEvent(ServerEventId.RemoveAllAccountGamer, waitingCharacter.accountId);
		}
	}
}
