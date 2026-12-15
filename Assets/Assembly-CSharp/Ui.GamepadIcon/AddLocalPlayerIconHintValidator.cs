using UnityEngine;

namespace Ui.GamepadIcon;

public class AddLocalPlayerIconHintValidator : MonoBehaviour, GamepadIconHintSetting.IValidateChecker
{
	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton.controllerAssignType != GamepadManager.ControllerAssignType.Room)
		{
			return false;
		}
		if (!DefaultSelectable.IsPopupFromButtonSupported())
		{
			return false;
		}
		if (DefaultSelectable.GetCurrentAutoNavigate() != GetComponentInParent<NavigatePanel>())
		{
			return false;
		}
		return true;
	}
}
