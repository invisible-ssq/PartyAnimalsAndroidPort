using System.Collections.Generic;
using Rewired;

namespace Ui;

public class KeyboardMouseActionChanger : GamepadActionChanger
{
	public ControllerType controllerType;

	public override void ChangeGamepadIcons()
	{
		if (!(icon == null))
		{
			ActionElementMap actionElementMap = GetActionElementMap();
			icon.SetIcon((actionElementMap == null) ? string.Empty : actionElementMap.elementIdentifierName, isLongPress: false);
		}
	}

	protected override ControllerMap GetCurrentControllerMap()
	{
		return m_Player.controllers.maps.GetFirstMapInCategory(controllerType, 0, m_CategoryId);
	}

	protected override void OnRightButtonClicked(bool isSelected)
	{
		if (!disableChange && m_InputMapper.status == InputMapper.Status.Idle)
		{
			ControllerMap currentControllerMap = GetCurrentControllerMap();
			ActionElementMap actionElementMap = GetActionElementMap();
			if (actionElementMap != null && currentControllerMap != null && currentControllerMap.DeleteElementMap(actionElementMap.id))
			{
				SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SaveTempMap(controllerType);
				ChangeGamepadIcons();
				m_OptionsControlRoot.CheckConflict();
			}
		}
	}

	protected ActionElementMap GetActionElementMap()
	{
		ControllerMap currentControllerMap = GetCurrentControllerMap();
		List<ActionElementMap> elementMaps = GetElementMaps(currentControllerMap);
		return (elementMaps.Count > 0) ? elementMaps[0] : null;
	}
}
