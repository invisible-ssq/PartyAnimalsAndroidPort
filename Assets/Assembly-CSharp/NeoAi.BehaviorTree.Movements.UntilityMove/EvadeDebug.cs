using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAiDebug")]
public class EvadeDebug : Evade
{
	public override TaskStatus OnUpdate()
	{
		TaskStatus result = base.OnUpdate();
		IPlayerContext nearestEnemy = base.curSceneContext.GetNearestEnemy(new AgentId(base.curPlayerContext.GetId()));
		if (nearestEnemy != null && ((double)nearestEnemy.GetVelocity().magnitude < 0.1 || (nearestEnemy.GetPosition() - base.curPlayerContext.GetPosition()).magnitude > 3f))
		{
			base.curPlayerCtrl.Target(base.curPlayerContext.GetPosition());
		}
		return result;
	}

	public override float GetUtility()
	{
		return m_ActionUtilityValue * 100f + 1000000f;
	}

	protected override Vector3 Direction()
	{
		IPlayerContext nearestEnemy = base.curSceneContext.GetNearestEnemy(new AgentId(base.curPlayerContext.GetId()));
		if (nearestEnemy != null && ((double)nearestEnemy.GetVelocity().magnitude < 0.1 || (nearestEnemy.GetPosition() - base.curPlayerContext.GetPosition()).magnitude > 3f))
		{
			return Vector3.zero;
		}
		return Direction(base.curPlayerContext.GetPosition(), nearestEnemy.GetPosition(), nearestEnemy.GetVelocity());
	}

	protected override Vector3 NextFramePos()
	{
		return base.curPlayerContext.GetPosition() + m_Direction * 2f;
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		base.Execute(moveX, moveY, jumpByHeight);
	}

	public new static Vector3 Direction(Vector3 host, Vector3 neighbor, Vector3 neighborVelocity)
	{
		if ((double)neighborVelocity.magnitude < 0.01)
		{
			return Vector3.zero;
		}
		return Evade.Direction(host, neighbor, neighborVelocity);
	}
}
