using Recreate.ObjectPool;
using UnityEngine;

namespace Recreate.Scripts.Network.Helpers;

public class TaserNetworkHelper : AttackEffectNetworkHelper
{
	public string taserReloadSoundId;

	private WeaponTaser m_Taser;

	private Rigidbody m_Rigidbody;

	protected override void Awake()
	{
		base.Awake();
		m_Taser = GetComponent<WeaponTaser>();
		m_Rigidbody = GetComponent<Rigidbody>();
	}

	protected override void OnAttackServer()
	{
		base.OnAttackServer();
		GameObject gameObject = PoolManager.singleton.Get(m_Taser.pinPrefab, "weapon");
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
			SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShotFollow(taserReloadSoundId, m_Rigidbody.transform, m_Rigidbody);
		}
	}
}
