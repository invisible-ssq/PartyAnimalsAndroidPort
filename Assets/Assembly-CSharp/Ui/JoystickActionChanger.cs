using System.Collections.Generic;
using Rewired;

namespace Ui;

public class JoystickActionChanger : GamepadActionChanger
{
	private Controller m_CurrentJoystick;

	private bool m_IsJoystickIconChanged;

	protected override void Setup()
	{
		m_CurrentJoystick = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastActiveJoystick();
		base.Setup();
	}

	public override void ChangeGamepadIcons()
	{
		if (!(icon == null))
		{
			int controllerId = 0;
			if (m_CurrentJoystick != null)
			{
				controllerId = m_CurrentJoystick.id;
			}
			ControllerMap firstMapInCategory = m_Player.controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, controllerId, m_CategoryId);
			if (m_SpriteButton != null)
			{
				m_SpriteButton.TweenToDisabled(firstMapInCategory == null);
			}
			List<ActionElementMap> elementMaps = GetElementMaps(firstMapInCategory);
			icon.SetIcon((elementMaps.Count == 0) ? string.Empty : elementMaps[0].elementIdentifierName, isLongPress: false);
		}
	}

	protected override ControllerMap GetCurrentControllerMap()
	{
		int controllerId = 0;
		Joystick lastActiveJoystick = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastActiveJoystick();
		if (lastActiveJoystick != null)
		{
			controllerId = lastActiveJoystick.id;
		}
		return m_Player.controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, controllerId, m_CategoryId);
	}

	public override void OnControllerChanged(Controller controller)
	{
		if (controller.type == ControllerType.Joystick)
		{
			if (m_CurrentJoystick != controller)
			{
				m_CurrentJoystick = controller;
				ChangeGamepadIcons();
			}
			if (m_ControllerMap != null && m_ControllerMap.controller != controller && m_IsListening && m_InputMapper.status != 0)
			{
				m_ControllerMap = m_Player.controllers.maps.GetFirstMapInCategory(controller.type, controller.id, m_CategoryId);
				ListenInput();
			}
		}
	}

	protected override void OnRightButtonClicked(bool isSelected)
	{
		if (!disableChange && m_InputMapper.status == InputMapper.Status.Idle)
		{
			int controllerId = 0;
			if (m_CurrentJoystick != null)
			{
				controllerId = m_CurrentJoystick.id;
			}
			ControllerMap firstMapInCategory = m_Player.controllers.maps.GetFirstMapInCategory(ControllerType.Joystick, controllerId, m_CategoryId);
			List<ActionElementMap> elementMaps = GetElementMaps(firstMapInCategory);
			if (elementMaps.Count > 0 && firstMapInCategory.DeleteElementMap(elementMaps[0].id))
			{
				SingletonMonoBehaviour<GamepadManager>.singleton.dataStore.SaveTempMap(ControllerType.Joystick);
				ChangeGamepadIcons();
				m_OptionsControlRoot.CheckConflict();
			}
		}
	}
}
