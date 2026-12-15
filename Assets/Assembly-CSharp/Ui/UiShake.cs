using UnityEngine;

namespace Ui;

public class UiShake : MonoBehaviour
{
	[SerializeField]
	private float m_Intensity = 3f;

	[SerializeField]
	private float m_Duration = 0.3f;

	private float m_StartTime;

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
			Vector2 vector = Random.insideUnitCircle * m_Intensity;
			m_Transform.localPosition = new Vector3(m_OriginPosition.x + vector.x, m_OriginPosition.y + vector.y, m_OriginPosition.z);
			if (Time.time - m_StartTime > m_Duration)
			{
				m_IsInShake = false;
				m_Transform.localPosition = m_OriginPosition;
			}
		}
	}

	public void Shake()
	{
		if (!(m_Transform == null))
		{
			m_StartTime = Time.time;
			if (!m_IsInShake)
			{
				m_OriginPosition = m_Transform.localPosition;
			}
			m_IsInShake = true;
		}
	}
}
