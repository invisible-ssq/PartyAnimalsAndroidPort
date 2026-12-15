using System;
using System.Collections.Generic;
using Rewired;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class NavigatableTmpInputField : TMP_InputField
{
	[SerializeField]
	private bool m_UseEventOfCancel = true;

	[SerializeField]
	private bool m_ClearTextOnCancelEvent = false;

	[SerializeField]
	private bool m_ShouldOnFocusOnSelect = true;

	private Action m_UpdateSubmit;

	private CustomInputFieldEvent m_CustomInputFieldEvent;

	private IFindSelectable m_RestrictSelectable;

	protected override void Awake()
	{
		base.Awake();
		m_CustomInputFieldEvent = GetComponent<CustomInputFieldEvent>();
		m_RestrictSelectable = new RestrictSelectable(this);
	}

	public override void OnUpdateSelected(BaseEventData eventData)
	{
		if (!base.isFocused)
		{
			return;
		}
		InputFieldEditState inputFieldEditState = GamepadActionPressed(eventData);
		if (inputFieldEditState == InputFieldEditState.Finish)
		{
			DeactivateInputField();
		}
		else if (!eventData.used && !SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick())
		{
			base.OnUpdateSelected(eventData);
		}
		if (inputFieldEditState == InputFieldEditState.KeyboardEnterFinish && !base.isFocused)
		{
			if (m_CustomInputFieldEvent != null)
			{
				m_CustomInputFieldEvent.OnSubmit();
			}
			if (m_UpdateSubmit != null)
			{
				m_UpdateSubmit();
			}
		}
	}

	private InputFieldEditState GamepadActionPressed(BaseEventData eventData)
	{
		BaseInputModule currentInputModule = EventSystem.current.currentInputModule;
		if (currentInputModule == null)
		{
			return InputFieldEditState.Continue;
		}
		CustomRewiredInputModule customRewiredInputModule = currentInputModule as CustomRewiredInputModule;
		if (customRewiredInputModule == null)
		{
			return InputFieldEditState.Continue;
		}
		int[] rewiredPlayerIds = customRewiredInputModule.RewiredPlayerIds;
		foreach (int playerId in rewiredPlayerIds)
		{
			Player player = ReInput.players.GetPlayer(playerId);
			if (player == null)
			{
				continue;
			}
			if (player.GetButtonDown(customRewiredInputModule.SubmitActionId))
			{
				bool flag = true;
				bool flag2 = false;
				if (player.controllers.hasKeyboard)
				{
					IList<InputActionSourceData> currentInputSources = player.GetCurrentInputSources(customRewiredInputModule.SubmitActionId);
					for (int j = 0; j < currentInputSources.Count; j++)
					{
						InputActionSourceData inputActionSourceData = currentInputSources[j];
						if (inputActionSourceData.controllerType != 0 || !inputActionSourceData.elementIdentifierName.ToLower().Contains("space"))
						{
							flag = false;
							break;
						}
					}
					for (int k = 0; k < currentInputSources.Count; k++)
					{
						InputActionSourceData inputActionSourceData2 = currentInputSources[k];
						if (inputActionSourceData2.controllerType == ControllerType.Keyboard)
						{
							string text = inputActionSourceData2.elementIdentifierName.ToLower();
							if (text.Contains("enter") || text.Contains("return"))
							{
								flag2 = true;
								break;
							}
						}
					}
				}
				else
				{
					flag = false;
				}
				if (!flag)
				{
					if (flag2)
					{
						return InputFieldEditState.KeyboardEnterFinish;
					}
					eventData.Use();
					if (m_CustomInputFieldEvent != null)
					{
						m_CustomInputFieldEvent.OnSubmit();
					}
					if (m_UpdateSubmit != null)
					{
						m_UpdateSubmit();
					}
					return InputFieldEditState.Finish;
				}
			}
			if (player.GetButtonDown(customRewiredInputModule.CancelActionId))
			{
				if (m_UseEventOfCancel)
				{
					eventData.Use();
				}
				if (!m_ClearTextOnCancelEvent)
				{
					return InputFieldEditState.Finish;
				}
				if (string.IsNullOrEmpty(base.text))
				{
					return InputFieldEditState.Finish;
				}
				if (m_CustomInputFieldEvent != null)
				{
					m_CustomInputFieldEvent.OnClear();
				}
				base.text = string.Empty;
				return InputFieldEditState.Continue;
			}
			if (player.GetButtonDown("UIButtonX"))
			{
				if (m_CustomInputFieldEvent != null)
				{
					m_CustomInputFieldEvent.OnClear();
				}
				eventData.Use();
				base.text = string.Empty;
				return InputFieldEditState.Finish;
			}
		}
		return InputFieldEditState.Continue;
	}

	public void AddUpdateSubmitEvent(Action submitEvent)
	{
		m_UpdateSubmit = (Action)Delegate.Combine(m_UpdateSubmit, submitEvent);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		if (m_ShouldOnFocusOnSelect)
		{
			base.OnSelect(eventData);
		}
	}

	public override Selectable FindSelectableOnLeft()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnLeft() : base.FindSelectableOnLeft();
	}

	public override Selectable FindSelectableOnRight()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnRight() : base.FindSelectableOnRight();
	}

	public override Selectable FindSelectableOnUp()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnUp() : base.FindSelectableOnUp();
	}

	public override Selectable FindSelectableOnDown()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnDown() : base.FindSelectableOnDown();
	}
}
