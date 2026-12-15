using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements;
using UnityEngine;

namespace NeoAi.BehaviorTree;

[TaskCategory("NeoAi")]
public class TrySearchFormation : MoveContext
{
	public readonly float searchFormationGap = 5f;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curSceneContext.RegisterEvent<IPlayerContext, int>("AgentAddToGroup", AgentAddToGroup);
		RegisterCounter(HandleCounter_SearchFormation, searchFormationGap, Counter.CountDown.UpdateTime);
	}

	public override void OnBehaviorComplete()
	{
		base.curSceneContext.UnregisterEvent<IPlayerContext, int>("AgentAddToGroup", AgentAddToGroup);
		base.OnBehaviorComplete();
	}

	public override TaskStatus OnUpdate()
	{
		base.OnUpdate();
		return TaskStatus.Running;
	}

	protected void HandleCounter_SearchFormation()
	{
		bool flag = false;
		float num = 0f;
		int teamAliveCount = base.curSceneContext.GetTeamAliveCount(new AgentId(base.curPlayerContext.GetId()));
		int opponentCount = base.curSceneContext.GetOpponentCount(new AgentId(base.curPlayerContext.GetId()));
		num = ((teamAliveCount > opponentCount) ? (num + 5f) : ((teamAliveCount != opponentCount) ? (num - 5f) : (num + 1f)));
		Dictionary<AgentId, IPlayerContext> players = base.curSceneContext.GetPlayers();
		foreach (KeyValuePair<AgentId, IPlayerContext> item in players)
		{
			IPlayerContext value = item.Value;
			if (value != base.curPlayerContext && value.IsAlive() && !base.curSceneContext.IsEnemy(value, base.curPlayerContext) && !(Vector3.Magnitude(value.GetPosition() - base.curPlayerContext.GetPosition()) > 5f))
			{
				float num2 = Mathf.Min(Vector3.Magnitude(value.GetPosition() - base.curPlayerContext.GetPosition()), 1f);
				num += (1f - num2) * 2f;
			}
		}
		if (num > 20f)
		{
			flag = true;
		}
		if (flag)
		{
			base.curSceneContext.SendEvent("AgentAddToGroup", base.curPlayerContext, 0);
		}
	}

	protected virtual void AgentAddToGroup(IPlayerContext agent, int index)
	{
		base.curBehaviorGroup.AddToGroup(agent);
	}
}
