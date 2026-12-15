using Network.Account;

namespace Ui;

public class DeleteFriend : FriendMenuBase
{
	protected override void OnFriendInfoSet()
	{
		base.OnFriendInfoSet();
		if (base.friendInfo != null && base.friendInfo.type == FriendInfo.Type.Steam)
		{
			SetDisabledImmediately(disabled: true);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowDeleteFriendMessageBox(base.friendInfo.displayName, delegate(bool isOk)
		{
			if (isOk)
			{
				PlayerFriendsManager.singleton.DeleteFriend(base.friendInfo.id);
			}
		});
	}
}
