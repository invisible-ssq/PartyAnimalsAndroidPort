using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class QuickJoin : Button3DAnimation
{
	public OnlineMenu onlineMenu;

	public Color normalUiTextColor;

	public Color normalUiShadowColor;

	public Color diableUiTextColor;

	public Color diableUiShadowColor;

	public Text text;

	public Shadow textShadow;

	private Tweener m_HoverTweener;

	private Sequence m_DisableSequence;

	protected override void Start()
	{
		base.Start();
		Disable(disabled: true);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_HoverTweener);
		HelperUtil.KillTween(m_DisableSequence);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		onlineMenu.QuickJoin();
	}

	public override void Disable(bool disabled)
	{
		base.Disable(disabled);
		HelperUtil.KillTween(m_DisableSequence);
		m_DisableSequence = DOTween.Sequence();
		if (disabled)
		{
			m_DisableSequence.Append(text.DOColor(diableUiTextColor, 0.3f));
			m_DisableSequence.Join(DOTween.To(() => textShadow.effectColor, delegate(Color x)
			{
				textShadow.effectColor = x;
			}, diableUiShadowColor, 0.3f));
		}
		else
		{
			m_DisableSequence.Append(text.DOColor(normalUiTextColor, 0.3f));
			m_DisableSequence.Join(DOTween.To(() => textShadow.effectColor, delegate(Color x)
			{
				textShadow.effectColor = x;
			}, normalUiShadowColor, 0.3f));
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		HelperUtil.KillTween(m_HoverTweener);
		m_HoverTweener = mesh.material.DOFloat(hoverBrightness, "_Brightness", 0.15f);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_HoverTweener);
		m_HoverTweener = mesh.material.DOFloat(1f, "_Brightness", 0.15f);
	}
}
