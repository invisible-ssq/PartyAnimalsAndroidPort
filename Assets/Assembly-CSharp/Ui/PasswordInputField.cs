using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class PasswordInputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, ICancelHandler, ISubmitHandler
{
	public enum CharacterValidation
	{
		None,
		Integer,
		Alphanumeric
	}

	protected enum EditState
	{
		Continue,
		Finish
	}

	public List<PasswordSlot> m_PasswordSlots = new List<PasswordSlot>();

	[SerializeField]
	private CharacterValidation m_CharacterValidation = CharacterValidation.None;

	[SerializeField]
	private bool m_SubmitWhenFull;

	public Action inputFinishCallback;

	public Action inputCancelCallback;

	private bool m_ShouldActivateNextUpdate = false;

	private int m_CurrentSlotIndex = 0;

	private bool m_AllowInput = false;

	private Event m_ProcessingEvent = new Event();

	private string m_Text = string.Empty;

	public CharacterValidation characterValidation
	{
		get
		{
			return m_CharacterValidation;
		}
		set
		{
			m_CharacterValidation = value;
		}
	}

	public bool isFocused => m_AllowInput;

	public string text => m_Text;

	private BaseInput input
	{
		get
		{
			if ((bool)EventSystem.current && (bool)EventSystem.current.currentInputModule)
			{
				return EventSystem.current.currentInputModule.input;
			}
			return null;
		}
	}

	public virtual void OnUpdateSelected(BaseEventData eventData)
	{
		if (!isFocused)
		{
			return;
		}
		while (Event.PopEvent(m_ProcessingEvent))
		{
			if (m_ProcessingEvent.rawType == EventType.KeyDown)
			{
				EditState editState = KeyPressed(m_ProcessingEvent);
				if (editState == EditState.Finish)
				{
					DeactivateInputField();
					break;
				}
			}
		}
	}

	public virtual void OnCancel(BaseEventData eventData)
	{
		if (inputCancelCallback != null)
		{
			inputCancelCallback();
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (inputFinishCallback != null)
		{
			inputFinishCallback();
		}
	}

	private bool IsValidChar(char c)
	{
		if (characterValidation == CharacterValidation.None || !base.enabled)
		{
			return true;
		}
		if (characterValidation == CharacterValidation.Integer)
		{
			if (c >= '0' && c <= '9')
			{
				return true;
			}
		}
		else if (characterValidation == CharacterValidation.Alphanumeric)
		{
			if (c >= 'A' && c <= 'Z')
			{
				return true;
			}
			if (c >= 'a' && c <= 'z')
			{
				return true;
			}
			if (c >= '0' && c <= '9')
			{
				return true;
			}
		}
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		foreach (PasswordSlot passwordSlot in m_PasswordSlots)
		{
			passwordSlot.inputState = PasswordSlot.InputState.NoInput;
		}
	}

	private void Update()
	{
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return;
		}
		GameObject currentSelectedGameObject = current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			return;
		}
		if (!currentSelectedGameObject.activeInHierarchy)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			return;
		}
		Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
		if (component != null && !component.isActiveAndEnabled)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
		}
		else if (component is DefaultSelectable)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
		}
	}

	protected virtual void LateUpdate()
	{
		if (m_ShouldActivateNextUpdate)
		{
			if (!isFocused)
			{
				ActivateInputFieldInternal();
				m_ShouldActivateNextUpdate = false;
			}
			else
			{
				m_ShouldActivateNextUpdate = false;
			}
		}
	}

	private void ActivateInputFieldInternal()
	{
		if (!(EventSystem.current == null))
		{
			if (EventSystem.current.currentSelectedGameObject != base.gameObject)
			{
				EventSystem.current.SetSelectedGameObject(base.gameObject);
			}
			input.imeCompositionMode = IMECompositionMode.On;
			m_AllowInput = true;
			UpdateEditingSlot();
		}
	}

	protected EditState KeyPressed(Event evt)
	{
		KeyCode keyCode = evt.keyCode;
		if (keyCode == KeyCode.Backspace)
		{
			Backspace();
			return EditState.Continue;
		}
		char c = evt.character;
		if (c == '\r' || c == '\u0003')
		{
			c = '\n';
		}
		if (IsValidChar(c))
		{
			Append(c);
		}
		return EditState.Continue;
	}

	private void Backspace()
	{
		if ((m_CurrentSlotIndex < m_PasswordSlots.Count || !m_SubmitWhenFull) && m_CurrentSlotIndex > 0)
		{
			m_Text = text.Remove(m_CurrentSlotIndex - 1, 1);
			if (m_CurrentSlotIndex < m_PasswordSlots.Count)
			{
				m_PasswordSlots[m_CurrentSlotIndex].ResetState();
			}
			m_CurrentSlotIndex--;
			m_PasswordSlots[m_CurrentSlotIndex].ResetState();
			UpdateEditingSlot();
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		ActivateInputField();
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		DeactivateInputField();
		base.OnDeselect(eventData);
	}

	private void ActivateInputField()
	{
		if (IsActive() && IsInteractable())
		{
			m_ShouldActivateNextUpdate = true;
		}
	}

	private void DeactivateInputField()
	{
		if (m_AllowInput)
		{
			m_AllowInput = false;
			if (IsInteractable())
			{
				input.imeCompositionMode = IMECompositionMode.Auto;
			}
		}
	}

	protected virtual void Append(char input)
	{
		if (m_CurrentSlotIndex < m_PasswordSlots.Count && input != 0)
		{
			m_Text = m_Text.Insert(m_CurrentSlotIndex, input.ToString());
			m_PasswordSlots[m_CurrentSlotIndex].SetText(input.ToString());
			m_CurrentSlotIndex++;
			UpdateEditingSlot();
			if (m_CurrentSlotIndex >= m_PasswordSlots.Count && m_SubmitWhenFull)
			{
				OnSubmit(null);
			}
		}
	}

	private void UpdateEditingSlot()
	{
		if (m_CurrentSlotIndex >= m_PasswordSlots.Count)
		{
			return;
		}
		foreach (PasswordSlot passwordSlot in m_PasswordSlots)
		{
			passwordSlot.SetEditingState(isEditing: false);
		}
		m_PasswordSlots[m_CurrentSlotIndex].SetEditingState(isEditing: true);
	}

	public void ClearText()
	{
		m_CurrentSlotIndex = 0;
		m_Text = string.Empty;
		foreach (PasswordSlot passwordSlot in m_PasswordSlots)
		{
			passwordSlot.inputState = PasswordSlot.InputState.NoInput;
		}
		UpdateEditingSlot();
	}

	public void FillPassword(string[] passwordArray)
	{
		if (passwordArray.Length != m_PasswordSlots.Count)
		{
			Debug.LogErrorFormat("[PasswordInputField] FillPassword passwordArray length {0} error", passwordArray.Length);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_PasswordSlots.Count; i++)
		{
			string value = passwordArray[i];
			stringBuilder.Append(value);
			m_PasswordSlots[i].SetText(value);
		}
		m_Text = stringBuilder.ToString();
		m_CurrentSlotIndex = m_PasswordSlots.Count;
	}
}
