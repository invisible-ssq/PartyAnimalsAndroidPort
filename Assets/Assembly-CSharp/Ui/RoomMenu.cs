using System;
using System.Collections;
using Network;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomMenu : SbBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks, NotificationManager.IFriendInvitationAcceptCallbacks
{
	public Vector2 shadowAnchoredPositionOffsetInTop;

	public Vector2 shadowSizeDeltaOffsetInTop;

	public Vector2 shadowAnchoredPositionOffsetInBottom;

	public Vector2 shadowSizeDeltaOffsetInBottom;

	public Transform itemRoot;

	public RectTransform shadow;

	public RectTransform colorMask;

	private RectTransform m_ItemRootTrans;

	private int m_CurrentWidth;

	private GridLayoutGroup m_GridLayoutGroup;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private WaitingCharacter m_WaitingCharacter;

	private ControllerButton m_UiGamerMenu = new ControllerButton("UIGamerMenu");

	public WaitingCharactersUiRoot waitingCharactersUiRoot { get; set; }

	public bool isTop { get; set; }

	public WaitingCharacter waitingCharacter
	{
		get
		{
			return m_WaitingCharacter;
		}
		set
		{
			if (m_WaitingCharacter != value)
			{
				m_WaitingCharacter = value;
			}
		}
	}

	public int indexInRoom { get; set; }

	protected override void Awake()
	{
		base.Awake();
		m_CurrentWidth = 0;
		m_ItemRootTrans = (RectTransform)itemRoot;
		m_GridLayoutGroup = itemRoot.GetComponent<GridLayoutGroup>();
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDown = (Action)Delegate.Combine(backEventListener.onBackButtonDown, new Action(DestroyRoomMenu));
		m_AutoNavigatePanel = GetComponent<AutoNavigatePanel>();
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
		SingletonMonoBehaviour<NotificationManager>.singleton.AddFriendInvitationAcceptCallback(this);
	}

	private new IEnumerator Start()
	{
		if (isTop)
		{
			m_ItemRootTrans.pivot = new Vector2(0f, 1f);
			shadow.pivot = new Vector2(0f, 1f);
			colorMask.pivot = new Vector2(0f, 1f);
		}
		else
		{
			m_ItemRootTrans.pivot = Vector2.zero;
			shadow.pivot = Vector2.zero;
			colorMask.pivot = Vector2.zero;
		}
		m_ItemRootTrans.anchoredPosition = Vector2.zero;
		shadow.anchoredPosition = Vector2.zero;
		colorMask.anchoredPosition = Vector2.zero;
		yield return null;
		UpdateShadowAnchoredPosition();
		UpdateColorMaskAnchoredPosition();
	}

	private void Update()
	{
		Vector2 sizeDelta = m_ItemRootTrans.sizeDelta;
		shadow.sizeDelta = sizeDelta + (isTop ? shadowSizeDeltaOffsetInTop : shadowSizeDeltaOffsetInBottom);
		RectOffset padding = m_GridLayoutGroup.padding;
		colorMask.sizeDelta = sizeDelta - new Vector2(padding.left + padding.right, padding.bottom + padding.top);
	}

	private void OnDestroy()
	{
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
		if (SingletonMonoBehaviour<NotificationManager>.singleton != null)
		{
			SingletonMonoBehaviour<NotificationManager>.singleton.RemoveFriendInvitationAcceptCallback(this);
		}
	}

	public void CreateMenuItem(RoomMenuItem.RoomMenuItemData roomMenuItemData)
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "RoomMenu";
		createUiItemTask.assetName = "RoomMenuItem";
		createUiItemTask.parentTransform = itemRoot;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		RoomMenuItem component = gameObject.GetComponent<RoomMenuItem>();
		component.roomMenu = this;
		component.indexInRoom = indexInRoom;
		component.roomMenuItemType = roomMenuItemData.roomMenuItemType;
		component.EnableItem(roomMenuItemData.enableItem);
		Selectable component2 = gameObject.GetComponent<Selectable>();
		component2.navigation = new Navigation
		{
			mode = Navigation.Mode.Explicit
		};
		if (itemRoot.childCount > 1)
		{
			Selectable component3 = itemRoot.GetChild(0).GetComponent<Selectable>();
			Navigation navigation = component3.navigation;
			navigation.selectOnUp = component2;
			component3.navigation = navigation;
			Selectable component4 = itemRoot.GetChild(itemRoot.childCount - 2).GetComponent<Selectable>();
			navigation = component4.navigation;
			navigation.selectOnDown = component2;
			component4.navigation = navigation;
			navigation = component2.navigation;
			navigation.selectOnDown = component3;
			navigation.selectOnUp = component4;
			component2.navigation = navigation;
		}
		if (itemRoot.childCount < 1 || !(m_AutoNavigatePanel != null))
		{
			return;
		}
		foreach (Transform item in itemRoot)
		{
			Selectable component5 = item.GetComponent<Selectable>();
			if (component5 != null && component5.IsInteractable())
			{
				m_AutoNavigatePanel.targetSelectable = component5;
				break;
			}
		}
	}

	public void DestroyRoomMenu()
	{
		Debug.LogFormat("[RoomMenu] DestroyRoomMenu");
		if (waitingCharactersUiRoot != null)
		{
			waitingCharactersUiRoot.FadeOutMask();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void MarkGamerForMove(bool isSelected)
	{
		waitingCharactersUiRoot.selectedGamerForMove = waitingCharacter.gamerInfo;
	}

	public void UpdateShadowAnchoredPosition()
	{
		shadow.position = itemRoot.position;
		shadow.anchoredPosition = m_ItemRootTrans.anchoredPosition + (isTop ? shadowAnchoredPositionOffsetInTop : shadowAnchoredPositionOffsetInBottom);
	}

	public void UpdateColorMaskAnchoredPosition()
	{
		colorMask.anchoredPosition = ((RectTransform)itemRoot).anchoredPosition + new Vector2(m_GridLayoutGroup.padding.bottom, isTop ? (-m_GridLayoutGroup.padding.left) : m_GridLayoutGroup.padding.left);
	}

	public void UpdateSizeDelta(int cellSize)
	{
		RectOffset padding = m_GridLayoutGroup.padding;
		int num = cellSize + padding.left + padding.right;
		if (m_CurrentWidth < num)
		{
			m_CurrentWidth = num;
			m_GridLayoutGroup.cellSize = new Vector2(cellSize, m_GridLayoutGroup.cellSize.y);
			((RectTransform)itemRoot).sizeDelta = new Vector2(num, ((RectTransform)itemRoot).sizeDelta.y);
		}
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_UiGamerMenu))
		{
			DestroyRoomMenu();
		}
	}

	void NotificationManager.IFriendInvitationAcceptCallbacks.OnFriendInvitationAccept()
	{
		DestroyRoomMenu();
	}
}
