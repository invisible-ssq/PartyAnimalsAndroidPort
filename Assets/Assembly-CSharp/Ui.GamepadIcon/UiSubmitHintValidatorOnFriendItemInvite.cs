namespace Ui.GamepadIcon;

public class UiSubmitHintValidatorOnFriendItemInvite : UiSubmitHintValidatorOnSelected
{
	private FriendItemInvite m_FriendItemInvite;

	private void Awake()
	{
		m_FriendItemInvite = GetComponent<FriendItemInvite>();
	}

	public override bool IsValid()
	{
		if (m_FriendItemInvite == null)
		{
			return false;
		}
		return m_FriendItemInvite.inviteFriend.gameObject.activeSelf;
	}
}
