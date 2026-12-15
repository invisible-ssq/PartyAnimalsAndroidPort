using UnityEngine;

public class GummyScaleChange : MonoBehaviour
{
	public GameObject GummyStart;

	public GameObject GummyEnds;

	private float m_GummyLength;

	private Transform m_SelfTransform;

	private Transform m_GummyStartTransform;

	private Transform m_GummyEndTransform;

	private void Awake()
	{
		m_SelfTransform = GetComponent<Transform>();
		m_GummyStartTransform = GummyStart.GetComponent<Transform>();
		m_GummyEndTransform = GummyEnds.GetComponent<Transform>();
	}

	private void Start()
	{
		if (m_GummyStartTransform != null && m_GummyEndTransform != null)
		{
			m_GummyLength = Vector3.Magnitude(m_GummyStartTransform.position - m_GummyEndTransform.position);
		}
	}

	private void FixedUpdate()
	{
		if (!(m_GummyStartTransform == null) && !(m_GummyEndTransform == null))
		{
			float num = Mathf.Max(Vector3.Distance(m_GummyStartTransform.position, m_GummyEndTransform.position), 0.001f);
			if (m_GummyLength / num <= 2f)
			{
				m_SelfTransform.localScale = Vector3.one * (m_GummyLength / num);
				m_GummyEndTransform.localScale = Vector3.one * Mathf.Sqrt(m_GummyLength / num);
			}
			else
			{
				m_SelfTransform.localScale = Vector3.one * 2f;
				m_GummyEndTransform.localScale = Vector3.one * Mathf.Sqrt(2f);
			}
		}
	}
}
