using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public class Bullet : MonoBehaviour
{
	public float speed;

	public float damageAmount = 5f;

	public float selfDestructTime = 5f;

	private Rigidbody m_Rigidbody;

	private Transform m_Transform;

	private void Awake()
	{
		m_Rigidbody = GetComponent<Rigidbody>();
		m_Transform = base.transform;
		Invoke("SelfDestruct", selfDestructTime);
	}

	private void Update()
	{
		m_Rigidbody.MovePosition(m_Rigidbody.position + speed * m_Transform.forward * Time.deltaTime);
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.GetComponent(typeof(IDamageable)) is IDamageable damageable)
		{
			damageable.Damage(damageAmount);
			Object.Destroy(base.gameObject);
		}
	}

	private void SelfDestruct()
	{
		Object.Destroy(base.gameObject);
	}
}
