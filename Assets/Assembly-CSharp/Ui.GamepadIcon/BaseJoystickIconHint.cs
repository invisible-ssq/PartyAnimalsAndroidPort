using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class BaseJoystickIconHint : GamepadIconHint
{
	public Image iconImage;

	private List<int> m_ActionIds = new List<int>(2);

	protected List<Image> m_IconImages = new List<Image>();

	protected Joystick m_Joystick;

	protected bool m_GetActionFromSystemPlayer = true;

	private bool m_IsSplitAxis;

	private List<ActionElementMap> m_CachedElementMaps = new List<ActionElementMap>();

	protected virtual void Start()
	{
		if (iconImage == null)
		{
			iconImage = GetComponent<Image>();
		}
		m_IconImages.Add(iconImage);
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			ChangeActionIds();
			m_Joystick = FindJoystickOnStart();
			ChangeIcon();
		}
	}

	protected virtual Joystick FindJoystickOnStart()
	{
		return null;
	}

	protected void ChangeActionIds()
	{
		m_ActionIds.Clear();
		if (actionName.Contains("#"))
		{
			string[] array = actionName.Split('#');
			if (array.Length == 2 && array[0] == array[1])
			{
				m_IsSplitAxis = true;
			}
			string[] array2 = array;
			foreach (string text in array2)
			{
				m_ActionIds.Add(ReInput.mapping.GetActionId(text));
			}
		}
		else
		{
			m_ActionIds.Add(ReInput.mapping.GetActionId(actionName));
		}
	}

	protected override void ChangeIcon()
	{
		if (m_Joystick == null || SingletonMonoBehaviour<GamepadManager>.singleton == null)
		{
			return;
		}
		ChangeActionIds();
		for (int num = m_IconImages.Count - 1; num >= m_ActionIds.Count; num--)
		{
			if (m_IconImages[num] != null)
			{
				Object.Destroy(m_IconImages[num].gameObject);
			}
			m_IconImages.RemoveAt(num);
		}
		for (int i = m_IconImages.Count; i < m_ActionIds.Count; i++)
		{
			GameObject gameObject = Object.Instantiate(iconImage.gameObject, iconImage.transform.parent);
			m_IconImages.Add(gameObject.GetComponent<Image>());
		}
		if (m_IsSplitAxis)
		{
			if (m_ActionIds.Count <= 0)
			{
				return;
			}
			int actionIdentifiers = SingletonMonoBehaviour<GamepadManager>.singleton.GetActionIdentifiers(ControllerType.Joystick, m_Joystick.id, m_ActionIds[0], m_GetActionFromSystemPlayer, m_CachedElementMaps);
			ActionElementMap actionElementMap = null;
			ActionElementMap actionElementMap2 = null;
			for (int j = 0; j < actionIdentifiers; j++)
			{
				if (m_CachedElementMaps[j].axisContribution == Pole.Positive && actionElementMap == null)
				{
					actionElementMap = m_CachedElementMaps[j];
				}
				else if (m_CachedElementMaps[j].axisContribution == Pole.Negative && actionElementMap2 == null)
				{
					actionElementMap2 = m_CachedElementMaps[j];
				}
			}
			for (int k = 0; k < m_IconImages.Count; k++)
			{
				if (k == 0 && actionElementMap != null)
				{
					SetIcon(m_IconImages[k], actionElementMap.elementIdentifierName);
				}
				else if (k > 0 && actionElementMap2 != null)
				{
					SetIcon(m_IconImages[k], actionElementMap2.elementIdentifierName);
				}
			}
			return;
		}
		for (int l = 0; l < m_IconImages.Count; l++)
		{
			ActionElementMap actionIdentifier = SingletonMonoBehaviour<GamepadManager>.singleton.GetActionIdentifier(ControllerType.Joystick, m_Joystick.id, m_ActionIds[l], m_GetActionFromSystemPlayer);
			if (actionIdentifier != null)
			{
				SetIcon(m_IconImages[l], actionIdentifier.elementIdentifierName);
			}
		}
	}

	private void SetIcon(Image image, string identifierName)
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && iconImage != null)
		{
			Sprite joystickIconSprite = SingletonMonoBehaviour<GamepadManager>.singleton.GetJoystickIconSprite(identifierName);
			if (joystickIconSprite == null)
			{
				image.enabled = false;
				return;
			}
			image.enabled = true;
			image.sprite = joystickIconSprite;
		}
	}
}
