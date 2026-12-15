using Recreate.ObjectPool;
using UnityEngine;

namespace Recreate.Scripts.Network.Helpers;

public class FreezingGunNetworkHelper : AttackEffectNetworkHelper
{
	public string freezingGunReloadSound;

	private WeaponFreezingGun m_FreezingGun;

	private Rigidbody m_Rigidbody;

	protected override void Awake()
	{
		base.Awake();
		m_FreezingGun = GetComponent<WeaponFreezingGun>();
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	protected override void OnAttackServer()
	{
		base.OnAttackServer();
		GameObject gameObject = PoolManager.singleton.Get(m_FreezingGun.freezingBulletPrefab, "weapon");
		m_Weapon.CastProjectile(gameObject.GetComponent<WeaponProjectile>());
	}

	protected override void OnAttackClient()
	{
		base.OnAttackClient();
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
