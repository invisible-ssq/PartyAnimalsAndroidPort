using Character;

namespace RecreateMLAgents;

public class HitEnemyUtil : PhysicCharacterController.IHitSomeoneCallback
{
	public delegate void OnHitSomeoneDelegate(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage);

	public OnHitSomeoneDelegate onHitSomeoneDelegate { get; set; }

	public MainController selfMainController { get; set; }

	public void AddCallback()
	{
		PhysicCharacterController component = selfMainController.GetComponent<PhysicCharacterController>();
		component.AddHitSomeoneCallBack(this);
	}

	public void RemoveCallback()
	{
		if (selfMainController != null)
		{
			PhysicCharacterController component = selfMainController.GetComponent<PhysicCharacterController>();
			component.RemoveHitSomeoneCallBack(this);
		}
	}

	void PhysicCharacterController.IHitSomeoneCallback.OnHitSomeone(PhysicCharacterController attackerPcc, PhysicCharacterController victimPcc, AttackType attackType, float dizzyDamage, float healthDamage)
	{
		onHitSomeoneDelegate?.Invoke(attackerPcc, victimPcc, attackType, dizzyDamage, healthDamage);
	}
}
