using Network.Account;
using UnityEngine;

namespace Ui;

public class AddFriend : SbBehaviour
{
	public FriendItemSearch friendItemSearch;

	public GameObject friendState;

	public void OnButtonSubmit(bool isSelected)
	{
		if (base.isActiveAndEnabled)
		{
			OnButtonClicked(isSelected);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		string id = friendItemSearch.friendInfo.id;
		Debug.LogFormat("RequestFriend accountId:\"{0}\"", id);
		PlayerFriendsManager.singleton.RequestFriend(id);
		friendState.SetActive(value: true);
		base.gameObject.SetActive(value: false);
	}
}
