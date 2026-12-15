using UnityEngine;

namespace MyDebug;

public class Pulse : MonoBehaviour
{
	private Rigidbody m_Rigidbody;

	private void Awake()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
		if (m_Rigidbody == null)
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		if (Time.frameCount % 180 == 0)
		{
			m_Rigidbody.AddForce(0f, m_Rigidbody.mass * 10f, 0f, ForceMode.Impulse);
		}
	}
}
