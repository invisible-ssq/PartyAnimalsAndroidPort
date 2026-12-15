using Bolt;
using Recreate.Scripts.Network.Entities;
using Replay;

namespace Recreate.Scripts.Network.Helpers;

public class AttackEffectNetworkHelper : BaseNetworkHelper, WeaponController.IAttackInvokeCallback
{
	public delegate void AttackOnClientDelegate();

	public AttackOnClientDelegate attackOnClientDelegate;

	protected WeaponController m_Weapon;

	private DetachedWeaponNetworkEntity m_WeaponNetworkEntity;

	protected override PrefabId prefabId => BoltPrefabs.DetachedWeaponNetworkEntity;

	protected override void OnDetachedEntityInstantiate()
	{
		m_WeaponNetworkEntity = (DetachedWeaponNetworkEntity)base.entity;
	}

	protected override void Start()
	{
		base.Start();
		m_Weapon = GetComponent<WeaponController>();
		m_Weapon.AddAttackInvokeCallback(this);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
		{
			WeaponTopBoneTransform componentInChildren = GetComponentInChildren<WeaponTopBoneTransform>();
			if (componentInChildren != null)
			{
				componentInChildren.syncRigidbodyTransform = false;
			}
		}
	}

	public void OnAttackInvoked()
	{
		if (BoltNetwork.isServer)
		{
			OnAttackServer();
		}
		else if (BoltNetwork.isClient && !SingletonMonoBehaviour<ReplayManager>.singleton.isReplaying)
		{
			OnAttackClient();
		}
	}

	protected virtual void OnAttackServer()
	{
		if (m_WeaponNetworkEntity != null)
		{
			m_WeaponNetworkEntity.OnAttackServer();
		}
	}

	protected virtual void OnAttackClient()
	{
		if (attackOnClientDelegate != null)
		{
			attackOnClientDelegate();
		}
		else
		{
			m_Weapon.PlayWeaponAnimation();
		}
	}
}
