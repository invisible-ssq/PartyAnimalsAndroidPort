using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class NotificationFriendInvitation : NotificationBase
{
	public Image accountPortraitImage;

	public Text playerName;

	public NotificationRefuseFriendInvitation notificationRefuseFriendInvitation;

	public NotificationAcceptFriendInvitation notificationAcceptFriendInvitation;

	public CountingAnimation countingAnimation;

	public FriendMessage friendMessage { get; set; }

	public override void SetNotification(NotificationDataBase data, float time)
	{
		base.SetNotification(data, time);
		friendMessage = ((NotificationFriendInvitationData)data).friendMessage;
		playerName.text = friendMessage.friendInfo.displayName;
		countingAnimation.animationTime = time;
		countingAnimation.StartAnimation(time / 15f, 0);
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(friendMessage.friendInfo.avatar);
		if (portraitDataByShortCode == null)
		{
			Debug.LogErrorFormat("[FriendItemRequest] SetRequestMessage portrait code does not exist, code:{0}", friendMessage.friendInfo.avatar);
		}
		else
		{
			accountPortraitImage.sprite = portraitDataByShortCode.sprite;
		}
		notificationRefuseFriendInvitation.notificationFriendInvitation = this;
		notificationAcceptFriendInvitation.notificationFriendInvitation = this;
	}
}
