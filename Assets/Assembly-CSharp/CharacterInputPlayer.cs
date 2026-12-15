using System.Collections.Generic;
using System.Linq;
using Character;
using Rewired;
using UnityEngine;

public class CharacterInputPlayer
{
	private class InGameActionState
	{
		public bool state;

		public bool stateConsumedInFixedUpdate;
	}

	private class MouseAction
	{
		private readonly MainController m_MainController;

		private float m_PressStartTime;

		private bool m_IsLastFrameButtonPressed;

		private int m_PunchSendTimes;

		private const int kInitPunchTimes = 3;

		public MouseAction(MainController mainController)
		{
			m_MainController = mainController;
			m_PressStartTime = float.MaxValue;
		}

		public void ConvertInputData(MainController.InputData inputData)
		{
			bool mouseAction = inputData.mouseAction;
			if (!m_IsLastFrameButtonPressed && mouseAction)
			{
				m_PressStartTime = Time.unscaledTime;
			}
			if (m_PunchSendTimes > 0)
			{
				m_PunchSendTimes--;
			}
			if (m_IsLastFrameButtonPressed && !mouseAction)
			{
				float num = Time.unscaledTime - m_PressStartTime;
				if (num > 0f && num < 0.2f)
				{
					if (m_PunchSendTimes > 0)
					{
						m_PunchSendTimes++;
					}
					else
					{
						m_PunchSendTimes = 3;
					}
				}
			}
			if (!mouseAction)
			{
				m_PressStartTime = float.MaxValue;
			}
			m_IsLastFrameButtonPressed = mouseAction;
			inputData.punch = GetInputPunch(inputData);
			inputData.grab = GetInputGrab(inputData);
			inputData.kick = GetInputKick(inputData);
		}

		private bool GetInputGrab(MainController.InputData inputData)
		{
			if (inputData.grab)
			{
				return true;
			}
			return Time.unscaledTime - m_PressStartTime > 0.2f;
		}

		private bool GetInputPunch(MainController.InputData inputData)
		{
			if (inputData.punch)
			{
				return true;
			}
			if (Time.unscaledTime - m_PressStartTime > 0.2f && CheckGrabState(inputData) && inputData.kick)
			{
				return true;
			}
			return m_PunchSendTimes > 0;
		}

		private bool CheckGrabState(MainController.InputData inputData)
		{
			if (m_MainController == null)
			{
				return false;
			}
			return m_MainController.isGrabbingByBothHands && inputData.mouseAction;
		}

		private bool GetInputKick(MainController.InputData inputData)
		{
			return inputData.kick && !CheckGrabState(inputData);
		}
	}

	private class DropWeaponAction
	{
		public enum DropWeaponState
		{
			Release,
			Grab1,
			ShortRelease,
			Grab2
		}

		private CharacterInputPlayer m_InputPlayer;

		private MainController m_MainController;

		private readonly float[] m_DropTimeSequence = new float[3] { 0.09f, 0.17f, 0.3f };

		private DropWeaponState m_DropWeaponState;

		private float m_DropWeaponStartTime;

		public bool isInDropping => m_DropWeaponState != DropWeaponState.Release;

		public bool isGrabbing => m_DropWeaponState == DropWeaponState.Grab1 || m_DropWeaponState == DropWeaponState.Grab2;

		public DropWeaponAction(CharacterInputPlayer player, MainController mainController)
		{
			m_InputPlayer = player;
			m_MainController = mainController;
			m_DropWeaponStartTime = float.MaxValue;
		}

		public void DoUpdate()
		{
			if (m_MainController == null || m_InputPlayer == null)
			{
				return;
			}
			if (m_DropWeaponState == DropWeaponState.Release)
			{
				if (m_MainController.isOwnWeapon && m_InputPlayer.GetButton(77))
				{
					m_DropWeaponState = DropWeaponState.Grab1;
					m_DropWeaponStartTime = Time.unscaledTime;
				}
				return;
			}
			float num = Time.unscaledTime - m_DropWeaponStartTime;
			switch (m_DropWeaponState)
			{
			case DropWeaponState.Grab1:
				if (num > m_DropTimeSequence[0])
				{
					m_DropWeaponState = DropWeaponState.ShortRelease;
				}
				break;
			case DropWeaponState.ShortRelease:
				if (num > m_DropTimeSequence[1])
				{
					m_DropWeaponState = DropWeaponState.Grab2;
				}
				break;
			case DropWeaponState.Grab2:
				if (num > m_DropTimeSequence[2])
				{
					m_DropWeaponState = DropWeaponState.Release;
				}
				break;
			}
		}
	}

	private const float kPressCheckTime = 0.2f;

	private Player m_Player;

	private MouseAction m_MouseAction;

	private DropWeaponAction m_DropWeaponAction;

	private float m_ConflictMouseButtonPressedTime;

	private readonly Dictionary<int, InGameActionState> m_InGameActionStates = new Dictionary<int, InGameActionState>();

	private static readonly int[] s_InGameActionIds = new int[7] { 2, 3, 4, 9, 5, 6, 73 };

	public CharacterInputPlayer(int localId)
	{
		m_Player = ReInput.players.GetPlayer(localId);
		int[] array = s_InGameActionIds;
		foreach (int key in array)
		{
			m_InGameActionStates.Add(key, new InGameActionState
			{
				state = false,
				stateConsumedInFixedUpdate = true
			});
		}
	}

