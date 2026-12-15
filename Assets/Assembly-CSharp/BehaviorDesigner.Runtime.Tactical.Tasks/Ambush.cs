using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Wait for the group of targets to pass before attacking")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}AmbushIcon.png")]
public class Ambush : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The number of seconds to wait after the enemies have passed before the agents start attacking")]
	public SharedFloat attackDelay;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The minimum distance that the agents can attack")]
	public SharedFloat minAmbushDistance = 10f;

	private float attackTime;

	private float targetDistance = float.MaxValue;

	public override void OnStart()
	{
		base.OnStart();
		attackTime = -1f;
	}

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		if (canAttack && MoveToAttackPosition())
		{
			tacticalAgent.TryAttack();
		}
		else if (leader.Value == null)
		{
			if (attackTime == -1f)
			{
				Vector3 vector = CenterAttackPosition();
				float magnitude = (vector - transform.position).magnitude;
				if (magnitude > targetDistance && (minAmbushDistance.Value == 0f || magnitude < minAmbushDistance.Value))
				{
					attackTime = Time.time + attackDelay.Value;
				}
				else
				{
					targetDistance = magnitude;
				}
				return TaskStatus.Running;
			}
			if (attackTime < Time.time)
			{
				SendAttackEvent(attack: true);
			}
		}
		return TaskStatus.Running;
	}

	public override void OnEnd()
	{
		base.OnEnd();
		targetDistance = float.MaxValue;
	}

	public override void OnReset()
	{
		base.OnReset();
		attackDelay = 0f;
		minAmbushDistance = 10f;
	}
}
