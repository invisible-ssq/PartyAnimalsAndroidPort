using I2.Loc;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class KeyboardButtonIcon : GamepadIcon
{
	public Text buttonName;

	public override void SetIcon(string identifier, bool isLongPress)
	{
		identifierName = identifier;
		if (buttonName != null)
		{
			string text = KeyboardIdentifierConverter.Convert(identifier);
			if (LocalizationManager.TryGetTranslation("Options/" + text, out var Translation))
			{
				buttonName.text = Translation;
			}
			else
			{
				buttonName.text = text;
			}
		}
	}
}
