using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class UiCancelHintValidator : MonoBehaviour, GamepadIconHintSetting.IValidateChecker
{
	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
		{
			Selectable component = EventSystem.current.currentSelectedGameObject.GetComponent<Selectable>();
			if (component is IgnoreUiEvents)
			{
				return false;
			}
		}
		BackEventListener currentListener = BackEventSystem.GetCurrentListener();
		if (currentListener == null)
		{
			return false;
		}
		if (BackEventSystem.GetEventCount() > 1)
		{
			return currentListener.showHint;
		}
		if (currentListener.targetSelectable == null)
		{
			return true;
		}
		return UiHelperUtility.IsInteractableRecursively(currentListener.targetSelectable);
	}
}
