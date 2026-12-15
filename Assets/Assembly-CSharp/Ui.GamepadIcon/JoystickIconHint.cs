using System.Collections.Generic;
using Rewired;

namespace Ui.GamepadIcon;

public class JoystickIconHint : BaseJoystickIconHint, GamepadManager.IJoystickChangedCallbacks
{
	public enum JoystickIconName
	{
		Dynamic,
		A,
		B,
		X,
		Y,
		L,
		R,
		Select,
		Start
	}

	public JoystickIconName iconName;

	private bool m_IsStarted;

	private static Dictionary<JoystickIconName, string> s_IconNameToActionName;

	private static bool s_IsMapInitialized;

	private static void InitializeIconNameMap()
	{
		if (!s_IsMapInitialized)
		{
			s_IconNameToActionName = new Dictionary<JoystickIconName, string>
			{
				{
					JoystickIconName.A,
					"UISubmit"
				},
				{
					JoystickIconName.B,
					"UICancel"
				},
				{
					JoystickIconName.X,
					"UIButtonX"
				},
				{
					JoystickIconName.Y,
					"UIButtonY"
				},
				{
					JoystickIconName.L,
					"UIPrev"
				},
				{
					JoystickIconName.R,
					"UINext"
				},
				{
					JoystickIconName.Select,
					"UIButtonSelect"
				},
				{
					JoystickIconName.Start,
					"UIButtonStart"
				}
			};
			s_IsMapInitialized = true;
		}
	}

	private void Awake()
	{
		InitializeIconNameMap();
		if (iconName != 0)
		{
			actionName = s_IconNameToActionName[iconName];
		}
	}

	protected override void Start()
	{
		base.Start();
		m_IsStarted = true;
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddJoystickChangedCallbacks(this);
		}
	}

	protected override Joystick FindJoystickOnStart()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			return SingletonMonoBehaviour<GamepadManager>.singleton.GetLastActiveJoystick();
		}
		return null;
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && m_IsStarted)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveJoystickChangedCallbacks(this);
		}
	}

	void GamepadManager.IJoystickChangedCallbacks.OnJoystickChanged(Joystick joystick, bool isUiController)
	{
		if (m_Joystick != joystick && isUiController)
		{
			m_Joystick = joystick;
			ChangeIcon();
		}
	}
}
