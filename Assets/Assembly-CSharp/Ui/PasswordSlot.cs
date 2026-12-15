using System;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class PasswordSlot : MonoBehaviour
{
	[Flags]
	public enum InputState
	{
		NoInput = 1,
		Valued = 2,
		Editing = 4
	}

	public Graphic placeHolder;

	public Text text;

	private InputState m_InputState;

	public InputState inputState
	{
		get
		{
			return m_InputState;
		}
		set
		{
			if (m_InputState != value)
			{
				m_InputState = value;
				OnStateChanged();
			}
		}
	}

	public void ResetState()
	{
		m_InputState = InputState.NoInput;
	}

	public void SetText(string input)
	{
		text.text = input;
		inputState = InputState.Valued;
	}

	public void SetEditingState(bool isEditing)
	{
		inputState |= InputState.Editing;
	}

	private void OnStateChanged()
	{
		if (placeHolder != null)
		{
			placeHolder.enabled = (m_InputState & InputState.NoInput) != 0;
		}
		if (text != null)
		{
			text.enabled = (m_InputState & InputState.Valued) != 0;
		}
	}
}
