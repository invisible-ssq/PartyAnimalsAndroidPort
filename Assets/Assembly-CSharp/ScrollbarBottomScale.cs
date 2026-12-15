using UnityEngine;

public class ScrollbarBottomScale : MonoBehaviour
{
	private Transform m_ParentTrans;

	private Vector3 m_OriginScale;

	private void Start()
	{
		m_ParentTrans = base.transform.parent;
		m_OriginScale = base.transform.localScale;
	}

	private void Update()
	{
		base.transform.localScale = new Vector3(m_OriginScale.x, 1f / (m_ParentTrans.localScale.y / 10000f), m_OriginScale.z);
	}
}
