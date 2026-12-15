using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OnlineGameListLoading : MonoBehaviour
{
	private Image m_Icon;

	private float m_AnimationTime = 0.15f;

	private void Awake()
	{
		m_Icon = GetComponent<Image>();
	}

	private void Update()
	{
		base.transform.Rotate(0f, 0f, -2f);
	}

	public void FadeIn()
	{
		m_Icon.DOFade(1f, m_AnimationTime);
	}

	public void FadeOut(Action onComplete)
	{
		m_Icon.DOFade(0f, m_AnimationTime).OnComplete(delegate
		{
			onComplete();
		});
	}
}
