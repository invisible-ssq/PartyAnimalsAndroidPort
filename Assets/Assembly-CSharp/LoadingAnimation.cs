using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.ProceduralImage;

public class LoadingAnimation : MonoBehaviour
{
	public bool autoStart;

	public float halfTime;

	public float delay;

	public float fadeTime;

	private Transform m_CircleTrans;

	private Transform m_StartTrans;

	private Transform m_EndTrans;

	private ProceduralImage m_Circle;

	private Sequence m_SmallCircleRotate;

	private Sequence m_BigCircleFill;

	private Sequence m_RootRotate_1;

	private Sequence m_RootRotate_2;

	private Sequence m_RootRotate_3;

	private Sequence m_RootRotate_4;

	private Action m_LoadingAnimationComplete;

	private CanvasGroup m_CanvasGroup;

	private void Awake()
	{
		m_CanvasGroup = base.transform.parent.GetComponent<CanvasGroup>();
		m_CircleTrans = base.transform.Find("Circle");
		m_StartTrans = base.transform.Find("Start");
		m_EndTrans = base.transform.Find("End");
		m_Circle = m_CircleTrans.GetComponent<ProceduralImage>();
		m_Circle.fillClockwise = true;
		m_LoadingAnimationComplete = (Action)Delegate.Combine(m_LoadingAnimationComplete, new Action(StartLoadingAnimation));
		m_CanvasGroup.DOFade(1f, 0f);
		if (autoStart)
		{
			StartLoadingAnimation();
		}
	}

	private void OnDestroy()
	{
		KillAllAnimation();
	}

	public void FadeIn()
	{
		m_CanvasGroup.DOFade(1f, fadeTime);
	}

