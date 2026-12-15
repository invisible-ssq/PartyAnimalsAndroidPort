using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Attacks the target and moves position after a short amount of time")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}ShootAndScootIcon.png")]
public class ShootAndScoot : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The number of agents that should be in a row")]
	public SharedInt agentsPerRow = 2;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The separation between agents")]
	public SharedVector2 separation = new Vector2(2f, 2f);

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of time that should elapse before moving to the next attack point")]
	public SharedFloat timeStationary = 2f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("When moving positions the agents will move based on a new random angle. The mimium move angle specifies the minimum random angle")]
	public SharedFloat minMoveAngle = 10f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("When moving positions the agents will move based on a new random angle. The maximum move angle specifies the maximum random angle")]
	public SharedFloat maxMoveAngle = 20f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("When moving positions the agents will move based on a new random radius. The minimum attack radius specifies the minimum radius")]
	public SharedFloat minAttackRadius = 5f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("When moving positions the agents will move based on a new random radius. The maximum attack radius specifies the maximum radius")]
	public SharedFloat maxAttackRadius = 10f;

	private Vector3 offset;

	private float currentAngle;

	private float arrivalTime;

	private bool inPosition;

	private float attackRadius;

	private bool determinePosition;

	public override void OnAwake()
	{
		base.OnAwake();
		base.Owner.RegisterEvent<float, float>("UpdatePositionParameters", UpdatePositionParameters);
	}

	public override void OnStart()
	{
		base.OnStart();
		arrivalTime = 0f - timeStationary.Value;
		if (leader.Value == null)
		{
			determinePosition = true;
			Vector3 vector = CenterAttackPosition();
			Vector3 vector2 = transform.position - vector;
			vector2.y = 0f;
			currentAngle = Mathf.Sign(Vector3.Dot(vector2, Vector3.right)) * Vector3.Angle(vector2, Vector3.forward);
			attackRadius = UnityEngine.Random.Range(minAttackRadius.Value, maxAttackRadius.Value);
			for (int i = 1; i < formationTrees.Count; i++)
			{
				formationTrees[i].SendEvent("UpdatePositionParameters", currentAngle, attackRadius);
			}
		}
		inPosition = false;
	}

	protected override void AddAgentToGroup(Behavior agent, int index)
	{
		base.AddAgentToGroup(agent, index);
		if (leader.Value == null)
		{
			agent.SendEvent("UpdatePositionParameters", currentAngle, attackRadius);
		}
	}

	private void UpdatePositionParameters(float angle, float radius)
	{
		currentAngle = angle;
		attackRadius = radius;
		inPosition = false;
		tacticalAgent.UpdateRotation(update: true);
	}

	protected override void FormationUpdated(int index)
	{
		base.FormationUpdated(index);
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

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		if (!inPosition || (leader.Value == null && arrivalTime + timeStationary.Value < Time.time))
		{
			if (determinePosition)
			{
				currentAngle += UnityEngine.Random.Range(minMoveAngle.Value, maxMoveAngle.Value) * (float)((UnityEngine.Random.value > 0.5f) ? 1 : (-1));
				attackRadius = UnityEngine.Random.Range(minAttackRadius.Value, maxAttackRadius.Value);
				determinePosition = false;
				if (formationTrees != null)
				{
					tacticalAgent.UpdateRotation(update: true);
					UpdateInPosition(0, inPosition: false);
					inPosition = false;
					for (int i = 1; i < formationTrees.Count; i++)
					{
						formationTrees[i].SendEvent("UpdatePositionParameters", currentAngle, attackRadius);
					}
				}
			}
			Vector3 vector = CenterAttackPosition();
			Quaternion rotation = ReverseCenterAttackRotation(vector);
			vector.x += Mathf.Sin(currentAngle * ((float)Math.PI / 180f)) * attackRadius;
			vector.z += Mathf.Cos(currentAngle * ((float)Math.PI / 180f)) * attackRadius;
			tacticalAgent.SetDestination(TacticalGroup.TransformPoint(vector, offset, rotation));
			if (tacticalAgent.HasArrived())
			{
				FindAttackTarget();
				if (tacticalAgent.RotateTowardsPosition(tacticalAgent.TargetTransform.position))
				{
					inPosition = true;
					if (leaderTree != null)
					{
						leaderTree.SendEvent("UpdateInPosition", formationIndex, arg2: true);
					}
					else
					{
						UpdateInPosition(0, inPosition: true);
					}
				}
			}
			if (inPosition && leader.Value == null)
			{
				arrivalTime = Time.time;
				determinePosition = true;
			}
		}
		else if (canAttack)
		{
			FindAttackTarget();
			tacticalAgent.TryAttack();
		}
		return TaskStatus.Running;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		base.Owner.UnregisterEvent<float, float>("UpdatePositionParameters", UpdatePositionParameters);
	}

	public override void OnReset()
	{
		base.OnReset();
		agentsPerRow = 2;
		separation = new Vector2(2f, 2f);
		timeStationary = 2f;
		minMoveAngle = 10f;
		maxMoveAngle = 20f;
		minAttackRadius = 5f;
		maxAttackRadius = 10f;
	}
}
