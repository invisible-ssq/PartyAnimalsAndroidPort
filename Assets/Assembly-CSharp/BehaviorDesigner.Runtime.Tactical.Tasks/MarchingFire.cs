using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Move towards the target. The agents will start attacking when they are within distance")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}MarchingFireIcon.png")]
public class MarchingFire : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The number of agents that should be in a row")]
	public SharedInt agentsPerRow = 2;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The separation between agents")]
	public SharedVector2 separation = new Vector2(2f, 2f);

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The distance to stop marching fire and continue attacking")]
	public SharedFloat attackDistance = 2f;

	private Vector3 offset;

	private bool inPosition;

	protected override void FormationUpdated(int index)
	{
		base.FormationUpdated(index);
		if (leader.Value != null)
		{
			int num = formationIndex / agentsPerRow.Value;
			int num2 = formationIndex % agentsPerRow.Value;
			if (num2 == 0)
			{
				offset.Set(0f, 0f, (0f - separation.Value.y) * (float)num);
			}
			else
			{
				offset.Set(separation.Value.x * (float)((num2 % 2 != 0) ? 1 : (-1)) * (float)((num2 - 1) / 2 + 1), 0f, (0f - separation.Value.y) * (float)num);
			}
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
		Quaternion rotation = ReverseCenterAttackRotation(vector);
		if (!inPosition)
		{
			Transform transform = ((leader.Value != null) ? leader.Value.transform : base.transform);
			Vector3 destination = TacticalGroup.TransformPoint(transform.position, offset, rotation);
			if (tacticalAgent.HasArrived())
			{
				if (tacticalAgent.RotateTowardsPosition(TacticalGroup.TransformPoint(vector, offset, rotation)))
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
			else
			{
				tacticalAgent.SetDestination(destination);
			}
		}
		else if (canAttack)
		{
			Vector3 vector2 = TacticalGroup.TransformPoint(vector, offset, rotation);
			if (tacticalAgent.AttackPosition || (vector2 - base.transform.position).magnitude <= attackDistance.Value)
			{
				if (!tacticalAgent.AttackPosition)
				{
					tacticalAgent.AttackPosition = true;
				}
				if (MoveToAttackPosition())
				{
					tacticalAgent.TryAttack();
				}
			}
			else
			{
				tacticalAgent.SetDestination(vector2);
				FindAttackTarget();
				if ((base.transform.position - tacticalAgent.TargetTransform.position).magnitude <= tacticalAgent.AttackAgent.AttackDistance() && tacticalAgent.RotateTowardsPosition(tacticalAgent.TargetTransform.position))
				{
					tacticalAgent.TryAttack();
				}
			}
		}
		return TaskStatus.Running;
	}

	public override void OnReset()
	{
		base.OnReset();
		agentsPerRow = 2;
		separation = new Vector2(2f, 2f);
		attackDistance = 2f;
	}
}
