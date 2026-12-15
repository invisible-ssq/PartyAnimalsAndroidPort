using Network.Account;

namespace Ui;

public class FriendItemInvite : FriendItemBase
{
	public InviteFriend inviteFriend;

	protected override void Start()
	{
		base.Start();
		if (inviteFriend != null)
		{
			AddButtonSubmittedAction(inviteFriend.OnButtonSubmit);
		}
	}

	public override void SetFriendInfo(FriendInfo friendInfo)
	{
		base.SetFriendInfo(friendInfo);
		if (inviteFriend != null)
		{
			inviteFriend.friendInfo = friendInfo;
		}
	}
}
