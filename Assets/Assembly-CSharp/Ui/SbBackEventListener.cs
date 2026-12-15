using System;

namespace Ui;

public class SbBackEventListener : BackEventListener
{
	private SpriteButton m_SpriteButton;

	private void Awake()
	{
		m_SpriteButton = GetComponent<SpriteButton>();
		onBackButtonDownSelected = (Action<bool>)Delegate.Combine(onBackButtonDownSelected, new Action<bool>(InvokeSpriteButtonSubmit));
	}

	private void InvokeSpriteButtonSubmit(bool isSelected)
	{
		if (m_SpriteButton != null)
		{
			m_SpriteButton.OnSubmitNoAnimation();
		}
	}
}