	public CharacterInputPlayer(int localId, MainController mainController)
		: this(localId)
	{
		m_MouseAction = new MouseAction(mainController);
		m_DropWeaponAction = new DropWeaponAction(this, mainController);
	}

	public void ClearCallbacks()
	{
	}

	public Vector2 GetMoveValue()
	{
		if (m_Player == null)
		{
			return Vector2.zero;
		}
		float axis = m_Player.GetAxis(0);
		float axis2 = m_Player.GetAxis(1);
		return new Vector2(axis, axis2);
	}

	public Vector2 GetLobbySelectValue()
	{
		if (m_Player == null)
		{
			return Vector2.zero;
		}
		float axis = m_Player.GetAxis(65);
		float axis2 = m_Player.GetAxis(66);
		return new Vector2(axis, axis2);
	}

	public bool GetButton(int actionId)
	{
		if (m_InGameActionStates.TryGetValue(actionId, out var value))
		{
			return value.state;
		}
		if (m_Player == null)
		{
			return false;
		}
		return m_Player.GetButton(actionId);
	}

	public bool GetButtonDown(int actionId)
	{
		if (m_Player == null)
		{
			return false;
		}
		return m_Player.GetButtonDown(actionId);
	}

	public void DoUpdate()
	{
		if (m_Player == null)
		{
			return;
		}
		int conflictMouseButtonId = GetConflictMouseButtonId();
		int[] array = s_InGameActionIds;
		foreach (int num in array)
		{
			bool flag = m_Player.GetButton(num);
			if (num == conflictMouseButtonId)
			{
				if (flag)
				{
					IList<InputActionSourceData> currentInputSources = m_Player.GetCurrentInputSources(num);
					if (currentInputSources.All((InputActionSourceData inputSource) => inputSource.controllerType == ControllerType.Mouse))
					{
						flag = false;
					}
					m_ConflictMouseButtonPressedTime = (float)m_Player.GetButtonTimePressed(num);
				}
				else if (m_ConflictMouseButtonPressedTime > 0f)
				{
					flag = m_ConflictMouseButtonPressedTime < 0.2f;
					m_ConflictMouseButtonPressedTime = 0f;
				}
			}
			m_InGameActionStates[num].state = flag;
			if (flag && m_InGameActionStates[num].stateConsumedInFixedUpdate)
			{
				m_InGameActionStates[num].stateConsumedInFixedUpdate = false;
			}
		}
		if (m_DropWeaponAction != null)
		{
			m_DropWeaponAction.DoUpdate();
			if (m_DropWeaponAction.isInDropping)
			{
				m_InGameActionStates[9].state = m_DropWeaponAction.isGrabbing;
			}
		}
	}

	public void DoFixedUpdate()
	{
		if (m_Player == null)
		{
			return;
		}
		int conflictMouseButtonId = GetConflictMouseButtonId();
		int[] array = s_InGameActionIds;
		foreach (int num in array)
		{
			bool flag = m_Player.GetButton(num);
			if (num == conflictMouseButtonId)
			{
				IList<InputActionSourceData> currentInputSources = m_Player.GetCurrentInputSources(num);
				if (currentInputSources.Any((InputActionSourceData inputSource) => inputSource.controllerType == ControllerType.Mouse))
				{
					flag = m_InGameActionStates[num].state;
				}
			}
			m_InGameActionStates[num].state = flag || !m_InGameActionStates[num].stateConsumedInFixedUpdate;
			m_InGameActionStates[num].stateConsumedInFixedUpdate = true;
		}
		if (m_DropWeaponAction != null && m_DropWeaponAction.isInDropping)
		{
			m_InGameActionStates[9].state = m_DropWeaponAction.isGrabbing;
		}
	}

	private int GetConflictMouseButtonId()
	{
		if (m_Player == null || !m_Player.controllers.hasMouse)
		{
			return -1;
		}
		Player systemPlayer = ReInput.players.GetSystemPlayer();
		ControllerMap firstMapInCategory = systemPlayer.controllers.maps.GetFirstMapInCategory(ControllerType.Mouse, 0, 9);
		ControllerMap firstMapInCategory2 = m_Player.controllers.maps.GetFirstMapInCategory(ControllerType.Mouse, 0, 0);
		if (firstMapInCategory == null || firstMapInCategory2 == null)
		{
			return -1;
		}
		ActionElementMap firstElementMapWithAction = firstMapInCategory.GetFirstElementMapWithAction(79);
		if (firstElementMapWithAction == null)
		{
			return -1;
		}
		ActionElementMap firstElementMapWithAction2 = firstMapInCategory2.GetFirstElementMapWithAction(4);
		if (firstElementMapWithAction2 != null && firstElementMapWithAction2.elementIdentifierId == firstElementMapWithAction.elementIdentifierId)
		{
			return 4;
		}
		ActionElementMap firstElementMapWithAction3 = firstMapInCategory2.GetFirstElementMapWithAction(5);
		if (firstElementMapWithAction3 != null && firstElementMapWithAction3.elementIdentifierId == firstElementMapWithAction.elementIdentifierId)
		{
			return 5;
		}
		return -1;
	}

	public void ConvertMouseAction(MainController.InputData inputData)
	{
		m_MouseAction?.ConvertInputData(inputData);
	}
}
