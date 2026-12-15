using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using Network.Account;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class FriendsScrollView : MonoBehaviour, PlayerFriendsManager.IRefreshCallback
{
	public Transform contentTransform;

	public CanvasGroup noFriendsIconCG;

	public Localize noFriendsFoundTipLocalize;

	public CanvasGroup friendUiRootMask;

	public GameObject searchGo;

	private SortFriendInfoComparer m_SortFriendInfoComparer = new SortFriendInfoComparer();

	protected RectTransform m_NoFriendsIconRectTransform;

	private string m_SearchFilterText;

	public string searchFilterText
	{
		get
		{
			return m_SearchFilterText;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				value = value.ToLower();
			}
			if (m_SearchFilterText != value)
			{
				m_SearchFilterText = value;
				Debug.Log("[FriendsScrollView] searchFilterText:" + m_SearchFilterText);
				RefillAllData();
			}
		}
	}

	private void Awake()
	{
		m_NoFriendsIconRectTransform = noFriendsIconCG.GetComponent<RectTransform>();
	}

	protected virtual void Start()
	{
		RefillAllData();
		PlayerFriendsManager.singleton.AddRefreshCallback(this);
	}

	protected void OnDestroy()
	{
		PlayerFriendsManager.singleton.RemoveRefreshCallback(this);
	}

	protected void RefillAllData()
	{
		FriendInfo selectedFriendInfo = GetSelectedFriendInfo();
		ClearItem();
		FillAllData();
		SelectFriendInfo(selectedFriendInfo);
		noFriendsIconCG.DOFade((contentTransform.childCount == 0) ? 1 : 0, SingletonMonoBehaviour<UiAnimationConfig>.singleton.noFriendsIconFadeTime);
	}

	private static FriendInfo GetSelectedFriendInfo()
	{
		if (!SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick())
		{
			return null;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			return null;
		}
		FriendItemFriend component = currentSelectedGameObject.GetComponent<FriendItemFriend>();
		return (component == null) ? null : component.friendInfo;
	}

	private void SelectFriendInfo(FriendInfo selectedFriend)
	{
		if (!SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick())
		{
			return;
		}
		FriendItemFriend friendItemFriend = null;
		if (selectedFriend != null)
		{
			foreach (Transform item in contentTransform)
			{
				FriendItemFriend component = item.GetComponent<FriendItemFriend>();
				if (component != null && component.friendInfo.id == selectedFriend.id)
				{
					friendItemFriend = component;
					break;
				}
			}
		}
		if (friendItemFriend == null)
		{
			DefaultSelectable.AutoNavigate();
			return;
		}
		AutoNavigatePanel componentInParent = GetComponentInParent<AutoNavigatePanel>();
		if (componentInParent != null)
		{
			componentInParent.NavigateTo(friendItemFriend.gameObject);
		}
	}

	protected virtual void FillAllData()
	{
		Debug.LogFormat("[FriendsScrollView] FillAllData count:{0}", PlayerFriendsManager.singleton.friendsList.Count);
		List<FriendInfo> list = new List<FriendInfo>();
		for (int i = 0; i < PlayerFriendsManager.singleton.friendsList.Count; i++)
		{
			FriendInfo friendInfo = PlayerFriendsManager.singleton.friendsList[i];
			if (string.IsNullOrEmpty(searchFilterText))
			{
				list.Add(friendInfo);
			}
			else if (!string.IsNullOrEmpty(friendInfo.displayName) && friendInfo.displayName.ToLower().Contains(searchFilterText))
			{
				list.Add(friendInfo);
			}
		}
		list.Sort(m_SortFriendInfoComparer);
		for (int j = 0; j < list.Count; j++)
		{
			FriendInfo friendInfo2 = list[j];
			AddItem(friendInfo2);
		}
		int num = list.FindIndex((FriendInfo x) => !x.isOnline);
		if (num != -1)
		{
			AddSeparator(num);
		}
	}

	private void ClearItem()
	{
		while (contentTransform.childCount > 0)
		{
			Transform child = contentTransform.GetChild(0);
			child.SetParent(null);
			Object.Destroy(child.gameObject);
		}
	}

	protected virtual void AddItem(FriendInfo friendInfo)
	{
		Debug.LogFormat("[FriendsScrollView] AddItem friendInfo:{0}", friendInfo);
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("friendui", "FriendItemFriend", "FriendItemFriend", contentTransform);
		FriendItemFriend component = gameObject.GetComponent<FriendItemFriend>();
		component.SetFriendInfo(friendInfo);
		component.friendUiRootMask = friendUiRootMask;
	}

	void PlayerFriendsManager.IRefreshCallback.OnRefreshed()
	{
		RefillAllData();
	}

	private void AddSeparator(int separatorSiblingIndex)
	{
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("friendui", "FriendItemFriendSeparator", "FriendItemFriendSeparator", contentTransform);
		gameObject.transform.SetSiblingIndex(separatorSiblingIndex);
	}
}
