using Network.Account;
using UnityEngine;

namespace Ui;

public class SearchUserScrollView : MonoBehaviour
{
	public Transform contentTransform;

	public void ClearItem()
	{
		while (contentTransform.childCount > 0)
		{
			Transform child = contentTransform.GetChild(0);
			child.SetParent(null);
			Object.Destroy(child.gameObject);
		}
	}

	public void AddItem(FriendInfo friendInfo)
	{
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("friendui", "FriendItemSearch", "FriendItemSearch", contentTransform);
		FriendItemSearch component = gameObject.GetComponent<FriendItemSearch>();
		component.SetFriendInfo(friendInfo);
	}
}
