using UnityEngine;

public class IchibanPoisonContextWrapper : MonoBehaviour
{
	private PoisonSpawner m_PoisonSpawner;

	private void Start()
	{
		m_PoisonSpawner = GetComponent<PoisonSpawner>();
	}

	private void Update()
	{
		base.transform.position = m_PoisonSpawner.center;
		base.transform.localScale = Vector3.one * (m_PoisonSpawner.radius - 5f);
	}
}
