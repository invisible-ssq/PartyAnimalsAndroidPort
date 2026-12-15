using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class InputFieldWrapper
{
	private InputField m_InputField;

	private BaseInputField m_BaseInputField;

	private TMP_InputField m_TmpInputField;

	public bool isFocused
	{
		get
		{
			if (m_InputField != null)
			{
				return m_InputField.isFocused;
			}
			if (m_BaseInputField != null)
			{
				return m_BaseInputField.isFocused;
			}
			if (m_TmpInputField != null)
			{
				return m_TmpInputField.isFocused;
			}
			return false;
		}
	}

	public string text
	{
		get
		{
			if (m_InputField != null)
			{
				return m_InputField.text;
			}
			if (m_BaseInputField != null)
			{
				return m_BaseInputField.text;
			}
			if (m_TmpInputField != null)
			{
				return m_TmpInputField.text;
			}
			return string.Empty;
		}
	}

	public void Initialize(GameObject gameObject)
	{
		m_InputField = gameObject.GetComponent<InputField>();
		m_BaseInputField = gameObject.GetComponent<BaseInputField>();
		m_TmpInputField = gameObject.GetComponent<TMP_InputField>();
	}

	public bool IsValid()
	{
		return m_InputField != null || m_BaseInputField != null || m_TmpInputField != null;
	}

	public void ClearAndFocus()
	{
		if (m_InputField != null)
		{
			m_InputField.text = string.Empty;
			EventSystem.current.SetSelectedGameObject(m_InputField.gameObject, new AxisEventData(EventSystem.current));
			m_InputField.ActivateInputField();
		}
		else if (m_BaseInputField != null)
		{
			m_BaseInputField.text = string.Empty;
			EventSystem.current.SetSelectedGameObject(m_BaseInputField.gameObject, new AxisEventData(EventSystem.current));
			m_BaseInputField.ActivateInputField();
		}
		else if (m_TmpInputField != null)
		{
			m_TmpInputField.text = string.Empty;
			EventSystem.current.SetSelectedGameObject(m_TmpInputField.gameObject, new AxisEventData(EventSystem.current));
			m_TmpInputField.ActivateInputField();
		}
	}
}
