namespace Ui.GamepadIcon;

public class UiSubmitHintValidatorOnFriendItemSearch : UiSubmitHintValidatorOnSelected
{
	private FriendItemSearch m_FriendItemSearch;

	private void Awake()
	{
		m_FriendItemSearch = GetComponent<FriendItemSearch>();
	}

	public override bool IsValid()
	{
		if (m_FriendItemSearch == null)
		{
			return false;
		}
		return m_FriendItemSearch.addFriend.gameObject.activeSelf;
	}
}
