using DG.Tweening;

namespace Ui;

public class UiShowBaseAnimation : UiBaseAnimation
{
	public virtual void StartShowAnimation(UiRootController.CreateUiDelegate createUiDelegate)
	{
		StopAnimation();
		m_Sequence = DOTween.Sequence();
		AddAnimationFunc(m_Sequence);
		m_Sequence.OnComplete(delegate
		{
			if (createUiDelegate != null)
			{
				createUiDelegate(base.gameObject);
			}
		});
	}
}
