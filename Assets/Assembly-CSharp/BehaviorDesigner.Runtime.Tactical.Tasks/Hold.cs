using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Defends the object within a defend radius. Will seek and attack a target for as long as it takes")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}HoldIcon.png")]
public class Hold : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The object to defend")]
	public SharedGameObject defendObject;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The radius around the defend object to position the agents")]
	public SharedFloat radius = 5f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The radius around the defend object to defend")]
	public SharedFloat defendRadius = 10f;

	private float theta;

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
		tacticalAgent.AttackPosition = false;
		if (tacticalAgent.TargetTransform != null)
		{
			if (!tacticalAgent.TargetDamagable.IsAlive())
			{
				tacticalAgent.TargetTransform = null;
				tacticalAgent.TargetDamagable = null;
			}
			else
			{
				tacticalAgent.AttackPosition = true;
				if (MoveToAttackPosition())
				{
					tacticalAgent.TryAttack();
				}
			}
		}
		else
		{
			for (int num = targetTransforms.Count - 1; num > -1; num--)
			{
				if (targets[num].IsAlive())
				{
					if ((transform.position - targetTransforms[num].position).magnitude < defendRadius.Value)
					{
						tacticalAgent.TargetDamagable = targets[num];
						tacticalAgent.TargetTransform = targetTransforms[num];
					}
				}
				else
				{
					targets.RemoveAt(num);
					targetTransforms.RemoveAt(num);
				}
			}
		}
		if (!tacticalAgent.AttackPosition)
		{
			Vector3 vector = defendObject.Value.transform.TransformPoint(radius.Value * Mathf.Sin(theta * (float)formationIndex), 0f, radius.Value * Mathf.Cos(theta * (float)formationIndex));
			tacticalAgent.UpdateRotation(update: true);
			tacticalAgent.SetDestination(vector);
			if (tacticalAgent.HasArrived())
			{
				Vector3 forward = vector - defendObject.Value.transform.position;
				forward.y = 0f;
				tacticalAgent.RotateTowards(Quaternion.LookRotation(forward));
			}
		}
		return TaskStatus.Running;
	}

	public override void OnReset()
	{
		base.OnReset();
		defendObject = null;
		radius = 5f;
		defendRadius = 10f;
	}
}
