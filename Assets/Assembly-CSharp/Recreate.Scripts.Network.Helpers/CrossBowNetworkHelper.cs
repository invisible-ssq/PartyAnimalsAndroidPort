using Recreate.ObjectPool;
using UnityEngine;

namespace Recreate.Scripts.Network.Helpers;

public class CrossBowNetworkHelper : AttackEffectNetworkHelper
{
	public string crossBowReloadSound;

	private WeaponCrossBow m_CrossBow;

	private Rigidbody m_Rigidbody;

	protected override void Awake()
	{
		base.Awake();
		m_CrossBow = GetComponent<WeaponCrossBow>();
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	protected override void OnAttackServer()
	{
		base.OnAttackServer();
		GameObject gameObject = PoolManager.singleton.Get(m_CrossBow.arrowPrefab, "crossbow");
		m_Weapon.CastProjectile(gameObject.GetComponent<WeaponProjectile>());
		m_Weapon.PlayWeaponAnimation();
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
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(crossBowReloadSound, m_Rigidbody.transform, m_Rigidbody);
		}
	}
}
