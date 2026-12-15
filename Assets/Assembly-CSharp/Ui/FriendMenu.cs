using System;
using DG.Tweening;
using Network.Account;
using UnityEngine;

namespace Ui;

public class FriendMenu : SbBehaviour
{
	public Transform itemRoot;

	public ClickOutHandler clickOutHandler;

	private FriendInfo m_FriendInfo;

	public CanvasGroup friendUiRootMask { get; set; }

	public FriendInfo friendInfo
	{
		get
		{
			return m_FriendInfo;
		}
		set
		{
			if (m_FriendInfo != value)
			{
				m_FriendInfo = value;
				if (m_FriendInfo != null)
				{
					CreateAllMenuItem();
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDownSelected = (Action<bool>)Delegate.Combine(backEventListener.onBackButtonDownSelected, new Action<bool>(DestroyOnBackButton));
	}

	protected override void Start()
	{
		base.Start();
		clickOutHandler.SetClickOutHandlerDelegate(DestroySelf);
		FadeAnimation(friendUiRootMask, 1f);
	}

	private void OnDestroy()
	{
		FadeAnimation(friendUiRootMask, 0f);
	}

	private void DestroyOnBackButton(bool isSelected)
	{
		DestroySelf();
	}

	private void DestroySelf()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void CreateAllMenuItem()
	{
		CreateMenuItem(FriendMenuItem.FriendMenuItemType.JoinIn);
	}

	private void CreateMenuItem(FriendMenuItem.FriendMenuItemType friendMenuItemType)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "friendui",
			assetName = "FriendMenuItem",
			parentTransform = itemRoot
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		FriendMenuItem component = gameObject.GetComponent<FriendMenuItem>();
		component.friendInfo = friendInfo;
		component.friendMenuGo = base.gameObject;
		component.friendMenuItemType = friendMenuItemType;
	}

	private static void FadeAnimation(CanvasGroup canvasGroup, float targetAlpha)
	{
		Sequence s = DOTween.Sequence();
		s.Append(DOTween.To(() => canvasGroup.alpha, delegate(float x)
		{
			canvasGroup.alpha = x;
		}, targetAlpha, 0.1f));
	}
}
