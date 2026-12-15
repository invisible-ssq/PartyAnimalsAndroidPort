using UnityEngine;

[DisallowMultipleComponent]
public class WeaponRecycleMonitorNetworkEntity : BaseRecycleMonitorNetworkEntity
{
	private WeaponState m_WeaponState;

	protected override void Start()
	{
		base.Start();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient && GetComponentInChildren<WeaponTopBoneTransform>() != null)
		{
			GetComponentInChildren<WeaponTopBoneTransform>().syncRigidbodyTransform = false;
		}
		m_WeaponState = GetComponent<WeaponState>();
	}

	protected override void OnStartDissolveEffect()
	{
		m_WeaponState.isInUse = false;
		m_WeaponState.SetRigidBodiesToKinematic(isKinematic: false);
	}

	protected override void OnFinishDissolveEffect()
	{
		m_WeaponState.SetRigidBodiesToKinematic(isKinematic: true);
		WeaponController component = GetComponent<WeaponController>();
		if (component != null)
		{
			component.SetPosition(m_FollowTarget.transform.position);
			component.SetRotation(m_FollowTarget.transform.rotation);
		}
	}

	protected override void OnStartFormUpEffect()
	{
		m_WeaponState.isInUse = true;
	}
}
