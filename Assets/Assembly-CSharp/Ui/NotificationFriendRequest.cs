using System;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class NotificationFriendRequest : NotificationBase
{
	public Text playerName;

	public SpriteButton closeButton;

	public Image accountPortraitImage;

	public NotificationFriendRequestData notificationFriendRequestData { get; set; }

	public RequestMessage requestMessage { get; set; }

	public override void SetNotification(NotificationDataBase data, float time)
	{
		base.SetNotification(data, time);
		notificationFriendRequestData = data as NotificationFriendRequestData;
		requestMessage = notificationFriendRequestData.requestMessage;
		playerName.text = requestMessage.displayName;
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(requestMessage.avatar);
		if (portraitDataByShortCode == null)
		{
			Debug.LogErrorFormat("[FriendItemRequest] SetRequestMessage portrait code does not exist, code:{0}", requestMessage.avatar);
		}
		else
		{
			accountPortraitImage.sprite = portraitDataByShortCode.sprite;
		}
	}

	protected void Awake()
	{
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		SingletonMonoBehaviour<NotificationManager>.singleton.ClearFriendRequest(isFade: true);
	}
}
