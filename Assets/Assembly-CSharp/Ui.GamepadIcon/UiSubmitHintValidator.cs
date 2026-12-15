using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class UiSubmitHintValidator : MonoBehaviour, GamepadIconHintSetting.IValidateChecker
{
	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
		{
			return false;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			return false;
		}
		Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
		if (component is DefaultSelectable || component is IgnoreUiEvents)
		{
			return false;
		}
		if (!component.IsInteractable())
		{
			return false;
		}
		if (component.GetComponent<PasswordInputField>() != null)
		{
			return false;
		}
		if (!UiHelperUtility.IsInteractableRecursively(component))
		{
			return false;
		}
		UiSubmitHintValidatorOnSelected component2 = currentSelectedGameObject.GetComponent<UiSubmitHintValidatorOnSelected>();
		if (component2 == null)
		{
			return true;
		}
		return component2.IsValid();
	}
}
