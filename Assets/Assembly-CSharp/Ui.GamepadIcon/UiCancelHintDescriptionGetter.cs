using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui.GamepadIcon;

public class UiCancelHintDescriptionGetter : MonoBehaviour, GamepadIconHintSetting.IDescriptionGetter
{
	public string defaultDescription;

	string GamepadIconHintSetting.IDescriptionGetter.GetDescription()
	{
		if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
		{
			UiCancelHintDescriptionGetterOnSelected component = EventSystem.current.currentSelectedGameObject.GetComponent<UiCancelHintDescriptionGetterOnSelected>();
			if (component != null && component.IsValid() && !string.IsNullOrEmpty(component.description))
			{
				return component.description;
			}
		}
		BackEventListener currentListener = BackEventSystem.GetCurrentListener();
		if (currentListener == null)
		{
			return defaultDescription;
		}
		if (string.IsNullOrEmpty(currentListener.iconDescription))
		{
			return defaultDescription;
		}
		return currentListener.iconDescription;
	}
}
