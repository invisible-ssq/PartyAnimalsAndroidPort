using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Flanks the target from the left and right")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}FlankIcon.png")]
public class Flank : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agents flank from both the left and right side?")]
	public SharedBool dualFlank = false;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agents wait to attack until all of the agents have moved into position?")]
	public SharedBool waitForAttack = true;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("Optionally set an extra distance that the agents should first move towards. This will prevent the agents from crossing in front of the enemies")]
	public SharedFloat approachDistance = 2f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agents should be separated while attacking")]
	public SharedFloat separation = 2f;

	private float attackStartTime;

	private Vector3 destinationOffset;

	private bool inPosition;

	protected override void FormationUpdated(int index)
	{
		base.FormationUpdated(index);
		int num = (dualFlank.Value ? 3 : 2);
		switch (formationIndex % num)
		{
		case 0:
			destinationOffset.Set(0f, 0f, tacticalAgent.AttackAgent.AttackDistance());
			break;
		case 1:
			destinationOffset.Set(0f - tacticalAgent.AttackAgent.AttackDistance() - approachDistance.Value, 0f, 0f);
			break;
		default:
			destinationOffset.Set(tacticalAgent.AttackAgent.AttackDistance() + approachDistance.Value, 0f, 0f);
			break;
		}
		inPosition = false;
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
		int num = (dualFlank.Value ? 3 : 2);
		if (!tacticalAgent.AttackPosition)
		{
			int num2 = formationIndex % num;
			Vector3 vector2 = TacticalGroup.TransformPoint(vector, destinationOffset, rotation);
			if (formationIndex + 1 > num)
			{
				Vector3 zero = Vector3.zero;
				zero.x += separation.Value * (float)((formationIndex / num % 2 != 0) ? 1 : (-1)) * (float)(num2 / 2 + 1);
				vector2 = TacticalGroup.TransformPoint(vector2, zero, Quaternion.LookRotation(vector - vector2));
			}
			tacticalAgent.SetDestination(vector2);
			if (tacticalAgent.HasArrived())
			{
				tacticalAgent.AttackPosition = true;
			}
		}
		else if (MoveToAttackPosition())
		{
			inPosition = true;
			if (leaderTree != null)
			{
				leaderTree.SendEvent("UpdateInPosition", formationIndex, arg2: true);
			}
			else
			{
				UpdateInPosition(formationIndex, inPosition: true);
			}
		}
		if (inPosition && (canAttack || !waitForAttack.Value))
		{
			tacticalAgent.TryAttack();
		}
		return TaskStatus.Running;
	}

	public override void OnReset()
	{
		base.OnReset();
		dualFlank = false;
		waitForAttack = true;
		approachDistance = 2f;
		separation = 2f;
	}
}
