using UnityEngine;

namespace Ui;

public class SpriteButtonDarker : MonoBehaviour
{
	private SpriteButton m_SpriteButton;

	private Color m_InitNormalColor;

	private Color m_InitHoverColor;

	private Color m_InitPressColor;

	private Color m_InitDisableColor;

	private void Start()
	{
		m_SpriteButton = GetComponent<SpriteButton>();
		if (m_SpriteButton != null)
		{
			m_InitNormalColor = m_SpriteButton.m_DeselectedNormalColor;
			m_InitHoverColor = m_SpriteButton.m_DeselectedHoverColor;
			m_InitPressColor = m_SpriteButton.m_DeselectedPressedColor;
			m_InitDisableColor = m_SpriteButton.m_DeselectedDisabledColor;
		}
	}

	public void SetColor(bool isDarker)
	{
		if (!(m_SpriteButton == null))
		{
			Color initNormalColor = m_InitNormalColor;
			if (isDarker)
			{
				initNormalColor.a *= 0.5f;
			}
			m_SpriteButton.m_DeselectedNormalColor = initNormalColor;
			initNormalColor = m_InitHoverColor;
			if (isDarker)
			{
				initNormalColor.a *= 0.5f;
			}
			m_SpriteButton.m_DeselectedHoverColor = initNormalColor;
			initNormalColor = m_InitPressColor;
			if (isDarker)
			{
				initNormalColor.a *= 0.5f;
			}
			m_SpriteButton.m_DeselectedPressedColor = initNormalColor;
			initNormalColor = m_InitDisableColor;
			if (isDarker)
			{
				initNormalColor.a *= 0.5f;
			}
			m_SpriteButton.m_DeselectedDisabledColor = initNormalColor;
			m_SpriteButton.ChangeToNormal(0f);
		}
	}
}
