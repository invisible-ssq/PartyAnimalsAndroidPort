using System;
using Recreate.Scripts.Network.Account;
using UnityEngine;

namespace Ui;

public class AccountPortraitUiRoot : WindowUiBase
{
	public AccountPortraitItemRoot accountPortraitItemRoot;

	public SpriteButton okSpriteButton;

	public SpriteButton cancelSpriteButton;

	public SpriteButton closeButton;

	protected void Start()
	{
		SpriteButton spriteButton = okSpriteButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		SpriteButton spriteButton2 = cancelSpriteButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		SpriteButton spriteButton3 = closeButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
	}

	private void DestroySelf()
	{
		SingletonMonoBehaviour<RootCanvas>.singleton.CreateAccountInfoRoot(AccountInfoRoot.BackFromSource.AvatarChanger);
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void OnOkButtonClicked(bool isSelected)
	{
		DestroySelf();
		if (accountPortraitItemRoot.currentPortraitData != null)
		{
			AutoCreateSingleton<ItemManager>.singleton.SelectAvatar(accountPortraitItemRoot.currentPortraitData.shortCode, SelectAvatarCallback);
		}
	}

	private void SelectAvatarCallback(SelectAvatarResult selectAvatarResult)
	{
		Debug.LogFormat("[AccountPortraitUiRoot] SelectAvatarCallback selectAvatarResult:{0}", selectAvatarResult);
		switch (selectAvatarResult.code)
		{
		case SelectAvatarResult.ResultCode.Error:
			break;
		case SelectAvatarResult.ResultCode.Invalid:
			break;
		case SelectAvatarResult.ResultCode.NotOwn:
			break;
		case SelectAvatarResult.ResultCode.Success:
			SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.UpdateSelfAccountPortraitInfo();
			break;
		}
	}

	private void OnCancelButtonClicked(bool isSelected)
	{
		DestroySelf();
	}
}
