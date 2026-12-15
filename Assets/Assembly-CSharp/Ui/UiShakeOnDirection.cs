using UnityEngine;

namespace Ui;

public class UiShakeOnDirection : MonoBehaviour
{
	[SerializeField]
	private float m_Intensity = 3f;

	[SerializeField]
	private float m_Duration = 0.3f;

	[SerializeField]
	private Vector3 m_Direction = Vector3.zero;

	[SerializeField]
	private AnimationCurve m_Curve;

	private float m_RunningTime;

	private bool m_IsInShake;

	private Vector3 m_OriginPosition;

	private RectTransform m_Transform;

	private void Start()
	{
		m_Transform = base.transform as RectTransform;
	}

	private void Update()
	{
		if (m_IsInShake)
		{
			Vector2 vector = m_Curve.Evaluate(m_RunningTime / m_Duration) * m_Direction * m_Intensity;
			m_Transform.localPosition = new Vector3(m_OriginPosition.x + vector.x, m_OriginPosition.y + vector.y, m_OriginPosition.z);
			if (m_RunningTime > m_Duration)
			{
				m_IsInShake = false;
				m_Transform.localPosition = m_OriginPosition;
			}
			m_RunningTime += Time.deltaTime;
		}
	}

	public void Shake()
	{
		if (!(m_Transform == null))
		{
			m_RunningTime = 0f;
			if (!m_IsInShake)
			{
				m_OriginPosition = m_Transform.localPosition;
			}
			m_IsInShake = true;
		}
	}
}
