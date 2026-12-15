using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

public abstract class BasicMove : MoveContext
{
	public readonly float r_utilityGapTotal = 2f;

	public float heightGapWhenNav;

	protected const float c_CheckUpdatingGap = 0.1f;

	protected float m_UnUpdatingInSec = 0f;

	protected float m_UpdateingInSec = 0f;

	protected bool m_IsUpdating = false;

	[SerializeField]
	protected float m_ActionUtilityValue = 0f;

	protected bool m_ActionUtiltyCalFlag = false;

	protected float m_SteerDirInertia = 0f;

	protected float m_SteerDirGap = 1f;

	protected Vector3 m_SteerDirection = Vector3.zero;

	protected float m_JumpExecuteInertia = 0f;

	protected float m_JumpExecuteGap = 0.2f;

	protected float[] m_CheckHeightSteps = new float[5] { 0.1f, 0.25f, 0.4f, 0.55f, 1f };

	public bool IsRunning => m_IsUpdating;

	public float RunningInSec
	{
		get
		{
			if (!IsRunning)
			{
				return -1f;
			}
			return m_UpdateingInSec;
		}
	}

	public float UnRunningInSec
	{
		get
		{
			if (IsRunning)
			{
				return -1f;
			}
			return m_UnUpdatingInSec;
		}
	}

	protected virtual float stopRemainingDistance => base.curPlayerContext.GetStopDistanceToTarget();

	public BasicMove(float utilityGapTotal)
	{
		r_utilityGapTotal = utilityGapTotal;
	}

	public override void OnAwake()
	{
		base.curPlayerContext.AddAction(HandleCounter_Utility, r_utilityGapTotal);
		base.curPlayerContext.AddAction(HandleCounter_UnActiveRecord, 0.1f);
		RegisterCounter(HandleCounter_SteerInertiaDecline, 0.1f, Counter.CountDown.UpdateTime);
		HandleCounter_Utility();
		base.OnAwake();
	}

	public override void OnStart()
	{
		base.OnStart();
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.EnablePathFinding();
		}
		m_IsUpdating = true;
		m_UnUpdatingInSec = 0f;
		m_UpdateingInSec = 0f;
	}

	public override void OnFixedUpdate()
	{
		m_UpdateingInSec += Time.fixedDeltaTime;
		base.OnFixedUpdate();
	}

	public override TaskStatus OnUpdate()
	{
		base.OnUpdate();
		if (HasArrived())
		{
			Stop();
			return TaskStatus.Running;
		}
		DoSeek();
		return TaskStatus.Running;
	}

	public override void OnEnd()
	{
		Stop();
	}

	public override void OnBehaviorComplete()
	{
		Stop();
	}

	public override void InterruptTask(Task runTask)
	{
		m_IsUpdating = true;
		m_UnUpdatingInSec = 0f;
		m_UpdateingInSec = 0f;
		m_SteerDirInertia = -1f;
	}

	public override void OnInterrupt(Task runTask)
	{
		m_IsUpdating = false;
		m_UnUpdatingInSec = 0f;
		m_UpdateingInSec = 0f;
		m_SteerDirInertia = -1f;
	}

	protected virtual void DoSeek()
	{
		Vector3 vector = Position();
		Vector3 normalized = (NextFramePos() - vector).normalized;
		Vector3 dir = new Vector3(normalized.x, 0f, normalized.z).normalized;
		DoFlockBehavior(ref dir);
		DoFinalDirModifiy(ref dir);
		float x = dir.x;
		float z = dir.z;
		bool jumpByHeight = false;
		for (int i = 0; i < m_CheckHeightSteps.Length; i++)
		{
			float num = m_CheckHeightSteps[i];
			if (!base.curPlayerContext.IsJump() && base.curSceneContext != null)
			{
				float sceneHeight = base.curSceneContext.GetSceneHeight(vector + dir * num);
				if (sceneHeight - vector.y > heightGapWhenNav && sceneHeight - vector.y < 2.5f)
				{
					m_JumpExecuteInertia = m_JumpExecuteGap;
					jumpByHeight = true;
					break;
				}
			}
		}
		if (m_JumpExecuteInertia > 0f)
		{
			m_JumpExecuteInertia -= BehaviorManager.instance.deltaTime;
			jumpByHeight = true;
		}
		Execute(x, z, jumpByHeight);
	}

	protected virtual void DoFlockBehavior(ref Vector3 dir)
	{
	}

	protected virtual void DoFinalDirModifiy(ref Vector3 dir)
	{
		if (!(m_SteerDirInertia <= 0f))
		{
			dir = m_SteerDirection;
		}
	}

	protected virtual void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, headPunch: false, kick: false, run: false);
		}
	}

	protected virtual bool HasArrived()
	{
		Vector3 rhs = Forward();
		Vector3 normalized = new Vector3(rhs.x, 0f, rhs.z).normalized;
		if ((Target() - Position()).magnitude < stopRemainingDistance && Vector3.Dot(normalized, rhs) > 0.85f)
		{
			return true;
		}
		return false;
	}

	protected virtual void Stop()
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.EnablePathFinding(flag: false);
		}
	}

	public override float GetUtility()
	{
		return m_ActionUtilityValue;
	}

	protected abstract void HandleCounter_Utility();

	protected virtual void HandleCounter_UnActiveRecord()
	{
		if (!m_IsUpdating)
		{
			m_UnUpdatingInSec += 0.1f;
		}
	}

	protected void HandleCounter_SteerInertiaDecline()
	{
		if (m_SteerDirInertia > 0f)
		{
			m_SteerDirInertia -= 0.1f;
		}
	}
}
