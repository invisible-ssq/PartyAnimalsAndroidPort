using System;
using UnityEngine;

namespace Ui;

public class BackMenu : SbBehaviour
{
	protected override void Awake()
	{
		base.Awake();
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDownSelected = (Action<bool>)Delegate.Combine(backEventListener.onBackButtonDownSelected, new Action<bool>(OnBackButtonDown));
		backEventListener.iconDescription = "Hint/Back";
	}

	private void OnBackButtonDown(bool isSelected)
	{
		OnlineMenu onlineMenu = SingletonMonoBehaviour<MenuUiRoot>.singleton.onlineMenu;
		if (onlineMenu != null && onlineMenu.searchBoxScript != null && onlineMenu.searchBoxScript.isSearchValid)
		{
			onlineMenu.searchBoxScript.ClearAndActivateInput();
		}
		else
		{
			m_SpriteButton.OnSubmitNoAnimation();
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		OnlineMenu onlineMenu = SingletonMonoBehaviour<MenuUiRoot>.singleton.onlineMenu;
		if (onlineMenu != null)
		{
			CanvasGroup component = onlineMenu.GetComponent<CanvasGroup>();
			if (component != null && component.blocksRaycasts)
			{
				base.OnButtonClicked(isSelected);
				SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.OnlineMenuToMainMenu();
			}
		}
	}
}
