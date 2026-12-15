using UnityEngine;

namespace Ui;

public class NotificationBase : MonoBehaviour
{
	public NotificationType notificationType;

	public float remainTime;

	public bool isCounting { get; set; }

	public virtual void SetNotification(NotificationDataBase data, float time)
	{
		isCounting = true;
		remainTime = time;
	}

	protected virtual void Update()
	{
		if (!isCounting)
		{
			return;
		}
		if (remainTime >= 0f)
		{
			remainTime -= Time.deltaTime;
			return;
		}
		if (notificationType == NotificationType.FriendInvitation)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.ShowNextInvitation();
		}
		else if (notificationType == NotificationType.FriendRequest)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.ClearFriendRequest(isFade: true);
		}
		isCounting = false;
	}
}
