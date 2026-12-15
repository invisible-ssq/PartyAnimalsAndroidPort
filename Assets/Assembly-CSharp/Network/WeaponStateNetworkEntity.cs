using UnityEngine;

namespace Network;

[DisallowMultipleComponent]
public class WeaponStateNetworkEntity : MonoBehaviour
{
	private const float kDiatanceThreshold = 2f;

	private WeaponState m_WeaponState;

	private Rigidbody[] m_Rigidbodys;

	private Transform m_SelfTransform;

	private BaseSceneConfig m_SceneConfig;

	private Collider[] m_AllColliders;

	private bool m_IsInRecyclePosLastFrame = false;

	private void Awake()
	{
		m_WeaponState = GetComponent<WeaponState>();
		m_Rigidbodys = GetComponentsInChildren<Rigidbody>();
		if (m_Rigidbodys != null && m_Rigidbodys.Length != 0)
		{
			m_SelfTransform = m_Rigidbodys[0].transform;
		}
		else
		{
			m_SelfTransform = GetComponent<Transform>();
		}
		m_AllColliders = GetComponentsInChildren<Collider>();
	}

	private void Start()
	{
		m_IsInRecyclePosLastFrame = IsInRecyclePos();
		if (m_IsInRecyclePosLastFrame)
		{
			m_WeaponState.SetRgbKinematicAtRecyclePos(isKinematic: true);
			EnableAllColliders(enable: false);
		}
	}

	private void Update()
	{
		bool flag = IsInRecyclePos();
		if (flag && !m_IsInRecyclePosLastFrame)
		{
			m_WeaponState.SetRgbKinematicAtRecyclePos(isKinematic: true);
			EnableAllColliders(enable: false);
		}
		else if (!flag && m_IsInRecyclePosLastFrame)
		{
			m_WeaponState.SetRgbKinematicAtRecyclePos(isKinematic: false);
			EnableAllColliders(enable: true);
		}
		m_IsInRecyclePosLastFrame = flag;
	}

	private bool IsInRecyclePos()
	{
		if (m_SceneConfig == null && SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton != null)
		{
			m_SceneConfig = SingletonMonoBehaviour<BaseSceneConfigGetter>.singleton.baseSceneConfig;
		}
		if (m_SelfTransform == null || m_SceneConfig == null)
		{
			return true;
		}
		return Vector3.SqrMagnitude(m_SelfTransform.position - m_SceneConfig.recycleWeaponPosition) <= 2f;
	}

	private void EnableAllColliders(bool enable)
	{
		Collider[] allColliders = m_AllColliders;
		foreach (Collider collider in allColliders)
		{
			collider.enabled = enable;
		}
	}
}
