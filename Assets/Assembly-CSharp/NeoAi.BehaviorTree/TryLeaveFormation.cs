using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements;

namespace NeoAi.BehaviorTree;

[TaskCategory("NeoAi")]
public class TryLeaveFormation : MoveContext
{
	private List<Behavior> formationTrees = new List<Behavior>();

	public readonly float leaveFormationGap = 2f;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curSceneContext.RegisterEvent<IPlayerContext, int>("AgentLeaveGroup", AgentLeaveGroup);
		RegisterCounter(HandleCounter_TryLeaveFormation, leaveFormationGap, Counter.CountDown.UpdateTime);
	}

	public override void OnBehaviorComplete()
	{
		base.curSceneContext.UnregisterEvent<IPlayerContext, int>("AgentLeaveGroup", AgentLeaveGroup);
		base.OnBehaviorComplete();
	}

	public override TaskStatus OnUpdate()
	{
		base.OnUpdate();
		return TaskStatus.Running;
	}

	protected void HandleCounter_TryLeaveFormation()
	{
	}

	protected virtual void AgentLeaveGroup(IPlayerContext agent, int index)
	{
		base.curBehaviorGroup.LeaveGroup(agent);
	}
}
