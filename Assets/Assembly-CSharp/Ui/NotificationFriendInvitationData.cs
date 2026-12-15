using Network.Account;

namespace Ui;

public class NotificationFriendInvitationData : NotificationDataBase
{
	public readonly FriendMessage friendMessage;

	public NotificationFriendInvitationData(FriendMessage friendMessage)
	{
		type = NotificationType.FriendInvitation;
		this.friendMessage = friendMessage;
	}

	public override string ToString()
	{
		return $"type:{type}, FriendMessage:{friendMessage.ToString()}";
	}

	public override bool IsSame(NotificationDataBase data)
	{
		if (data is NotificationFriendInvitationData notificationFriendInvitationData && notificationFriendInvitationData.friendMessage.friendInfo.id == friendMessage.friendInfo.id)
		{
			return true;
		}
		return false;
	}
}
