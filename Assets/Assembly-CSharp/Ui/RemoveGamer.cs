using Network;
using UnityEngine;

namespace Ui;

public class RemoveGamer : CharacterUiItemBase
{
	private WaitingCharacter m_WaitingCharacter;

	public WaitingCharacter waitingCharacter
	{
		set
		{
			if (m_WaitingCharacter != value)
			{
				m_WaitingCharacter = value;
				if (m_WaitingCharacter.gamerInfo != null && m_WaitingCharacter.accountId != "AiClientId")
				{
					Disable(m_WaitingCharacter.gamerInfo.isFirstPlayer);
				}
			}
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (m_WaitingCharacter == null || m_WaitingCharacter.index <= 0)
		{
			Debug.LogError("Selected gamer is null or not sync");
		}
		else
		{
			EventSender.SendClientToServerEvent(ServerEventId.RemoveGamer, m_WaitingCharacter.index.ToString());
		}
	}
}
