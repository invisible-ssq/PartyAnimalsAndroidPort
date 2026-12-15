using System;
using UnityEngine;

namespace Ui;

public class FilterMenu3D : Button3DAnimation
{
	public Vector3 filterMenuPosition;

	public bool isOpened;

	public OnlineMenu onlineMenu;

	private GameObject m_FilterMenuMask;

	private RoomFilterMenu roomFilterMenu;

	protected override void Start()
	{
		base.Start();
		MenuUiRoot singleton = SingletonMonoBehaviour<MenuUiRoot>.singleton;
		singleton.onOnlineRoomToMainMenu = (Action)Delegate.Combine(singleton.onOnlineRoomToMainMenu, new Action(OnOnlineRoomToMainMenu));
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (!isOpened)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "menuui",
				assetName = "FilterMenuMask",
				uiType = UiType._3D,
				parentTransform = onlineMenu.transform
			};
			m_FilterMenuMask = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "menuui",
				assetName = "FilterMenu3DMesh",
				parentTransform = onlineMenu.transform,
				createUiDelegateAfterCreate = FadeFilterMenu
			};
			AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		}
		else if (roomFilterMenu != null)
		{
			roomFilterMenu.OnCancelClicked(isSelected: true);
		}
		m_SpriteButton.needSound = false;
		isOpened = !isOpened;
	}

	private void FadeFilterMenu(GameObject filterMenu)
	{
		roomFilterMenu = filterMenu.GetComponent<RoomFilterMenu>();
		FilterMenuMask component = m_FilterMenuMask.GetComponent<FilterMenuMask>();
		component.roomFilterMenu = roomFilterMenu;
		component.filterMenuButton = this;
		roomFilterMenu.FadeFilterMenuInstant(0f);
		RectTransform rectTransform = roomFilterMenu.transform as RectTransform;
		rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, roomFilterMenu.fadeOutPositionY, rectTransform.localPosition.z);
		roomFilterMenu.filterMenu3D = this;
		roomFilterMenu.filterMenuButton = base.transform.parent;
		roomFilterMenu.filterMenuSiblingIndex = roomFilterMenu.filterMenuButton.GetSiblingIndex();
		roomFilterMenu.orginParent = roomFilterMenu.filterMenuButton.parent;
		roomFilterMenu.filterMenuButton.SetParent(onlineMenu.transform);
		roomFilterMenu.filterMenuButton.transform.localPosition = filterMenuPosition;
		roomFilterMenu.filterMenuMask = m_FilterMenuMask;
		roomFilterMenu.onlineMenu = onlineMenu;
		roomFilterMenu.filterInfo = new RoomFilterMenu.RoomFilter();
		roomFilterMenu.filterInfo.CloneValues(onlineMenu.roomFilter);
		roomFilterMenu.UpdateFilterSpriteButtonsStatus(roomFilterMenu.filterInfo);
		roomFilterMenu.UpdateFilterCheckImagesStatus();
		roomFilterMenu.FadeInFilterMenu(1f, component.alpha, roomFilterMenu.animationTime);
		roomFilterMenu.transform.SetAsLastSibling();
		roomFilterMenu.onlineMenu.SetColorMaskAlphaAsLastSibling();
	}

	private void OnOnlineRoomToMainMenu()
	{
		if (isOpened && roomFilterMenu != null)
		{
			roomFilterMenu.OnCancelClicked(isSelected: true);
			isOpened = false;
		}
	}

	public void SetNeedHoverSound(bool isNeed)
	{
		m_SpriteButton.needSound = isNeed;
	}
}
