using UnityEngine;

namespace Recreate.Scripts.Weapon;

public abstract class WeaponAttackOffline<T> : MonoBehaviour, WeaponController.IAttackInvokeCallback where T : global::Weapon
{
	protected WeaponController m_WeaponController;

	protected T m_Weapon;

	private void Awake()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			Object.Destroy(this);
		}
		m_WeaponController = GetComponent<WeaponController>();
		m_Weapon = GetComponent<T>();
	}

	protected virtual void Start()
	{
		if (m_WeaponController != null)
		{
			m_WeaponController.AddAttackInvokeCallback(this);
		}
	}

	protected virtual void OnDestroy()
	{
		if (m_WeaponController != null)
		{
			m_WeaponController.RemoveAttackInvokeCallback(this);
		}
	}

	public abstract void OnAttackInvoked();
}
