using System.Collections.Generic;
using Network;
using Network.Account;
using UnityEngine;

namespace Ui;

public class FriendsScrollViewInRoom : FriendsScrollView
{
	public enum InvitingStatus
	{
		Avaliable,
		InSameRoom,
		InGame,
		Offline,
		Unknown
	}

	public Vector2 noFriendsPos = new Vector2(0f, 80f);

	public Vector2 noFriendsFoundPos = new Vector2(0f, -20f);

	public string noFriendsTipTerm = "Friends/NO FRIENDS AVAILABLE";

	public string noFriendsFoundTipTerm = "Friends/NO FRIENDS FOUND";

	private bool m_Filled;

	private SortFriendInfoComparer m_SortFriendInfoComparer = new SortFriendInfoComparer();

	private static InvitingStatus GetInvitingStatus(FriendInfo friendInfo)
	{
		InvitingStatus result = InvitingStatus.Unknown;
		if (friendInfo.state == AccountInfo.State.InRoom && friendInfo.roomId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id)
		{
			result = InvitingStatus.InSameRoom;
		}
		return result;
	}

	protected void OnEnable()
	{
		RefillAllData();
	}

	protected override void Start()
	{
		base.Start();
		PlayerFriendsManager.singleton.RemoveRefreshCallback(this);
	}

	protected override void FillAllData()
	{
		List<FriendInfo> friendsList = PlayerFriendsManager.singleton.friendsList;
		List<FriendInfo> list = new List<FriendInfo>();
		bool flag = false;
		for (int i = 0; i < friendsList.Count; i++)
		{
			FriendInfo friendInfo = friendsList[i];
			if (GetInvitingStatus(friendInfo) != InvitingStatus.InSameRoom)
			{
				flag = true;
				if (string.IsNullOrEmpty(base.searchFilterText))
				{
					list.Add(friendInfo);
				}
				else if (!string.IsNullOrEmpty(friendInfo.displayName) && friendInfo.displayName.ToLower().Contains(base.searchFilterText))
				{
					list.Add(friendInfo);
				}
			}
		}
		Debug.Log($"[FriendsScrollViewInRoom] FillAllData  friendsList: {friendsList.Count}, availableFriendInfos: {list.Count}");
		list.Sort(m_SortFriendInfoComparer);
		for (int j = 0; j < list.Count; j++)
		{
			FriendInfo friendInfo2 = list[j];
			AddItem(friendInfo2);
		}
		m_NoFriendsIconRectTransform.anchoredPosition = (flag ? noFriendsFoundPos : noFriendsPos);
		noFriendsFoundTipLocalize.SetTerm(flag ? noFriendsFoundTipTerm : noFriendsTipTerm);
		searchGo.SetActive(flag);
	}

	protected override void AddItem(FriendInfo friendInfo)
	{
		Debug.LogFormat("[FriendsScrollViewInRoom] AddItem friendInfoInRoom:{0}", friendInfo);
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("friendui", "FriendItemInvite", "FriendItemInvite", contentTransform);
		FriendItemInvite component = gameObject.GetComponent<FriendItemInvite>();
		component.SetFriendInfo(friendInfo);
	}
}
