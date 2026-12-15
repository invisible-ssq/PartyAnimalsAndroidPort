using UnityEngine;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class UiTextBasedHintDescriptionGetter : MonoBehaviour, GamepadIconHintSetting.IDescriptionGetter
{
	public string defaultDescription;

	public Text text;

	string GamepadIconHintSetting.IDescriptionGetter.GetDescription()
	{
		if (text == null)
		{
			return defaultDescription;
		}
		if (string.IsNullOrEmpty(text.text))
		{
			return defaultDescription;
		}
		return text.text;
	}
}
