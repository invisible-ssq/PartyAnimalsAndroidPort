using System;
using System.Collections.Generic;
using Rewired;
using UnityEngine;

namespace Ui.GamepadIcon;

public class GamepadIconHintRoot : MonoBehaviour, GamepadManager.IControllerChangedCallbacks, GamepadIconHintManager.IActionNamesChangedCallbacks, GamepadIconHintManager.IDisplayRemappingHintCallbacks, GamepadManager.IUiControllerAddedCallbacks
{
	public GameObject needHideItemRoot;

	public GameObject[] needShowItems;

	public GameObject itemParent;

	public GameObject iconPrefab;

	public GameObject remappingHint;

	public bool alwaysShowParent;

	private ControllerType m_LastControllerType = ControllerType.Keyboard;

	private List<JoystickIconHint> m_JoystickIcons = new List<JoystickIconHint>();

	private InGameFooterSlideOutAnimation m_FooterAnimation;

	private void Awake()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
			SingletonMonoBehaviour<GamepadManager>.singleton.AddUiControllerAddedCallbacks(this);
		}
		AutoCreateSingleton<GamepadIconHintManager>.singleton.AddActionNamesChangedCallbacks(this);
		AutoCreateSingleton<GamepadIconHintManager>.singleton.AddDisplayRemappingHintCallbacks(this);
		m_FooterAnimation = GetComponentInParent<InGameFooterSlideOutAnimation>();
		if (m_FooterAnimation == null)
		{
			AutoCreateSingleton<GamepadIconHintManager>.singleton.IncFooterCount();
			return;
		}
		InGameFooterSlideOutAnimation footerAnimation = m_FooterAnimation;
		footerAnimation.onSlideIn = (Action)Delegate.Combine(footerAnimation.onSlideIn, (Action)delegate
		{
			AutoCreateSingleton<GamepadIconHintManager>.singleton.IncFooterCount();
		});
		InGameFooterSlideOutAnimation footerAnimation2 = m_FooterAnimation;
		footerAnimation2.onSlideOut = (Action)Delegate.Combine(footerAnimation2.onSlideOut, (Action)delegate
		{
			AutoCreateSingleton<GamepadIconHintManager>.singleton.DecFooterCount();
		});
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			m_LastControllerType = (SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick() ? ControllerType.Joystick : ControllerType.Keyboard);
		}
		ShowRoot();
		SetupIcons();
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveUiControllerAddedCallbacks(this);
		}
		AutoCreateSingleton<GamepadIconHintManager>.singleton.RemoveActionNamesChangedCallbacks(this);
		AutoCreateSingleton<GamepadIconHintManager>.singleton.RemoveDisplayRemappingHintCallbacks(this);
		if (m_FooterAnimation == null || m_FooterAnimation.isInSlideIn)
		{
			AutoCreateSingleton<GamepadIconHintManager>.singleton.DecFooterCount();
		}
	}

	private void SetupIcons()
	{
		List<GamepadIconDesc> iconDescs = AutoCreateSingleton<GamepadIconHintManager>.singleton.GetIconDescs();
		for (int num = m_JoystickIcons.Count - 1; num >= iconDescs.Count; num--)
		{
			UnityEngine.Object.Destroy(m_JoystickIcons[num].gameObject);
			m_JoystickIcons.RemoveAt(num);
		}
		if (iconPrefab != null && itemParent != null)
		{
			for (int i = m_JoystickIcons.Count; i < iconDescs.Count; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(iconPrefab, itemParent.transform);
				m_JoystickIcons.Add(gameObject.GetComponentInChildren<JoystickIconHint>());
			}
		}
		for (int j = 0; j < iconDescs.Count; j++)
		{
			if (j < m_JoystickIcons.Count && m_JoystickIcons[j] != null)
			{
				m_JoystickIcons[j].Setup(iconDescs[j]);
			}
		}
	}

	private void ShowRoot()
	{
		if (itemParent != null)
		{
			if (alwaysShowParent)
			{
				itemParent.SetActive(value: true);
			}
			else
			{
				itemParent.SetActive(m_LastControllerType == ControllerType.Joystick);
			}
		}
		GameObject[] array = needShowItems;
		foreach (GameObject gameObject in array)
		{
			gameObject.SetActive(m_LastControllerType == ControllerType.Joystick);
		}
		if (needHideItemRoot != null)
		{
			needHideItemRoot.SetActive(m_LastControllerType != ControllerType.Joystick);
		}
	}

	public int GetHintCount()
	{
		return m_JoystickIcons.Count;
	}

	void GamepadManager.IControllerChangedCallbacks.OnControllerChanged(Controller controller)
	{
		ControllerType controllerType = ((controller.type == ControllerType.Joystick) ? ControllerType.Joystick : ControllerType.Keyboard);
		if (m_LastControllerType != controllerType)
		{
			m_LastControllerType = controllerType;
			if (SingletonMonoBehaviour<GamepadManager>.singleton.IsUiController(controller))
			{
				ShowRoot();
			}
		}
	}

	void GamepadIconHintManager.IActionNamesChangedCallbacks.OnActionNamesChanged()
	{
		SetupIcons();
	}

	void GamepadIconHintManager.IDisplayRemappingHintCallbacks.OnDisplayRemappingHint(bool show)
	{
		if (!(remappingHint != null))
		{
			return;
		}
		remappingHint.SetActive(show);
		if (needHideItemRoot != null)
		{
			if (show)
			{
				needHideItemRoot.SetActive(value: false);
			}
			else if (m_LastControllerType != ControllerType.Joystick)
			{
				needHideItemRoot.SetActive(value: true);
			}
		}
	}

	void GamepadManager.IUiControllerAddedCallbacks.OnUiControllerAdded(Controller controller)
	{
		if (m_LastControllerType == controller.type)
		{
			ShowRoot();
		}
	}
}
