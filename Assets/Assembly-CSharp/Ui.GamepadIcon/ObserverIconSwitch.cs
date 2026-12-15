using Rewired;
using UnityEngine;

namespace Ui.GamepadIcon;

public class ObserverIconSwitch : MonoBehaviour, GamepadManager.IControllerChangedCallbacks
{
	public GameObject keyboardIcon;

	public GameObject joystickIcon;

	private bool m_IsStarted;

	private void Start()
	{
		m_IsStarted = true;
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
			bool flag = SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick();
			keyboardIcon.SetActive(!flag);
			joystickIcon.SetActive(flag);
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && m_IsStarted)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
		}
	}

	void GamepadManager.IControllerChangedCallbacks.OnControllerChanged(Controller controller)
	{
		if (controller != null)
		{
			if (controller.type == ControllerType.Keyboard || controller.type == ControllerType.Mouse)
			{
				keyboardIcon.SetActive(value: true);
				joystickIcon.SetActive(value: false);
			}
			else
			{
				keyboardIcon.SetActive(value: false);
				joystickIcon.SetActive(value: true);
			}
		}
	}
}
