using DG.Tweening;

namespace Ui;

public class BlurOutAnimation : UiHideBaseAnimation
{
	public int slideAnimationIndex = 1;

	private Ease m_SlideBlurEase = Ease.InOutQuad;

	private float m_SlideOutBlurTweenTime = 0.25f;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Blur;
		if (slideAnimationIndex == 1)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase;
			m_SlideOutBlurTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBlurTweenTime;
		}
		else if (slideAnimationIndex == 2)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase2;
			m_SlideOutBlurTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideOutBlurTweenTime2;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddBlurInfoData(base.gameObject);
	}

	public override float GetAnimationTime()
	{
		return m_SlideOutBlurTweenTime;
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			mySequence.Append(DOTween.To(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.GetBlurValue(base.gameObject), delegate(float x)
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.SetBlurValue(base.gameObject, x);
			}, 0f, m_SlideOutBlurTweenTime).SetEase(m_SlideBlurEase).OnComplete(delegate
			{
				SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveBlurInfoData(base.gameObject);
			}));
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveBlurInfoData(base.gameObject);
		}
	}
}
