using DG.Tweening;
using UnityEngine;

namespace Ui;

public class UiFadeInAnimation : UiShowBaseAnimation
{
	private float m_FadeTime = 0.25f;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Fade;
	}

	public override float GetAnimationTime()
	{
		return m_FadeTime;
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
		if (canvasGroup == null)
		{
			canvasGroup = base.gameObject.AddComponent<CanvasGroup>();
		}
		canvasGroup.alpha = 0f;
		mySequence.Append(canvasGroup.DOFade(1f, m_FadeTime));
	}
}
