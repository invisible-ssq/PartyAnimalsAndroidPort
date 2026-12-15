using UnityEngine;

public class DynamicBoneSharedCollider : MonoBehaviour
{
	private SphereCollider m_sharedCollider;

	public SphereCollider sharedCollider
	{
		get
		{
			if (m_sharedCollider == null)
			{
				m_sharedCollider = base.gameObject.AddComponent<SphereCollider>();
				m_sharedCollider.enabled = false;
			}
			return m_sharedCollider;
		}
	}

	private void Awake()
	{
		m_sharedCollider = base.gameObject.AddComponent<SphereCollider>();
		m_sharedCollider.enabled = false;
	}
}
