using System;
using Bolt;

namespace Network;

public class CommonWeaponObjectState : CommonSceneObjectState
{
	public Action OnAttack
	{
		get
		{
			if (_state is IWeaponState)
			{
				return ((IWeaponState)_state).OnAttack;
			}
			return ((IHPWeaponState)_state).OnAttack;
		}
		set
		{
			if (_state is IWeaponState)
			{
				((IWeaponState)_state).OnAttack = value;
			}
			else
			{
				((IHPWeaponState)_state).OnAttack = value;
			}
		}
	}

	public CommonWeaponObjectState(IState state)
		: base(state)
	{
	}

	public void Attack()
	{
		if (_state is IWeaponState)
		{
			((IWeaponState)_state).Attack();
		}
		else
		{
			((IHPWeaponState)_state).Attack();
		}
	}
}
