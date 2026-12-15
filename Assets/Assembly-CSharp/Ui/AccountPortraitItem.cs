using Recreate.Scripts.Network.Account;
using UnityEngine.UI;

namespace Ui;

public class AccountPortraitItem : SbBehaviour
{
	public Image image;

	private PortraitData m_PortraitData;

	public PortraitData portraitData
	{
		get
		{
			return m_PortraitData;
		}
		set
		{
			if (m_PortraitData == value)
			{
				return;
			}
			m_PortraitData = value;
			if (m_PortraitData != null)
			{
				image.sprite = m_PortraitData.sprite;
				if (m_PortraitData.getWay == 0 || AutoCreateSingleton<ItemManager>.singleton.OwnItem(m_PortraitData.shortCode))
				{
					Disable(disabled: false);
				}
				else
				{
					Disable(disabled: true);
				}
			}
		}
	}

	public AccountPortraitItemRoot accountPortraitItemRoot { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		accountPortraitItemRoot.SelectPortrait(portraitData);
	}
}
