using Network;
using Recreate.Scripts.Network.DeJitter;
using Recreate.Scripts.Network.Helpers;

namespace Recreate.Scripts.Network.Entities;

public class DetachedWeaponNetworkEntity : DetachedBaseNetworkEntity
{
	private CommonWeaponObjectState m_WeaponState;

	private AttackEffectNetworkHelper m_WeaponHelper;

	private DeJitterBuffer<int> m_AttackBuf;

	private int m_AttackCountLatest = 0;

	private int m_AttackCountDelayed = 0;

	protected override void Awake()
	{
		base.Awake();
		AutoCreateSingleton<DetachedWeaponNetworkEntityManager>.singleton.AddDetachedWeaponNetworkEntity(this);
	}

	public void FixedUpdateClientLogic()
	{
		int attackCountDelayed = m_AttackCountDelayed;
		m_AttackCountDelayed = m_AttackBuf.CalcValueInFixedUpdate(m_AttackCountLatest);
		if (m_AttackCountDelayed != attackCountDelayed && m_WeaponHelper != null)
		{
			m_WeaponHelper.OnAttackInvoked();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AutoCreateSingleton<DetachedWeaponNetworkEntityManager>.singleton.RemoveDetachedWeaponNetworkEntity(this);
	}

	public override void Attached()
	{
		base.Attached();
		m_WeaponState = new CommonWeaponObjectState(base.state);
		if (BoltNetwork.isClient)
		{
			m_AttackBuf = new DeJitterBuffer<int>(m_AttackCountLatest, base.name);
			m_WeaponState.OnAttack = OnAttackClient;
		}
	}

	protected override void OnMateFoundOnClient()
	{
		m_WeaponHelper = base.mate.GetComponent<AttackEffectNetworkHelper>();
		base.helper = m_WeaponHelper;
	}

	protected virtual void OnAttackClient()
	{
		m_AttackCountLatest++;
	}

	public void OnAttackServer()
	{
		m_WeaponState.Attack();
	}
}
