namespace Ui;

public class MoveGamerStarter : CharacterUiItemBase
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		base.roomMenu.MarkGamerForMove(isSelected);
	}
}
