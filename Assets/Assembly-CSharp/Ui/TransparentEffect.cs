using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class TransparentEffect : MonoBehaviour
{
	private Image m_Image;

	private Tween m_Tween;

	private void Awake()
	{
		m_Image = GetComponent<Image>();
	}

	public void FadeIn(float time)
	{
		KillPreviousFade();
		if (m_Image != null)
		{
			if (time <= 0f)
			{
				Color color = m_Image.color;
				color.a = 1f;
				m_Image.color = color;
			}
			else
			{
				m_Tween = m_Image.DOFade(1f, time);
			}
		}
	}

	public void FadeOut(float time)
	{
		KillPreviousFade();
		if (m_Image != null)
		{
			if (time <= 0f)
			{
				Color color = m_Image.color;
				color.a = 0f;
				m_Image.color = color;
			}
			else
			{
				m_Tween = m_Image.DOFade(0f, time);
			}
		}
	}

	private void KillPreviousFade()
	{
		HelperUtil.KillTween(m_Tween);
	}
}
