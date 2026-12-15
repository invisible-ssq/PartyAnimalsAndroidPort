using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
public class DeliverTreasure : CaptureFlagMovement
{
	protected ICfTreasureContext m_Target = null;

	protected const int m_TreasureGrabbingThreshold = 10;

	protected int m_TreasureGrabbingError = 0;

	protected const int m_TreasureBothHandGrabbingThreshold = 20;

	protected const int m_TreasureBothHandGrabbingModify = 10;

	protected int m_TreasureBothHandGrabbingCheck = 0;

	protected Vector3 m_TreasureLastPosition;

	protected float m_AbandonTreasureTimer;

	protected float m_RunningTimeInSec = 0f;

	public override BehaviorType Behavior => BehaviorType.DeliverTreasure;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_TreasureGrabbingCheck, 0.1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_TreasureBothHandGrabbingCheck, 0.1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_RunCheck, 1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_DeliverDistanceCheck, 2f, Counter.CountDown.UpdateTime);
	}

	public override void OnStart()
	{
		m_Target = base.curCfPlayerContext.GetGrabbedTreasure();
		base.curCfPlayerCtrl.TransportingTarget(m_Target);
		m_TreasureGrabbingError = 0;
		m_TreasureBothHandGrabbingCheck = 0;
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = base.curCfPlayerContext.GetGrabbedTreasure();
		base.curCfPlayerCtrl.TransportingTarget(m_Target);
		m_TreasureGrabbingError = 0;
		m_TreasureBothHandGrabbingCheck = 0;
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		base.OnInterrupt(runTask);
	}

	public override TaskStatus OnUpdate()
	{
		if (m_RunningTimeInSec >= 0f)
		{
			m_RunningTimeInSec -= BehaviorManager.instance.deltaTime;
		}
		if (m_TreasureGrabbingError > 10)
		{
			return TaskStatus.Success;
		}
		if (m_TreasureBothHandGrabbingCheck > 20)
		{
			return TaskStatus.Success;
		}
		return base.OnUpdate();
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, !HasArrived(), punch: false, headPunch: false, kick: false, m_RunningTimeInSec > 0f);
		}
	}

	protected override bool HasArrived()
	{
		if (base.curCfPlayerContext.GetMyCampContext() == null || m_Target == null)
		{
			return true;
		}
		bool inside = false;
		float dis = float.MaxValue;
		base.curCfSceneContext.GetBoundBoxResults(base.curCfPlayerContext.GetCurrentDestZone(), m_Target.GetPosition(), ref inside, ref dis);
		return inside;
	}

	protected override void Stop()
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.EnablePathFinding(flag: false);
		}
		Execute(0f, 0f, jumpByHeight: false);
	}

	protected override Vector3 NextFramePos()
	{
		if (m_TreasureBothHandGrabbingCheck > 10)
		{
			return (m_Target == null) ? base.curPlayerContext.GetPosition() : m_Target.GetPosition();
		}
		return base.NextFramePos();
	}

	protected void HandleCounter_TreasureGrabbingCheck()
	{
		if (m_Target == null)
		{
			m_Target = base.curCfPlayerContext.GetGrabbedTreasure();
			return;
		}
		bool flag = false;
		if (m_Target.IsGrabbedByTeammates(base.curCfPlayerContext))
		{
			m_TreasureGrabbingError += 3;
			flag = true;
		}
		bool flag2 = false;
		if (m_Target.IsGrabbedByEnemies(base.curCfPlayerContext))
		{
			m_TreasureGrabbingError += 2;
			flag2 = true;
		}
		bool flag3 = base.curCfPlayerContext.IsGrabbing(m_Target);
		if (!flag3)
		{
			m_TreasureGrabbingError++;
		}
		else if (!flag2 && !flag && flag3)
		{
			m_TreasureGrabbingError = 0;
		}
	}

	protected void HandleCounter_DeliverDistanceCheck()
	{
		if (base.curCfPlayerContext.IsGrabbing(m_Target) && !m_Target.IsGrabbedByTeammates(base.curCfPlayerContext) && !m_Target.IsGrabbedByEnemies(base.curCfPlayerContext))
		{
			float num = Vector3.Distance(m_Target.GetPosition(), m_TreasureLastPosition);
			if (num < 2f)
			{
				Vector3 normalized = (m_Target.GetPosition() - base.curPlayerContext.GetPosition()).normalized;
				Execute(normalized.x, normalized.y, jumpByHeight: true);
			}
			m_TreasureLastPosition = m_Target.GetPosition();
			num = 0f;
		}
	}

	protected void HandleCounter_TreasureBothHandGrabbingCheck()
	{
		if (base.curCfPlayerContext.IsGrabbing(m_Target) && base.curCfPlayerContext.IsGrabbingDifferentObj() && !base.curCfPlayerContext.IsTwoTreasureGrabbed())
		{
			m_TreasureBothHandGrabbingCheck++;
		}
		else
		{
			m_TreasureBothHandGrabbingCheck = 0;
		}
	}

	protected void HandleCounter_RunCheck()
	{
		float num = Uti_SolidPower(base.curPlayerContext);
		float num2 = Random.Range(0f, 1f);
		if (num > num2)
		{
			m_RunningTimeInSec = 1f;
		}
	}
}
