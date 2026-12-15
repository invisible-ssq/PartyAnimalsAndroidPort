using Rewired;
using UnityEngine;

namespace Ui.GamepadIcon;

public class GamepadTypeChangeGroup : MonoBehaviour, GamepadManager.IControllerChangedCallbacks
{
	public GameObject keyboardHintRoot;

	public GameObject joystickHintRoot;

	private ControllerType m_LastControllerType = ControllerType.Keyboard;

	private void Awake()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			m_LastControllerType = (SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick() ? ControllerType.Joystick : ControllerType.Keyboard);
		}
		ShowRoot();
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
		}
	}

	private void ShowRoot()
	{
		if (joystickHintRoot != null)
		{
			joystickHintRoot.SetActive(m_LastControllerType == ControllerType.Joystick);
		}
		if (keyboardHintRoot != null)
		{
			keyboardHintRoot.SetActive(m_LastControllerType != ControllerType.Joystick);
		}
	}

	void GamepadManager.IControllerChangedCallbacks.OnControllerChanged(Controller controller)
	{
		m_LastControllerType = ((controller.type == ControllerType.Joystick) ? ControllerType.Joystick : ControllerType.Keyboard);
		ShowRoot();
	}
}
