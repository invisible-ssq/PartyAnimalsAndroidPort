using System.Linq;
using Network.Account;
using TMPro;
using UnityEngine;

public class FriendsButtonFiller : MonoBehaviour, PlayerFriendsManager.IRefreshCallback
{
	public TextMeshProUGUI friendsNumberText;

	private void Start()
	{
		FillInfo();
		PlayerFriendsManager.singleton.AddRefreshCallback(this);
	}

	private void OnDestroy()
	{
		if (PlayerFriendsManager.singleton != null)
		{
			PlayerFriendsManager.singleton.RemoveRefreshCallback(this);
		}
	}

	void PlayerFriendsManager.IRefreshCallback.OnRefreshed()
	{
		FillInfo();
	}

	private void FillInfo()
	{
		int num = PlayerFriendsManager.singleton.friendsList.Count((FriendInfo friend) => friend.isOnline);
		friendsNumberText.text = num + "/" + PlayerFriendsManager.singleton.friendsList.Count;
	}
}
