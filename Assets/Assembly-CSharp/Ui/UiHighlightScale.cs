using UnityEngine;

namespace Ui;

public class UiHighlightScale : MonoBehaviour
{
	public float duration = 0.3f;

	public float intensity = 1f;

	public AnimationCurve curve;

	public Transform target;

	private Vector3 m_InitialScale;

	private float m_AnimationTime;

	private bool m_InAnimation;

	private void Start()
	{
		if (target == null)
		{
			target = base.transform;
		}
		m_InitialScale = target.localScale;
	}

	private void Update()
	{
		if (m_InAnimation)
		{
			m_AnimationTime = Mathf.Clamp(m_AnimationTime, 0f, duration);
			Vector3 localScale = curve.Evaluate(m_AnimationTime / duration) * intensity * m_InitialScale;
			target.localScale = localScale;
			m_AnimationTime += Time.unscaledDeltaTime;
			if (m_AnimationTime > duration)
			{
				m_InAnimation = false;
				target.localScale = m_InitialScale;
			}
		}
	}

	public void StartAnimation()
	{
		m_AnimationTime = 0f;
		m_InAnimation = true;
	}
}
