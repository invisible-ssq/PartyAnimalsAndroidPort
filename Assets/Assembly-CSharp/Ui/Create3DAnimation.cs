using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class Create3DAnimation : Button3DAnimation
{
	public Color normalUiColor;

	public Color hoverUiColor;

	public Image icon;

	public Text text;

	private Sequence m_HoverSequence;

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_HoverSequence);
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(mesh.material.DOFloat(hoverBrightness, "_Brightness", 0.15f));
		m_HoverSequence.Join(icon.DOColor(hoverUiColor, 0.15f));
		m_HoverSequence.Join(text.DOColor(hoverUiColor, 0.15f));
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(mesh.material.DOFloat(1f, "_Brightness", 0.15f));
		m_HoverSequence.Join(icon.DOColor(normalUiColor, 0.15f));
		m_HoverSequence.Join(text.DOColor(normalUiColor, 0.15f));
	}
}
