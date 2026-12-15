namespace Ui;

public class NotificationRefuseFriendInvitation : SbBehaviour
{
	public NotificationFriendInvitation notificationFriendInvitation { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		SingletonMonoBehaviour<NotificationManager>.singleton.ShowNextInvitation();
	}
}
