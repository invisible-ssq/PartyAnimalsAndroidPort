using UnityEngine;
using UnityEngine.AI;

namespace BehaviorDesigner.Runtime.Tasks.Tutorials;

[TaskCategory("Tutorial")]
[TaskIcon("Assets/Behavior Designer Tutorials/Tasks/Editor/{SkinColor}SeekIcon.png")]
public class Seek : Action
{
	[Tooltip("The speed of the agent")]
	public SharedFloat speed = 10f;

	[Tooltip("The angular speed of the agent")]
	public SharedFloat angularSpeed = 120f;

	[Tooltip("The agent has arrived when the destination is less than the specified amount. This distance should be greater than or equal to the NavMeshAgent StoppingDistance.")]
	public SharedFloat arriveDistance = 0.2f;

	[Tooltip("The GameObject that the agent is seeking")]
	public SharedGameObject target;

	[Tooltip("If target is null then use the target position")]
	public SharedVector3 targetPosition;

	protected NavMeshAgent navMeshAgent;

	public override void OnAwake()
	{
		navMeshAgent = GetComponent<NavMeshAgent>();
	}

	public override void OnStart()
	{
		navMeshAgent.speed = speed.Value;
		navMeshAgent.angularSpeed = angularSpeed.Value;
		navMeshAgent.isStopped = false;
		SetDestination(Target());
	}

	public override TaskStatus OnUpdate()
	{
		if (HasArrived())
		{
			return TaskStatus.Success;
		}
		SetDestination(Target());
		return TaskStatus.Running;
	}

	private Vector3 Target()
	{
		if (target.Value != null)
		{
			return target.Value.transform.position;
		}
		return targetPosition.Value;
	}

	private bool SetDestination(Vector3 destination)
	{
		navMeshAgent.isStopped = false;
		return navMeshAgent.SetDestination(destination);
	}

	private bool HasArrived()
	{
		float num = ((!navMeshAgent.pathPending) ? navMeshAgent.remainingDistance : float.PositiveInfinity);
		return num <= arriveDistance.Value;
	}

	private void Stop()
	{
		if (navMeshAgent.hasPath)
		{
			navMeshAgent.isStopped = true;
		}
	}

	public override void OnEnd()
	{
		Stop();
	}

	public override void OnBehaviorComplete()
	{
		Stop();
	}
}
