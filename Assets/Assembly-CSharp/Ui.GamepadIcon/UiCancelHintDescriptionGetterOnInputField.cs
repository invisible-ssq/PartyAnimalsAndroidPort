namespace Ui.GamepadIcon;

public class UiCancelHintDescriptionGetterOnInputField : UiCancelHintDescriptionGetterOnSelected
{
	private InputFieldWrapper m_InputFieldWrapper = new InputFieldWrapper();

	private void Awake()
	{
		m_InputFieldWrapper.Initialize(base.gameObject);
	}

	public override bool IsValid()
	{
		return m_InputFieldWrapper.IsValid() && m_InputFieldWrapper.isFocused;
	}
}
