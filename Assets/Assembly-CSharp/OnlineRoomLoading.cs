using System;
using DG.Tweening;
using UnityEngine;

public class OnlineRoomLoading : MonoBehaviour
{
	public float fadeTime;

	private CanvasGroup m_CanvasGroup;

	private Tweener m_Fade;

	private void Awake()
	{
		m_CanvasGroup = base.transform.parent.GetComponent<CanvasGroup>();
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Fade);
	}

	public void FadeIn()
	{
		HelperUtil.KillTween(m_Fade);
		m_Fade = m_CanvasGroup.DOFade(1f, fadeTime);
	}

	public void FadeOut(Action onComplete)
	{
		HelperUtil.KillTween(m_Fade);
		m_Fade = m_CanvasGroup.DOFade(0f, fadeTime).OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}
}
