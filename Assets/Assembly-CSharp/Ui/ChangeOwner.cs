using Network;

namespace Ui;

public class ChangeOwner : CharacterUiItemBase
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		EventSender.SendClientToServerEvent(ServerEventId.ChangeOwner, base.indexInRoom.ToString());
	}
}
