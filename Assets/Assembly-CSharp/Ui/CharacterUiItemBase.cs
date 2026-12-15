namespace Ui;

public class CharacterUiItemBase : SbBehaviour
{
	public int indexInRoom { get; set; }

	public RoomMenu roomMenu { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		roomMenu.DestroyRoomMenu();
	}
}
