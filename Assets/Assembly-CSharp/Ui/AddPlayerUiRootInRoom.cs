using System;

namespace Ui;

public class AddPlayerUiRootInRoom : WindowUiBase
{
	public SpriteButton closeButton;

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}
}
