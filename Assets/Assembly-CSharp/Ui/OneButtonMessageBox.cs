using System;
using UnityEngine.UI;

namespace Ui;

public class OneButtonMessageBox : WindowUiBase
{
	public Text text;

	public Text errorText;

	public SpriteButton spriteButtonok;

	private Action m_OkAction;

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = spriteButtonok;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnButtonClicked));
	}

	private void OnButtonClicked(bool isSelected)
	{
		if (m_OkAction != null)
		{
			m_OkAction();
		}
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	public void SetText(string textStr)
	{
		text.text = textStr;
	}

	public void SetOkButtonClickedAction(Action okAction)
	{
		m_OkAction = okAction;
	}
}
