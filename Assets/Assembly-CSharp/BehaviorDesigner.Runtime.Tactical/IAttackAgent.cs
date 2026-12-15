using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public interface IAttackAgent
{
	float AttackDistance();

	bool CanAttack();

	float AttackAngle();

	void Attack(Vector3 targetPosition);
}
