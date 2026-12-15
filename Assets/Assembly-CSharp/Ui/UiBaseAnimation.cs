using DG.Tweening;
using UnityEngine;

namespace Ui;

public class UiBaseAnimation : MonoBehaviour
{
	public enum UiAnimationType
	{
		Slide = 2,
		Blur = 4,
		Fade = 8,
		All = 14
	}

	protected Sequence m_Sequence;

	public UiAnimationType uiAnimationType { get; set; }

	protected virtual void Awake()
	{
		Activate();
	}

	protected virtual void OnDestroy()
	{
		Deactivate();
	}

	public virtual float GetAnimationTime()
	{
		return 0f;
	}

	protected virtual void AddAnimationFunc(Sequence mySequence)
	{
	}

	protected virtual void Activate()
	{
	}

	protected virtual void Deactivate()
	{
		StopAnimation();
	}

	public void StopAnimation()
	{
		HelperUtil.KillTween(m_Sequence);
	}
}
