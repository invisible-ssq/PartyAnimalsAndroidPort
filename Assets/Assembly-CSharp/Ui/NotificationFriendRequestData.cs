namespace Ui;

public class NotificationFriendRequestData : NotificationDataBase
{
	public readonly RequestMessage requestMessage;

	public NotificationFriendRequestData(RequestMessage requestMessage)
	{
		type = NotificationType.FriendRequest;
		this.requestMessage = requestMessage;
	}

	public override string ToString()
	{
		return $"type:{type}, RequestMessage:{requestMessage}";
	}

	public override bool IsSame(NotificationDataBase data)
	{
		if (data is NotificationFriendRequestData notificationFriendRequestData && notificationFriendRequestData.requestMessage.accountId == requestMessage.accountId)
		{
			return true;
		}
		return false;
	}
}
