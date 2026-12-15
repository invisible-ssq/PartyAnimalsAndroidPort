using DG.Tweening;

namespace Ui;

public class BlurInAnimation : UiShowBaseAnimation
{
	public int slideAnimationIndex = 1;

	private Ease m_SlideBlurEase = Ease.InOutQuad;

	private float m_SlideInBlurTweenTime = 0.25f;

	protected override void Awake()
	{
		base.Awake();
		base.uiAnimationType = UiAnimationType.Blur;
		if (slideAnimationIndex == 1)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase;
			m_SlideInBlurTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBlurTweenTime;
		}
		else if (slideAnimationIndex == 2)
		{
			m_SlideBlurEase = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideBlurEase2;
			m_SlideInBlurTweenTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.slideInBlurTweenTime2;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.AddBlurInfoData(base.gameObject);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.RemoveBlurInfoData(base.gameObject);
		}
	}

	protected override void AddAnimationFunc(Sequence mySequence)
	{
		mySequence.Append(DOTween.To(() => SingletonMonoBehaviour<StaticGameInfo>.singleton.GetBlurValue(base.gameObject), delegate(float x)
		{
			SingletonMonoBehaviour<StaticGameInfo>.singleton.SetBlurValue(base.gameObject, x);
		}, 1f, m_SlideInBlurTweenTime).SetEase(m_SlideBlurEase));
	}
}
