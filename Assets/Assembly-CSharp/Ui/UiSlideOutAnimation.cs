using DG.Tweening;
using TranslucentUI;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class UiSlideOutAnimation : UiHideBaseAnimation
{
	public int slideAnimationIndex = 1;

	private Image m_Background;

	private TranslucentUICamera m_TranslucentUICamera;

	public RectTransform slideOutRectTransform;

	private Ease m_SlideBlurEase = Ease.InOutQuad;

	private AnimationCurve m_SlideOutPosAnimationCurve;

	private float m_SlideOutTweenTime = 0.5f;

	private float m_SlideOutBackgroundTweenTime = 0.25f;

	private float m_SlideOutBackgroundDelayTime = 0.25f;

	private float m_SlideOutBackgroundDesFade = 0f;

	private AnimationCurve m_SlideOutScaleCurve;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Slide;
		if (slideAnimationIndex == 1)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase;
			m_SlideOutPosAnimationCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutPosAnimationCurve;
			m_SlideOutTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutTweenTime;
			m_SlideOutBackgroundTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundTweenTime;
			m_SlideOutBackgroundDelayTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundDelayTime;
			m_SlideOutBackgroundDesFade = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundDesFade;
		}
		else if (slideAnimationIndex == 2)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase2;
			m_SlideOutPosAnimationCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutPosAnimationCurve2;
			m_SlideOutTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutTweenTime2;
			m_SlideOutBackgroundTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundTweenTime2;
			m_SlideOutBackgroundDelayTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundDelayTime2;
			m_SlideOutBackgroundDesFade = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBackgroundDesFade2;
			m_SlideOutScaleCurve = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutScaleCurve2;
		}
		m_Background = base.gameObject.GetComponent<Image>();
	}

	public override float GetAnimationTime()
	{
		return Mathf.Max(m_SlideOutTweenTime, m_SlideOutBackgroundDelayTime + m_SlideOutBackgroundTweenTime);
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		float height = slideOutRectTransform.rect.height;
		RectTransform component = m_Background.GetComponent<RectTransform>();
		float height2 = component.rect.height;
		float desPos = -0.5f * (height + height2);
		float oriPosY = slideOutRectTransform.anchoredPosition.y;
		float posRatio = 0f;
		mySequence.Append(DOTween.To(() => posRatio, delegate(float x)
		{
			posRatio = x;
			float num2 = m_SlideOutPosAnimationCurve.Evaluate(x);
			Vector2 anchoredPosition = new Vector2(slideOutRectTransform.anchoredPosition.x, (1f - num2) * oriPosY + desPos * num2);
			slideOutRectTransform.anchoredPosition = anchoredPosition;
		}, 1f, m_SlideOutTweenTime).SetEase(Ease.Linear));
		if (slideAnimationIndex == 2)
		{
			float ratio = 0f;
			mySequence.Join(DOTween.To(() => ratio, delegate(float x)
			{
				ratio = x;
				float num = m_SlideOutScaleCurve.Evaluate(x);
				Vector3 localScale = new Vector3(num, num, 1f);
				slideOutRectTransform.localScale = localScale;
			}, 1f, m_SlideOutTweenTime).SetEase(Ease.Linear).OnComplete(delegate
			{
				slideOutRectTransform.localScale = Vector3.zero;
			}));
		}
		mySequence.Join(m_Background.DOFade(m_SlideOutBackgroundDesFade, m_SlideOutBackgroundTweenTime).SetEase(m_SlideBlurEase).SetDelay(m_SlideOutBackgroundDelayTime));
	}
}