	public void FadeOut(Action onComplete)
	{
		m_CanvasGroup.DOFade(0f, fadeTime).OnComplete(delegate
		{
			KillAllAnimation();
			ResetAnim();
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	public void KillAllAnimation()
	{
		if (m_RootRotate_1 != null && m_RootRotate_1.active)
		{
			m_RootRotate_1.Kill();
			m_RootRotate_1 = null;
		}
		else if (m_RootRotate_2 != null && m_RootRotate_2.active)
		{
			m_RootRotate_2.Kill();
			m_RootRotate_2 = null;
		}
		else if (m_RootRotate_3 != null && m_RootRotate_3.active)
		{
			m_RootRotate_3.Kill();
			m_RootRotate_3 = null;
		}
		else if (m_RootRotate_4 != null && m_RootRotate_4.active)
		{
			m_RootRotate_4.Kill();
			m_RootRotate_4 = null;
		}
		else if (m_SmallCircleRotate != null && m_SmallCircleRotate.active)
		{
			m_SmallCircleRotate.Kill();
			m_SmallCircleRotate = null;
		}
		else if (m_BigCircleFill != null && m_BigCircleFill.active)
		{
			m_BigCircleFill.Kill();
			m_BigCircleFill = null;
		}
	}

	public void StartLoadingAnimation()
	{
		KillAllAnimation();
		float rotateTime = halfTime * 2f + delay;
		base.transform.localRotation = Quaternion.identity;
		m_RootRotate_1 = DOTween.Sequence();
		m_RootRotate_1.Append(base.transform.DOLocalRotate(new Vector3(0f, 0f, -180f), rotateTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		m_RootRotate_1.Join(GenerateSmallCircleRotateSequence());
		m_RootRotate_1.Join(GenerateBigCircleFillSequence());
		m_RootRotate_1.OnComplete(delegate
		{
			if (base.transform != null)
			{
				base.transform.localRotation *= Quaternion.Euler(0f, 0f, 90f);
				m_RootRotate_2 = DOTween.Sequence();
				m_RootRotate_2.Append(base.transform.DOLocalRotate(new Vector3(0f, 0f, -180f), rotateTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
				m_RootRotate_2.Join(GenerateSmallCircleRotateSequence());
				m_RootRotate_2.Join(GenerateBigCircleFillSequence());
				m_RootRotate_2.OnComplete(delegate
				{
					if (base.transform != null)
					{
						base.transform.localRotation *= Quaternion.Euler(0f, 0f, 90f);
						m_RootRotate_3 = DOTween.Sequence();
						m_RootRotate_3.Append(base.transform.DOLocalRotate(new Vector3(0f, 0f, -180f), rotateTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
						m_RootRotate_3.Join(GenerateSmallCircleRotateSequence());
						m_RootRotate_3.Join(GenerateBigCircleFillSequence());
						m_RootRotate_3.OnComplete(delegate
						{
							if (base.transform != null)
							{
								base.transform.localRotation *= Quaternion.Euler(0f, 0f, 90f);
								m_RootRotate_4 = DOTween.Sequence();
								m_RootRotate_4.Append(base.transform.DOLocalRotate(new Vector3(0f, 0f, -180f), rotateTime, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
								m_RootRotate_4.Join(GenerateSmallCircleRotateSequence());
								m_RootRotate_4.Join(GenerateBigCircleFillSequence());
								m_RootRotate_4.OnComplete(delegate
								{
									if (base.transform != null)
									{
										base.transform.localRotation *= Quaternion.Euler(0f, 0f, 90f);
										m_StartTrans.localRotation = Quaternion.identity;
										m_EndTrans.localRotation = Quaternion.identity;
										if (m_LoadingAnimationComplete != null)
										{
											m_LoadingAnimationComplete();
										}
									}
								});
							}
						});
					}
				});
			}
		});
	}

	private void ResetAnim()
	{
		base.transform.localRotation = Quaternion.identity;
		m_StartTrans.localRotation = Quaternion.identity;
		m_EndTrans.localRotation = Quaternion.identity;
		m_CircleTrans.localRotation = Quaternion.identity;
		m_Circle.fillAmount = 0f;
		m_Circle.fillClockwise = true;
	}

	private Sequence GenerateSmallCircleRotateSequence()
	{
		m_StartTrans.localRotation = Quaternion.identity;
		m_EndTrans.localRotation = Quaternion.identity;
		m_SmallCircleRotate = DOTween.Sequence();
		m_SmallCircleRotate.SetRecyclable(recyclable: true);
		m_SmallCircleRotate.Append(m_StartTrans.DOLocalRotate(new Vector3(0f, 0f, -270f), halfTime, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuart));
		m_SmallCircleRotate.SetDelay(delay);
		m_SmallCircleRotate.Append(m_EndTrans.DOLocalRotate(new Vector3(0f, 0f, -270f), halfTime, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuart));
		return m_SmallCircleRotate;
	}

	private Sequence GenerateBigCircleFillSequence()
	{
		m_Circle.fillAmount = 0f;
		m_Circle.fillClockwise = true;
		m_CircleTrans.localRotation = Quaternion.identity;
		m_BigCircleFill = DOTween.Sequence();
		m_BigCircleFill.Append(m_Circle.DOFillAmount(0.75f, halfTime).SetEase(Ease.InOutQuart)).AppendCallback(ChangeClockWise);
		m_BigCircleFill.SetDelay(delay);
		m_BigCircleFill.Append(m_Circle.DOFillAmount(0f, halfTime).SetEase(Ease.InOutQuart)).AppendCallback(ChangeClockWise);
		return m_BigCircleFill;
	}

	private void ChangeClockWise()
	{
		if (!(m_Circle == null) && !(m_CircleTrans == null))
		{
			bool fillClockwise = m_Circle.fillClockwise;
			fillClockwise = !fillClockwise;
			m_Circle.fillClockwise = fillClockwise;
			m_CircleTrans.localRotation = Quaternion.Euler(fillClockwise ? new Vector3(0f, 0f, 0f) : new Vector3(0f, 0f, 90f));
		}
	}
}
