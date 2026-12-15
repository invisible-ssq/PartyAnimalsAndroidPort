using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class BackButtonAnimation : SbBehaviour
{
	public Sprite normalSprite;

	public Sprite pressSprite;

	public Sprite hoverSprite;

	private Image m_Image;

	protected override void Awake()
	{
		base.Awake();
		m_Image = GetComponent<Image>();
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		m_Image.sprite = hoverSprite;
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		m_Image.sprite = normalSprite;
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		m_Image.sprite = pressSprite;
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		m_Image.sprite = normalSprite;
	}
}
