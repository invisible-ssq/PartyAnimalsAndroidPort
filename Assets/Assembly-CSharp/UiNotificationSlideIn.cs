using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.UI;

public class UiNotificationSlideIn : UiShowBaseAnimation
{
	public RectTransform slideInRectTransform;

	private RectTransform m_BackgroundRectTransform;

	private Image m_Background;

	private Ease m_SlidePosAnimationEase;

	private float m_SlideInTweenTime = 0.5f;

	private Vector2 m_OriAnchoredPos;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Slide;
		m_SlidePosAnimationEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInNotificationEase;
		m_SlideInTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInNotificationTweenTime;
		m_Background = base.gameObject.GetComponent<Image>();
		m_BackgroundRectTransform = m_Background.GetComponent<RectTransform>();
		UpdatePosition();
	}

	private void Start()
	{
		UpdatePosition();
	}

	private void UpdatePosition()
	{
		m_OriAnchoredPos = slideInRectTransform.anchoredPosition;
		float width = slideInRectTransform.rect.width;
		float width2 = m_BackgroundRectTransform.rect.width;
		slideInRectTransform.anchoredPosition = new Vector2(width + width2, m_OriAnchoredPos.y);
	}

	public override float GetAnimationTime()
	{
		return m_SlideInTweenTime;
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		mySequence.Append(slideInRectTransform.DOAnchorPosX(m_OriAnchoredPos.x, m_SlideInTweenTime)).SetEase(m_SlidePosAnimationEase);
	}
}
