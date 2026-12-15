using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

[TaskCategory("NeoAi")]
public class HeadPunch : Punch
{
	public override BehaviorType Behavior => BehaviorType.HeadPunch;

	public override void OnAwake()
	{
		base.OnAwake();
		m_IsSteerDir = false;
	}

	public override void OnStart()
	{
		base.OnStart();
		m_InitCloseToEnemy = Vector3.Magnitude(Target() - Position()) < 2f;
	}

	public override TaskStatus OnUpdate()
	{
		if (m_ChaseLoopForbidInSec > 0f)
		{
			m_ChaseLoopForbidInSec -= BehaviorManager.instance.deltaTime;
		}
		return base.OnUpdate();
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
		m_InitCloseToEnemy = Vector3.Magnitude(Target() - Position()) < 2f;
	}

	protected override float Utility()
	{
		return Random.Range(0.5f, 2f);
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight, bool behavior)
	{
		float[] array = ArrayPool<float>.Claim(4);
		array[0] = moveX;
		array[1] = moveY;
		array[2] = (jumpByHeight ? 1f : 0f);
		array[3] = (behavior ? 1f : 0f);
		base.curPlayerContext.GetDifficultyContext().OnOverrideDifficultyExecute(this, array);
		moveX = array[0];
		moveY = array[1];
		jumpByHeight = array[2] > 0f;
		behavior = array[3] > 0f;
		ArrayPool<float>.Release(ref array);
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, behavior, kick: false, RushToEnemy() ? true : false);
		}
	}

	protected override bool RushToEnemy()
	{
		if (base.curPlayerContext.GetDistanceToDeadZone() < 4f)
		{
			return false;
		}
		if ((base.curPlayerContext.GetPosition() - Target()).magnitude < 3f)
		{
			return false;
		}
		return Vector3.Magnitude(Target() - Position()) < 4.5f && !m_InitCloseToEnemy;
	}

	public override bool VeryCloseToEnemy()
	{
		bool flag = false;
		IPlayerContext nearestEnemy = base.curSceneContext.GetNearestEnemy(new AgentId(base.curPlayerContext.GetId()));
		if (nearestEnemy.GetId() != base.curPlayerCtrl.GetAttackTarget().GetId())
		{
			flag = Random.Range(0f, 1f) > 0.5f;
		}
		return Vector3.Magnitude(Target() - Position()) < 1f || (flag && Vector3.Magnitude(nearestEnemy.GetPosition() - Position()) < 1f);
	}
}
