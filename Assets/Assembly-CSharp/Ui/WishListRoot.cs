using System;
using Recreate.Scripts.Network;
using UnityEngine;

namespace Ui;

public class WishListRoot : WindowUiBase
{
	public SpriteButton okButton;

	public SpriteButton cancelButton;

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = okButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		SpriteButton spriteButton2 = cancelButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
	}

	private void OnOkButtonClicked(bool isSelected)
	{
		Debug.LogError("[WishListRoot] OnOkButtonClicked");
		if (AutoCreateSingleton<SteamScript>.singleton != null)
		{
			AutoCreateSingleton<SteamScript>.singleton.OpenStorePage();
		}
		DestroySelf();
	}

	private void OnCancelButtonClicked(bool isSelected)
	{
		DestroySelf();
	}

	private void DestroySelf()
	{
		SpriteButton spriteButton = okButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		SpriteButton spriteButton2 = cancelButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton2.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}
}
