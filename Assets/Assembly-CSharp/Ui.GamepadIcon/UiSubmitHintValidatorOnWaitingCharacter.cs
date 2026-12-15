namespace Ui.GamepadIcon;

public class UiSubmitHintValidatorOnWaitingCharacter : UiSubmitHintValidatorOnSelected
{
	private WaitingCharacterItem m_WaitingCharacterItem;

	private void Awake()
	{
		m_WaitingCharacterItem = GetComponent<WaitingCharacterItem>();
	}

	public override bool IsValid()
	{
		if (m_WaitingCharacterItem == null)
		{
			return false;
		}
		return m_WaitingCharacterItem.IsSubmitable();
	}
}
