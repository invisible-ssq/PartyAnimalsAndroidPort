using Recreate.Scripts.Network.Helpers;
using UnityEngine;

namespace Recreate.ObjectPool;

public class ProjectileSimulation : MonoBehaviour, TransNetworkHelper.ILocationCallback
{
	public GameObject prefab;

	public string bundleName;

	private Rigidbody m_Rigidbody;

	private TransNetworkHelper m_TransNetworkHelper;

	private Vector3 m_LastPosition;

	private Quaternion m_LastRotation;

	private Vector3 m_LastVelocity;

	private Vector3 m_LastAngularVelocity;

	private Vector3 m_RecyclePosition = new Vector3(0f, -40f, 0f);

	private Vector3 m_SettedLocation;

	private void Awake()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			base.enabled = false;
			return;
		}
		BaseSceneConfig baseSceneConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton?.baseSceneConfig;
		if (baseSceneConfig != null)
		{
			m_RecyclePosition = baseSceneConfig.recycleWeaponPosition;
		}
		m_Rigidbody = GetComponent<Rigidbody>();
		m_TransNetworkHelper = GetComponent<TransNetworkHelper>();
	}

	private void Start()
	{
		if (BoltNetwork.isClient && m_TransNetworkHelper != null)
		{
			m_TransNetworkHelper.RegisterCallback(this);
		}
	}

	private void FixedUpdate()
	{
		if (!(m_Rigidbody == null))
		{
			m_LastPosition = base.transform.position;
			m_LastRotation = base.transform.rotation;
			m_LastVelocity = m_Rigidbody.velocity;
			m_LastAngularVelocity = m_Rigidbody.angularVelocity;
		}
	}

	private void OnDestroy()
	{
		if (BoltNetwork.isClient && m_TransNetworkHelper != null)
		{
			m_TransNetworkHelper.UnregisterCallback(this);
		}
	}

	public void Create()
	{
		Vector3 velocity = ((m_Rigidbody == null) ? Vector3.zero : m_Rigidbody.velocity);
		Vector3 angularVelocity = ((m_Rigidbody == null) ? Vector3.zero : m_Rigidbody.angularVelocity);
		Create(base.transform.position, base.transform.rotation, velocity, angularVelocity);
	}

	private void Create(Vector3 position, Quaternion rotation, Vector3 velocity, Vector3 angularVelocity)
	{
		GameObject gameObject = PoolManager.singleton.Get(prefab, bundleName);
		if (!(gameObject == null))
		{
			gameObject.transform.position = position;
			gameObject.transform.rotation = rotation;
			Rigidbody component = gameObject.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.velocity = velocity;
				component.angularVelocity = angularVelocity;
			}
		}
	}

	void TransNetworkHelper.ILocationCallback.OnNewLocation(Vector3 position, Quaternion rotation)
	{
		float sqrMagnitude = (position - m_RecyclePosition).sqrMagnitude;
		if (!(sqrMagnitude < 1f) || !((m_SettedLocation - m_RecyclePosition).sqrMagnitude < 1f))
		{
			m_SettedLocation = position;
			if (sqrMagnitude < 1f && (m_LastPosition - m_RecyclePosition).sqrMagnitude > 1f)
			{
				Create(m_LastPosition, m_LastRotation, m_LastVelocity, m_LastAngularVelocity);
			}
		}
	}
}
