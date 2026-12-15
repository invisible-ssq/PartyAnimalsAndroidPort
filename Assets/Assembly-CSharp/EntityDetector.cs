using Character;
using UnityEngine;

public class EntityDetector : MonoBehaviour
{
	public BoltConnection Connection;

	private Transform m_Target;

	private Transform m_MyTransform;

	private void Awake()
	{
		if (!BoltNetwork.isRunning)
		{
			Object.Destroy(base.gameObject);
		}
		if (BoltNetwork.isServer)
		{
			base.gameObject.GetComponent<Collider>().enabled = true;
		}
		m_MyTransform = base.transform;
	}

	private void Start()
	{
		if (m_Target == null)
		{
			MainController component = base.transform.parent.GetComponent<MainController>();
			if (component != null)
			{
				m_Target = component.skeletonHip;
			}
		}
	}

	private void Update()
	{
		if (m_Target != null)
		{
			m_MyTransform.position = m_Target.position;
			m_MyTransform.rotation = m_Target.rotation;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		OnColliderEnterOrExit(other, isEnter: true);
	}

	private void OnTriggerExit(Collider other)
	{
		OnColliderEnterOrExit(other, isEnter: false);
	}

	private BoltEntity GetEntityFromCollider(Collider collider)
	{
		BoltEntity component = collider.gameObject.GetComponent<BoltEntity>();
		if (component == null && collider.transform.parent != null)
		{
			component = collider.transform.parent.GetComponent<BoltEntity>();
		}
		return component;
	}

	private void OnColliderEnterOrExit(Collider other, bool isEnter)
	{
		BoltEntity entityFromCollider = GetEntityFromCollider(other);
		if (entityFromCollider == null || !entityFromCollider.isAttached || Connection == null)
		{
			return;
		}
		if (entityFromCollider.isSceneObject)
		{
			if (isEnter)
			{
				entityFromCollider.SetScope(Connection, inScope: true);
			}
		}
		else
		{
			entityFromCollider.SetScope(Connection, isEnter);
		}
	}
}
