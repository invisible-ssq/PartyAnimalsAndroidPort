using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Retreats in the opposite direction of the target")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}RetreatIcon.png")]
public class Retreat : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The distance away from the targets that is considered safe")]
	public SharedFloat safeDistance = 10f;

	private Quaternion direction;

	private Vector3 safeOffset;

	protected override void AddAgentToGroup(Behavior agent, int index)
	{
		base.AddAgentToGroup(agent, index);
		if (tacticalAgent != null)
		{
			tacticalAgent.UpdateRotation(update: false);
		}
	}

	protected override void StartGroup()
	{
		base.StartGroup();
		direction = transform.rotation;
		safeOffset.z = 0f - safeDistance.Value;
	}

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		Vector3 vector = CenterAttackPosition();
		bool flag = true;
		FindAttackTarget();
		if (tacticalAgent.CanSeeTarget())
		{
			if (tacticalAgent.RotateTowardsPosition(tacticalAgent.TargetTransform.position))
			{
				tacticalAgent.TryAttack();
			}
		}
		else
		{
			tacticalAgent.UpdateRotation(update: true);
		}
		if ((vector - transform.position).magnitude < safeDistance.Value)
		{
			flag = false;
			Vector3 destination = TacticalGroup.TransformPoint(transform.position, safeOffset, direction);
			tacticalAgent.SetDestination(destination);
		}
		else
		{
			tacticalAgent.Stop();
		}
		return flag ? TaskStatus.Success : TaskStatus.Running;
	}
}
