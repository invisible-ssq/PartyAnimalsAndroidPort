using Recreate.ObjectPool;
using UnityEngine;

namespace Recreate.Scripts.Weapon;

public class FreezingGunAttackOffline : WeaponAttackOffline<WeaponFreezingGun>
{
	public string freezingGunReloadSound;

	private Rigidbody m_Rigidbody;

	protected override void Start()
	{
		base.Start();
		m_Rigidbody = GetComponent<Rigidbody>();
		if (!BoltNetwork.isClient)
		{
			PoolManager.singleton.Prepare(m_Weapon.freezingBulletPrefab, "weapon");
		}
	}

	public override void OnAttackInvoked()
	{
		GameObject gameObject = PoolManager.singleton.Get(m_Weapon.freezingBulletPrefab, "weapon");
		m_WeaponController.CastProjectile(gameObject.GetComponent<WeaponProjectile>());
		m_WeaponController.PlayWeaponAnimation();
		PlayReloadSound();
	}

	public void PlayReloadSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(freezingGunReloadSound, m_Rigidbody.transform, m_Rigidbody);
		}
	}
}
