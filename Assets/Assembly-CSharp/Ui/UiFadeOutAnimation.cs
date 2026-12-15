using DG.Tweening;
using UnityEngine;

namespace Ui;

public class UiFadeOutAnimation : UiHideBaseAnimation
{
	private float m_FadeTime = 0.15f;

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
		mySequence.Append(canvasGroup.DOFade(0f, m_FadeTime));
	}
}
