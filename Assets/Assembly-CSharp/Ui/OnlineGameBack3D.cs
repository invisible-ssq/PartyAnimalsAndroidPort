using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class OnlineGameBack3D : Button3DAnimation
{
	public Color normalUiColor;

	public Color hoverUiColor;

	public Image icon;

	public Text text;

	public Vector2 bounceOffset;

	public float bounceAnimationTime;

	public AnimationCurve bounceOutCurve;

	public AnimationCurve bounceInCurve;

	private Sequence m_HoverSequence;

	private RectTransform m_Panel;

	private Vector2 m_PanelAnchorPos;

	protected override void Awake()
	{
		base.Awake();
		m_Panel = (RectTransform)base.transform.GetChild(0);
		m_PanelAnchorPos = m_Panel.anchoredPosition;
	}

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
		m_HoverSequence.Append(m_Panel.DOAnchorPos(m_PanelAnchorPos - bounceOffset, bounceAnimationTime).SetEase(bounceOutCurve));
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(m_Panel.DOAnchorPos(m_PanelAnchorPos, bounceAnimationTime).SetEase(bounceInCurve));
	}
}
