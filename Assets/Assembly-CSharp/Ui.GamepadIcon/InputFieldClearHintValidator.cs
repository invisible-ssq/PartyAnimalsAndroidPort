using UnityEngine;

namespace Ui.GamepadIcon;

public class InputFieldClearHintValidator : MonoBehaviour, GamepadIconHintSetting.IValidateChecker
{
	private InputFieldWrapper m_InputFieldWrapper = new InputFieldWrapper();

	private void Awake()
	{
		m_InputFieldWrapper.Initialize(base.gameObject);
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		return m_InputFieldWrapper.IsValid() && m_InputFieldWrapper.isFocused && m_InputFieldWrapper.text != string.Empty;
	}
}
