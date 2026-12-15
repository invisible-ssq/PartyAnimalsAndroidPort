using Network.Account;
using UnityEngine;

namespace Ui;

public class AcceptAddFriendRequest : SbBehaviour
{
	public FriendItemRequest FriendItemRequest { get; set; }

	public void OnButtonSubmit(bool isSelected)
	{
		if (base.isActiveAndEnabled)
		{
			OnButtonClicked(isSelected);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		string accountId = FriendItemRequest.requestMessage.accountId;
		Debug.LogFormat("[AcceptAddFriendRequest] id:{0}", accountId);
		PlayerFriendsManager.singleton.AcceptFriend(accountId);
		FriendItemRequest.requestMessage.state = RequestMessage.State.Accepted;
		FriendItemRequest.SetState(RequestMessage.State.Accepted);
		SingletonMonoBehaviour<NotificationManager>.singleton.ClearFriendRequest();
		SingletonMonoBehaviour<NotificationManager>.singleton.isShowFriendRequestRedTip = false;
		SingletonMonoBehaviour<NotificationManager>.singleton.ShowRedPointTip();
	}
}
