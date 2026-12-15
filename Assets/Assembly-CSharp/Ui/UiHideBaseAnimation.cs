using System;
using DG.Tweening;

namespace Ui;

public class UiHideBaseAnimation : UiBaseAnimation
{
	public virtual void StartHideAnimation(UiRootController.DestroyUiDelegate destroyUiDelegate, Action customCompleteAction)
	{
		StopAnimation();
		m_Sequence = DOTween.Sequence();
		AddAnimationFunc(m_Sequence);
		m_Sequence.OnComplete(delegate
		{
			if (destroyUiDelegate != null)
			{
				destroyUiDelegate(base.gameObject);
			}
			if (customCompleteAction != null)
			{
				customCompleteAction();
			}
		});
	}
}
