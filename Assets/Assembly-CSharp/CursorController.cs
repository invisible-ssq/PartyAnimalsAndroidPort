using Ui;
using UnityEngine;

public class CursorController
{
	private enum HideReason
	{
		Unknown,
		Joystick,
		InGame,
		OverTime
	}

	private Vector2 m_LastCursorPosition;

	private float m_LastMoveTime = 0f;

	private const float m_MaxSecondsShowCursor = 10f;

	private HideReason m_CurrentHideReason = HideReason.Unknown;

	private bool m_ShowCursor = true;

	private HideReason currentHideReason
	{
		get
		{
			return m_CurrentHideReason;
		}
		set
		{
			if (m_CurrentHideReason != value)
			{
				m_CurrentHideReason = value;
				Debug.LogFormat("[CursorController] new currentHideReason:{0}", m_CurrentHideReason);
			}
		}
	}

	private bool showCursor
	{
		get
		{
			return m_ShowCursor;
		}
		set
		{
			if (m_ShowCursor != value)
			{
				m_ShowCursor = value;
				Debug.LogFormat("[CursorController] new showCursor:{0}", m_ShowCursor);
			}
		}
	}

	public void UpdateLogic()
	{
		if (SingletonMonoBehaviour<HotkeyManager>.singleton != null && SingletonMonoBehaviour<HotkeyManager>.singleton.hotkeyEnabled)
		{
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
			return;
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick())
		{
			showCursor = false;
			currentHideReason = HideReason.Joystick;
			Cursor.visible = false;
			return;
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<RootCanvas>.singleton != null && SingletonMonoBehaviour<RootCanvas>.singleton.currentWindowListCount == 0)
		{
			showCursor = false;
			currentHideReason = HideReason.InGame;
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.Locked;
			return;
		}
		Vector2 vector = KMInput.mousePosition;
		if (m_LastCursorPosition != vector)
		{
			m_LastMoveTime = Time.time;
		}
		m_LastCursorPosition = vector;
		if (Time.time - m_LastMoveTime > 10f)
		{
			showCursor = false;
			currentHideReason = HideReason.OverTime;
			Cursor.visible = false;
		}
		else
		{
			showCursor = true;
			Cursor.visible = true;
			Cursor.lockState = CursorLockMode.None;
		}
	}
}
