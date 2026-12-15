using Rewired;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class LobbyJoystickIconHint : BaseJoystickIconHint
{
	public Image[] iconImages;

	protected override void Start()
	{
		if (iconImages != null && iconImages.Length != 0)
		{
			m_IconImages.AddRange(iconImages);
		}
		else
		{
			m_IconImages.Add(iconImage);
		}
		m_GetActionFromSystemPlayer = false;
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			ChangeActionIds();
			m_Joystick = FindJoystickOnStart();
			ChangeIcon();
		}
	}

	protected override Joystick FindJoystickOnStart()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			Joystick lastActiveJoystick = SingletonMonoBehaviour<GamepadManager>.singleton.GetLastActiveJoystick();
			if (lastActiveJoystick != null)
			{
				return lastActiveJoystick;
			}
			return SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstUsingJoystick();
		}
		return null;
	}
}
