namespace Ui.GamepadIcon;

public class UiSubmitHintValidatorOnFriendItemRequest : UiSubmitHintValidatorOnSelected
{
	private FriendItemRequest m_FriendItemRequest;

	private void Awake()
	{
		m_FriendItemRequest = GetComponent<FriendItemRequest>();
	}

	public override bool IsValid()
	{
		if (m_FriendItemRequest == null)
		{
			return false;
		}
		return m_FriendItemRequest.addButtonGo.activeSelf;
	}
}
