using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class UiSlideInAnimation : UiShowBaseAnimation
{
	public int slideAnimationIndex = 1;

	private Image m_Background;

	public RectTransform slideInRectTransform;

	private Ease m_SlideBlurEase = Ease.InOutQuad;

	private AnimationCurve m_SlidePosAnimationCurve;

	private float m_SlideInTweenTime = 0.5f;

	private float m_SlideInBackgroundTweenTime = 0.25f;

	private float m_SlideInBackgroundDesFade = 0.15f;

	private AnimationCurve m_SlideInScaleCurve;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Slide;
		if (slideAnimationIndex == 1)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase;
			m_SlidePosAnimationCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slidePosAnimationCurve;
			m_SlideInTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInTweenTime;
			m_SlideInBackgroundTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBackgroundTweenTime;
			m_SlideInBackgroundDesFade = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBackgroundDesFade;
			m_SlideInScaleCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInScaleCurve;
		}
		else if (slideAnimationIndex == 2)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase2;
			m_SlidePosAnimationCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slidePosAnimationCurve2;
			m_SlideInTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInTweenTime2;
			m_SlideInBackgroundTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBackgroundTweenTime2;
			m_SlideInBackgroundDesFade = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBackgroundDesFade2;
			m_SlideInScaleCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInScaleCurve2;
		}
		m_Background = base.gameObject.GetComponent<Image>();
		Color color = m_Background.color;
		color.a = 0f;
		m_Background.color = color;
		float height = slideInRectTransform.rect.height;
		RectTransform component = m_Background.GetComponent<RectTransform>();
		float height2 = component.rect.height;
		slideInRectTransform.anchoredPosition = new Vector2(0f, -0.5f * (height + height2));
	}

	public override float GetAnimationTime()
	{
		return Mathf.Max(m_SlideInTweenTime, m_SlideInBackgroundTweenTime);
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		float oriPosY = slideInRectTransform.anchoredPosition.y;
		float posRatio = 0f;
		mySequence.Append(DOTween.To(() => posRatio, delegate(float x)
		{
			posRatio = x;
			float num2 = m_SlidePosAnimationCurve.Evaluate(x);
			Vector2 anchoredPosition = new Vector2(slideInRectTransform.anchoredPosition.x, (1f - num2) * oriPosY);
			slideInRectTransform.anchoredPosition = anchoredPosition;
		}, 1f, m_SlideInTweenTime).SetEase(Ease.Linear));
		float scaleRatio = 0f;
		mySequence.Join(DOTween.To(() => scaleRatio, delegate(float x)
		{
			scaleRatio = x;
			float num = m_SlideInScaleCurve.Evaluate(x);
			Vector3 localScale = new Vector3(num, num, 1f);
			slideInRectTransform.localScale = localScale;
		}, 1f, m_SlideInTweenTime).SetEase(Ease.Linear));
		mySequence.Join(m_Background.DOFade(m_SlideInBackgroundDesFade, m_SlideInBackgroundTweenTime).SetEase(m_SlideBlurEase));
	}
}
