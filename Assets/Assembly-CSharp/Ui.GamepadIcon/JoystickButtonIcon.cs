using UnityEngine;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class JoystickButtonIcon : GamepadIcon
{
	public Image iconImage;

	private AspectRatioFitter m_AspectRatioFitter;

	private void Awake()
	{
		m_AspectRatioFitter = GetComponent<AspectRatioFitter>();
	}

	public override void SetIcon(string identifier, bool isLongPress)
	{
		identifierName = identifier;
		if (!string.IsNullOrEmpty(identifier))
		{
			identifierName += "_js";
		}
		if (!(SingletonMonoBehaviour<GamepadManager>.singleton != null) || !(iconImage != null))
		{
			return;
		}
		Sprite joystickIconSprite = SingletonMonoBehaviour<GamepadManager>.singleton.GetJoystickIconSprite(identifier);
		if (joystickIconSprite == null)
		{
			iconImage.enabled = false;
			if (m_AspectRatioFitter != null)
			{
				m_AspectRatioFitter.aspectRatio = 1f;
			}
			return;
		}
		iconImage.enabled = true;
		iconImage.sprite = joystickIconSprite;
		if (m_AspectRatioFitter != null)
		{
			m_AspectRatioFitter.aspectRatio = (float)joystickIconSprite.texture.width / (float)joystickIconSprite.texture.height;
		}
	}
}
