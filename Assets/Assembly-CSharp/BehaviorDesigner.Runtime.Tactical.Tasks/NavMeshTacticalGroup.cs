using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

public abstract class NavMeshTacticalGroup : TacticalGroup
{
	private class NavMeshTacticalAgent : TacticalAgent
	{
		private NavMeshAgent navMeshAgent;

		private bool destinationSet;

		public NavMeshTacticalAgent(Transform agent)
			: base(agent)
		{
			navMeshAgent = agent.GetComponent<NavMeshAgent>();
			if (navMeshAgent.hasPath)
			{
				navMeshAgent.ResetPath();
				navMeshAgent.isStopped = true;
			}
		}

		public override void SetDestination(Vector3 destination)
		{
			destinationSet = true;
			destination.y = navMeshAgent.destination.y;
			if (navMeshAgent.destination != destination)
			{
				navMeshAgent.SetDestination(destination);
				navMeshAgent.isStopped = false;
			}
		}

		public override bool HasArrived()
		{
			return destinationSet && !navMeshAgent.pathPending && (transform.position - navMeshAgent.destination).magnitude <= navMeshAgent.stoppingDistance;
		}

		public override bool RotateTowards(Quaternion targetRotation)
		{
			if (navMeshAgent.updateRotation)
			{
				navMeshAgent.updateRotation = false;
			}
			transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, navMeshAgent.angularSpeed * BehaviorManager.instance.deltaTime);
			if (Quaternion.Angle(transform.rotation, targetRotation) < base.AttackAgent.AttackAngle())
			{
				return true;
			}
			return false;
		}

		public override float Radius()
		{
			return navMeshAgent.radius;
		}

		public override void UpdateRotation(bool update)
		{
			navMeshAgent.updateRotation = update;
		}

		public override void Stop()
		{
			if (navMeshAgent.hasPath)
			{
				navMeshAgent.isStopped = true;
				destinationSet = false;
			}
		}

		public override void End()
		{
			Stop();
			navMeshAgent.updateRotation = true;
			navMeshAgent.velocity = Vector3.zero;
		}
	}

	protected override void AddAgentToGroup(Behavior agent, int index)
	{
		base.AddAgentToGroup(agent, index);
		if (tacticalAgent == null && gameObject == agent.gameObject)
		{
			tacticalAgent = new NavMeshTacticalAgent(agent.transform);
			tacticalAgent.AttackOffset = attackOffset.Value;
			tacticalAgent.TargetOffset = targetOffset.Value;
		}
	}
}
