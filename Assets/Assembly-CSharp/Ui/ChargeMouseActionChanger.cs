using Rewired;

namespace Ui;

public class ChargeMouseActionChanger : KeyboardMouseActionChanger
{
	public bool isLongPress;

	public override void ChangeGamepadIcons()
	{
		if (!(icon == null))
		{
			ActionElementMap actionElementMap = GetActionElementMap();
			icon.SetIcon((actionElementMap != null) ? actionElementMap.elementIdentifierName : string.Empty, isLongPress);
		}
	}
}
