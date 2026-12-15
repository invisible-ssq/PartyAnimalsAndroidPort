using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace BehaviorDesigner.Runtime.Tactical.Tasks;

[TaskCategory("Tactical")]
[TaskDescription("Search for the target by forming two groups and leapfrogging each other. Both groups will start attacking as soon as the target is within sight")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-tactical-pack/")]
[TaskIcon("Assets/Behavior Designer Tactical/Editor/Icons/{SkinColor}LeapfrogIcon.png")]
public class Leapfrog : NavMeshTacticalGroup
{
	[BehaviorDesigner.Runtime.Tasks.Tooltip("The horizontal separation between agents within the group")]
	public SharedFloat separation = 2f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The horizontal separation between the two groups")]
	public SharedFloat groupSeparation = 10f;

	[BehaviorDesigner.Runtime.Tasks.Tooltip("The distance of one leap")]
	public SharedFloat leapDistance = 10f;

	private Vector3 destinationOffset;

	private bool inPosition;

	private bool canMove;

	private bool firstMove;

	private bool moveFirstGroup;

	private List<bool> agentReady = new List<bool>();

	public override void OnAwake()
	{
		base.OnAwake();
		base.Owner.RegisterEvent<bool>("UpdateCanMove", UpdateCanMove);
		base.Owner.RegisterEvent<int, bool>("UpdateReadyState", UpdateReadyState);
	}

	public override void OnStart()
	{
		base.OnStart();
		moveFirstGroup = false;
		inPosition = false;
		firstMove = true;
	}

	protected override void FormationUpdated(int index)
	{
		base.FormationUpdated(index);
		int num = formationIndex % 2;
		destinationOffset.x = separation.Value * (float)((num != 0) ? 1 : (-1)) * (float)(formationIndex / 2);
		if (num == 1)
		{
			destinationOffset.x += groupSeparation.Value;
		}
		canMove = true;
	}

	protected override void AddAgentToGroup(Behavior agent, int index)
	{
		base.AddAgentToGroup(agent, index);
		if (leader.Value == null)
		{
			agentReady.Add(item: false);
		}
	}

	private void UpdateCanMove(bool move)
	{
		canMove = true;
	}

	private void UpdateReadyState(int index, bool ready)
	{
		agentReady[index] = ready;
		bool flag = true;
		for (int i = 0; i < agentReady.Count; i++)
		{
			if (!agentReady[i])
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		moveFirstGroup = !moveFirstGroup;
		for (int j = 0; j < formationTrees.Count; j++)
		{
			if ((!moveFirstGroup || j % 2 != 0) && (moveFirstGroup || j % 2 != 1))
			{
				formationTrees[j].SendEvent("UpdateCanMove", arg1: true);
				agentReady[j] = false;
			}
		}
	}

	public override TaskStatus OnUpdate()
	{
		TaskStatus taskStatus = base.OnUpdate();
		if (taskStatus != TaskStatus.Running || !started)
		{
			return taskStatus;
		}
		if (canAttack)
		{
			if (MoveToAttackPosition())
			{
				tacticalAgent.TryAttack();
			}
			return TaskStatus.Running;
		}
		FindAttackTarget();
		if (tacticalAgent.CanSeeTarget())
		{
			if (leaderTree != null)
			{
				leaderTree.SendEvent("SendAttackEvent", arg1: true);
			}
			else
			{
				SendAttackEvent(attack: true);
			}
			return TaskStatus.Running;
		}
		if (canMove)
		{
			if (!inPosition)
			{
				Transform transform = ((leader.Value != null) ? leader.Value.transform : base.transform);
				tacticalAgent.SetDestination(TacticalGroup.TransformPoint(transform.position, destinationOffset, transform.rotation));
				if (tacticalAgent.HasArrived() && tacticalAgent.RotateTowards(transform.rotation))
				{
					inPosition = true;
					canMove = false;
					if (leaderTree != null)
					{
						leaderTree.SendEvent("UpdateReadyState", formationIndex, arg2: true);
					}
					else
					{
						UpdateReadyState(0, ready: true);
					}
				}
			}
			else
			{
				Transform transform2 = ((leader.Value != null) ? leader.Value.transform : base.transform);
				Vector3 zero = Vector3.zero;
				zero.z = leapDistance.Value * (float)((formationIndex % 2 != 0 || firstMove) ? 1 : 2);
				tacticalAgent.SetDestination(TacticalGroup.TransformPoint(transform2.position, destinationOffset + zero, transform2.rotation));
				canMove = false;
				firstMove = false;
			}
		}
		else if (tacticalAgent.HasArrived())
		{
			if (leaderTree != null)
			{
				leaderTree.SendEvent("UpdateReadyState", formationIndex, arg2: true);
			}
			else
			{
				UpdateReadyState(0, ready: true);
			}
		}
		return TaskStatus.Running;
	}

	protected override int RemoveAgentFromGroup(Behavior agent)
	{
		int num = base.RemoveAgentFromGroup(agent);
		if (leader.Value == null && num != -1)
		{
			agentReady.RemoveAt(num);
		}
		return num;
	}

	public override void OnBehaviorComplete()
	{
		base.OnBehaviorComplete();
		base.Owner.UnregisterEvent<bool>("UpdateCanMove", UpdateCanMove);
	}

	public override void OnReset()
	{
		base.OnReset();
		separation = 2f;
		groupSeparation = 10f;
		leapDistance = 10f;
	}
}
