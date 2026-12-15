using Network.Account;

namespace Ui;

public class QuickMatch : SbBehaviour
{
	private void Update()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid)
		{
			if (AccountManager.singleton.accountInfo.isOnline)
			{
				m_SpriteButton.TweenToDisabled(disabled: false);
			}
			else
			{
				m_SpriteButton.TweenToDisabled(disabled: true);
			}
		}
		else
		{
			m_SpriteButton.TweenToDisabled(disabled: true);
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("QuickMatchUI");
	}
}
