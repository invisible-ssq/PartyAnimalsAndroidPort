using Recreate.ObjectPool;
using UnityEngine;

namespace Recreate.Scripts.Weapon;

public class TaserAttackOffline : WeaponAttackOffline<WeaponTaser>
{
	public string taserReloadSoundId;

	private Rigidbody m_Rigidbody;

	protected override void Start()
	{
		base.Start();
		m_Rigidbody = GetComponent<Rigidbody>();
		if (!BoltNetwork.isClient)
		{
			PoolManager.singleton.Prepare(m_Weapon.pinPrefab, "weapon");
		}
	}

	public override void OnAttackInvoked()
	{
		GameObject gameObject = PoolManager.singleton.Get(m_Weapon.pinPrefab, "weapon");
		m_WeaponController.CastProjectile(gameObject.GetComponent<WeaponProjectile>());
		m_WeaponController.PlayWeaponAnimation();
		PlayReloadSound();
	}

	public void PlayReloadSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(taserReloadSoundId, m_Rigidbody.transform, m_Rigidbody);
		}
	}
}
