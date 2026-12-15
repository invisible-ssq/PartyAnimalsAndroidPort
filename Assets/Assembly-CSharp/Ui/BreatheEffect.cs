using DG.Tweening;
using UnityEngine;

namespace Ui;

public class BreatheEffect : MonoBehaviour
{
	public Vector2 breatheOffsetMax = new Vector2(24f, 24f);

	public Vector2 breatheOffsetMin = new Vector2(16f, 16f);

	public float firstExpandTime = 0.4f;

	public float expandTime = 1f;

	public float shrinkTime = 0.8f;

	public float lastShrinkTime = 0.4f;

	public float radiusOffsetMax = 0f;

	public float radiusOffsetMin = 0f;

	private Sequence m_HoverLeftSequence;

	private RectTransform m_RectTransform;

	private UniformModifier m_UniformModifier;

	private Vector2 m_OriSize;

	private float m_OriRadius;

	private void Awake()
	{
		m_RectTransform = GetComponent<RectTransform>();
		m_UniformModifier = GetComponent<UniformModifier>();
		if (m_UniformModifier != null)
		{
			m_OriRadius = m_UniformModifier.Radius;
		}
		m_OriSize = m_RectTransform.sizeDelta;
	}

	private void OnDestroy()
	{
		KillAllHoverAnim();
	}

	public void StartEffect()
	{
		KillAllHoverAnim();
		m_HoverLeftSequence = DOTween.Sequence();
		if (!(m_RectTransform != null))
		{
			return;
		}
		m_HoverLeftSequence.Append(m_RectTransform.DOSizeDelta(m_OriSize + breatheOffsetMax, firstExpandTime));
		if (m_UniformModifier != null && m_UniformModifier.Radius != m_OriRadius + radiusOffsetMax)
		{
			m_HoverLeftSequence.Join(DOTween.To(() => m_UniformModifier.Radius, delegate(float x)
			{
				m_UniformModifier.Radius = x;
			}, m_OriRadius + radiusOffsetMax, firstExpandTime));
		}
		m_HoverLeftSequence.SetEase(Ease.OutQuart);
		m_HoverLeftSequence.OnComplete(delegate
		{
			if (m_RectTransform != null)
			{
				m_HoverLeftSequence = DOTween.Sequence();
				m_HoverLeftSequence.Append(m_RectTransform.DOSizeDelta(m_OriSize + breatheOffsetMin, shrinkTime));
				if (m_UniformModifier != null && radiusOffsetMin != 0f)
				{
					m_HoverLeftSequence.Join(DOTween.To(() => m_UniformModifier.Radius, delegate(float x)
					{
						m_UniformModifier.Radius = x;
					}, m_OriRadius + radiusOffsetMin, shrinkTime));
				}
				m_HoverLeftSequence.Append(m_RectTransform.DOSizeDelta(m_OriSize + breatheOffsetMax, expandTime));
				if (m_UniformModifier != null && radiusOffsetMax != 0f)
				{
					m_HoverLeftSequence.Join(DOTween.To(() => m_UniformModifier.Radius, delegate(float x)
					{
						m_UniformModifier.Radius = x;
					}, m_OriRadius + radiusOffsetMax, expandTime));
				}
				m_HoverLeftSequence.SetEase(Ease.InOutQuad);
				m_HoverLeftSequence.SetLoops(-1);
			}
		});
	}

	public void PauseEffect()
	{
		if (m_HoverLeftSequence != null && m_HoverLeftSequence.active)
		{
			m_HoverLeftSequence.Pause();
		}
	}

	public void ContinueEffect()
	{
		if (m_HoverLeftSequence != null && m_HoverLeftSequence.active)
		{
			m_HoverLeftSequence.Play();
		}
		else
		{
			StartEffect();
		}
	}

	public void StopEffect(bool isDirect)
	{
		KillAllHoverAnim();
		if (!(m_RectTransform != null))
		{
			return;
		}
		if (isDirect)
		{
			m_RectTransform.sizeDelta = m_OriSize;
			return;
		}
		m_HoverLeftSequence = DOTween.Sequence();
		m_HoverLeftSequence.Append(m_RectTransform.DOSizeDelta(m_OriSize, lastShrinkTime));
		if (m_UniformModifier != null && m_UniformModifier.Radius != m_OriRadius)
		{
			m_HoverLeftSequence.Join(DOTween.To(() => m_UniformModifier.Radius, delegate(float x)
			{
				m_UniformModifier.Radius = x;
			}, m_OriRadius, lastShrinkTime));
		}
		m_HoverLeftSequence.SetEase(Ease.OutQuart);
		m_HoverLeftSequence.OnComplete(delegate
		{
			m_HoverLeftSequence = null;
		});
	}

	protected void KillAllHoverAnim()
	{
		HelperUtil.KillTween(m_HoverLeftSequence);
	}
}
