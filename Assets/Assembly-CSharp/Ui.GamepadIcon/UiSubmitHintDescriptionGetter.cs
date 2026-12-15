using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class UiSubmitHintDescriptionGetter : MonoBehaviour, GamepadIconHintSetting.IDescriptionGetter
{
	public string defaultDescription;

	string GamepadIconHintSetting.IDescriptionGetter.GetDescription()
	{
		if (!base.isActiveAndEnabled)
		{
			return defaultDescription;
		}
		if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
		{
			return defaultDescription;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject.GetComponent<Selectable>() is DefaultSelectable)
		{
			return defaultDescription;
		}
		UiSubmitIconDescription component = currentSelectedGameObject.GetComponent<UiSubmitIconDescription>();
		if (component == null)
		{
			return defaultDescription;
		}
		return component.description;
	}
}
