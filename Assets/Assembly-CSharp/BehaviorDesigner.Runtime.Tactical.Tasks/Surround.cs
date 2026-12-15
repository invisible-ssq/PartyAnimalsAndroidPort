using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Surrounds the enemy and starts to attack after all agents are in position")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}SurroundIcon.png")]
public class Surround : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The radius of the agents that should surround the target")]
	public SharedFloat radius = 10f;

	private float theta;

	private bool inPosition;

	public override void OnStart()
	{
		base.OnStart();
		inPosition = false;
	}

	protected override void AddAgentToGroup(Behavior agent, int index)
	{
		base.AddAgentToGroup(agent, index);
		theta = (float)Math.PI * 2f / (float)agents.Count;
	}

	protected override int RemoveAgentFromGroup(Behavior agent)
	{
		int result = base.RemoveAgentFromGroup(agent);
		theta = (float)Math.PI * 2f / (float)agents.Count;
		return result;
	}

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		Vector3 vector = CenterAttackPosition();
		Quaternion rotation = CenterAttackRotation(vector);
		Vector3 zero = Vector3.zero;
		if (canAttack)
		{
			if (MoveToAttackPosition())
			{
				tacticalAgent.TryAttack();
			}
		}
		else if (!inPosition)
		{
			zero.Set(radius.Value * Mathf.Sin(theta * (float)formationIndex), 0f, radius.Value * Mathf.Cos(theta * (float)formationIndex));
			Vector3 destination = TacticalGroup.TransformPoint(vector, zero, rotation);
			bool flag = false;
			if (zero.z < 0f && TacticalGroup.InverseTransformPoint(vector, transform.position, rotation).z < 0f - tacticalAgent.Radius())
			{
				zero.Set((radius.Value + tacticalAgent.Radius()) * Mathf.Sign(Mathf.Sin(theta * (float)formationIndex)), 0f, 0f);
				destination = TacticalGroup.TransformPoint(vector, zero, rotation);
				flag = true;
			}
			tacticalAgent.SetDestination(destination);
			if (!flag && tacticalAgent.HasArrived())
			{
				FindAttackTarget();
				if (tacticalAgent.RotateTowardsPosition(tacticalAgent.TargetTransform.position))
				{
					if (leaderTree != null)
					{
						leaderTree.SendEvent("UpdateInPosition", formationIndex, arg2: true);
					}
					else
					{
						UpdateInPosition(0, inPosition: true);
					}
					inPosition = true;
				}
			}
		}
		return TaskStatus.Running;
	}

	public override void OnReset()
	{
		base.OnReset();
		radius = 10f;
	}
}
