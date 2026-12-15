using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical;

public abstract class TacticalAgent
{
	private static int ignoreRaycast = ~(1 << LayerMask.NameToLayer("Ignore Raycast"));

	protected Transform transform;

	private IAttackAgent attackAgent;

	private Transform targetTransform = null;

	private IDamageable targetDamagable = null;

	private bool attackPosition = false;

	private Vector3 attackOffset;

	private Vector3 targetOffset;

	public IAttackAgent AttackAgent => attackAgent;

	public Transform TargetTransform
	{
		get
		{
			return targetTransform;
		}
		set
		{
			targetTransform = value;
		}
	}

	public IDamageable TargetDamagable
	{
		get
		{
			return targetDamagable;
		}
		set
		{
			targetDamagable = value;
		}
	}

	public bool AttackPosition
	{
		get
		{
			return attackPosition;
		}
		set
		{
			attackPosition = value;
		}
	}

	public Vector3 AttackOffset
	{
		set
		{
			attackOffset = value;
		}
	}

	public Vector3 TargetOffset
	{
		set
		{
			targetOffset = value;
		}
	}

	public TacticalAgent(Transform agent)
	{
		transform = agent;
		attackAgent = agent.GetComponent(typeof(IAttackAgent)) as IAttackAgent;
	}

	public abstract void SetDestination(Vector3 destination);

	public abstract bool HasArrived();

	public abstract bool RotateTowards(Quaternion targetRotation);

	public abstract float Radius();

	public abstract void UpdateRotation(bool update);

	public abstract void Stop();

	public abstract void End();

	public bool RotateTowardsPosition(Vector3 position)
	{
		Quaternion targetRotation = Quaternion.LookRotation(position - transform.position);
		return RotateTowards(targetRotation);
	}

	public bool CanSeeTarget()
	{
		float magnitude = (transform.position - targetTransform.position).magnitude;
		if (magnitude >= attackAgent.AttackDistance())
		{
			return false;
		}
		if (Physics.Linecast(transform.TransformPoint(attackOffset), targetTransform.TransformPoint(targetOffset), out var hitInfo, ignoreRaycast))
		{
			if (ContainsTransform(targetTransform, hitInfo.transform))
			{
				return true;
			}
		}
		else if ((targetTransform.GetComponent<Collider>() == null || targetTransform.GetComponent<CharacterController>() != null) && targetTransform.gameObject.activeSelf)
		{
			return true;
		}
		return false;
	}

	public bool TryAttack()
	{
		if (attackAgent.CanAttack())
		{
			attackAgent.Attack(targetTransform.position);
			return true;
		}
		return false;
	}

	private static bool ContainsTransform(Transform target, Transform parent)
	{
		if (target == null)
		{
			return false;
		}
		if (target.Equals(parent))
		{
			return true;
		}
		return ContainsTransform(target.parent, parent);
	}
}
