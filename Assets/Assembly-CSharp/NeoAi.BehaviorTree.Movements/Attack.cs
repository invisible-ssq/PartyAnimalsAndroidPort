using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

[TaskCategory("NeoAi")]
public class Attack : UtilityMovement
{
	public readonly float r_behaviorGapTotal = 0.2f;

	public readonly float r_DirectionGapTotal = 0.1f;

	protected bool m_BehaviorValid = true;

	protected Vector3 m_Direction;

	protected virtual IPlayerContext curEnemyContext => base.curPlayerCtrl.GetAttackTarget();

	public Attack()
		: base(0.5f)
	{
		m_Direction = Vector3.zero;
	}

	public Attack(float value)
		: base(value)
	{
		m_Direction = Vector3.zero;
	}

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_BehaviorRate, r_behaviorGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_Direction, r_DirectionGapTotal, Counter.CountDown.UpdateTime);
		m_FlockFunc = (IPlayerContext a, IPlayerContext b) => (a.GetPosition() - b.GetPosition()).magnitude <= 3f + b.GetActionRadius() && b.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Normal && a != b && b != curEnemyContext;
	}

	protected virtual void HandleCounter_BehaviorRate()
	{
		m_BehaviorValid = true;
	}

	protected virtual void HandleCounter_Direction()
	{
		m_Direction = Direction();
	}

	protected override float Utility()
	{
		return 0f;
	}

	protected override void DoSeek()
	{
		Vector3 vector = Position();
		Vector3 direction = m_Direction;
		Vector3 dir = new Vector3(direction.x, 0f, direction.z).normalized;
		DoFlockBehavior(ref dir);
		float x = dir.x;
		float z = dir.z;
		bool jumpByHeight = false;
		for (int i = 0; i < m_CheckHeightSteps.Length; i++)
		{
			float num = m_CheckHeightSteps[i];
			if (!base.curPlayerContext.IsJump() && base.curSceneContext != null)
			{
				float sceneHeight = base.curSceneContext.GetSceneHeight(vector + direction * num);
				if (sceneHeight - vector.y > heightGapWhenNav && sceneHeight - vector.y < 2.5f)
				{
					jumpByHeight = true;
					break;
				}
			}
		}
		bool flag = IsBehaviorAvailable();
		if (flag)
		{
			ResetBehaviorGap();
		}
		Execute(x, z, jumpByHeight, flag);
	}

	protected virtual void Execute(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		base.Execute(moveX, moveY, jumpByHeight);
	}

	protected override bool HasArrived()
	{
		return base.curNavMeshContext == null || !base.curPlayerContext.IsReachable(curEnemyContext, base.curSceneContext);
	}

	protected virtual bool IsBehaviorAvailable()
	{
		return m_BehaviorValid && VeryCloseToEnemy();
	}

	protected void ResetBehaviorGap()
	{
		m_BehaviorValid = false;
	}

	public virtual bool VeryCloseToEnemy()
	{
		return Vector3.Magnitude(Target() - Position()) < 1f;
	}
}
