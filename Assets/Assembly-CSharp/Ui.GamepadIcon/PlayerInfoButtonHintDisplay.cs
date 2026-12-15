using Rewired;
using UnityEngine;

namespace Ui.GamepadIcon;

public class PlayerInfoButtonHintDisplay : MonoBehaviour, GamepadManager.IControllerChangedCallbacks
{
	public GameObject hint;

	public MonoBehaviour validator;

	private GamepadIconHintSetting.IValidateChecker m_ValidationChecker;

	private ControllerType m_LastControllerType = ControllerType.Keyboard;

	private void Awake()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
		}
		m_ValidationChecker = validator as GamepadIconHintSetting.IValidateChecker;
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			m_LastControllerType = (SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick() ? ControllerType.Joystick : ControllerType.Keyboard);
		}
	}

	private void Update()
	{
		if (!(hint == null) && m_ValidationChecker != null)
		{
			hint.SetActive(m_LastControllerType == ControllerType.Joystick && (m_ValidationChecker.IsValid() || (SingletonMonoBehaviour<RootCanvas>.singleton != null && SingletonMonoBehaviour<RootCanvas>.singleton.IsAccountInfoOpened())));
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
		}
	}

	void GamepadManager.IControllerChangedCallbacks.OnControllerChanged(Controller controller)
	{
		ControllerType lastControllerType = ((controller.type == ControllerType.Joystick) ? ControllerType.Joystick : ControllerType.Keyboard);
		m_LastControllerType = lastControllerType;
	}
}
