using Recreate.ObjectPool;
using Recreate.Scripts.Weapon;
using UnityEngine;

public class CrossBowAttackOffline : WeaponAttackOffline<WeaponCrossBow>
{
	public string crossBowReloadSound;

	private Rigidbody m_Rigidbody;

	protected override void Start()
	{
		base.Start();
		m_Rigidbody = GetComponent<Rigidbody>();
		if (!BoltNetwork.isClient)
		{
			PoolManager.singleton.Prepare(m_Weapon.arrowPrefab, "crossbow");
		}
	}

	public override void OnAttackInvoked()
	{
		GameObject gameObject = PoolManager.singleton.Get(m_Weapon.arrowPrefab, "crossbow");
		m_WeaponController.CastProjectile(gameObject.GetComponent<WeaponProjectile>());
		m_WeaponController.PlayWeaponAnimation();
		PlayReloadSound();
	}

	public void PlayReloadSound()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(crossBowReloadSound, m_Rigidbody.transform, m_Rigidbody);
		}
	}
}
