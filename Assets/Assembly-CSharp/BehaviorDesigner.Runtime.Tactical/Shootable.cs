using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public class Shootable : MonoBehaviour, IAttackAgent
{
	public GameObject bullet;

	public float attackDistance;

	public float repeatAttackDelay;

	public float attackAngle;

	private float lastAttackTime;

	private void Awake()
	{
		lastAttackTime = 0f - repeatAttackDelay;
	}

	public float AttackDistance()
	{
		return attackDistance;
	}

	public bool CanAttack()
	{
		return lastAttackTime + repeatAttackDelay < Time.time;
	}

	public float AttackAngle()
	{
		return attackAngle;
	}

	public void Attack(Vector3 targetPosition)
	{
		Object.Instantiate(bullet, base.transform.position, Quaternion.LookRotation(targetPosition - base.transform.position));
		lastAttackTime = Time.time;
	}
}
