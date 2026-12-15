using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class CastOffGrab : Fleed
{
	protected readonly int m_BeGrabbedThreshold = 10;

	protected int m_BeGrabbedTValue = 0;

	protected bool m_BehaviorValid = false;

	public readonly float r_scaleBeGrabbed = 20f;

	public override BehaviorType Behavior => BehaviorType.CastOffGrab;

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_BeGrabbedCheck, 0.1f);
		RegisterCounter(HandleCounter_BehaviorGapCheck, 0.1f, Counter.CountDown.UpdateTime);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
		m_BeGrabbedTValue /= 2;
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
	}

	protected void HandleCounter_BeGrabbedCheck()
	{
		if (base.curPlayerContext.IsGrabbed())
		{
			m_BeGrabbedTValue++;
		}
		else
		{
			m_BeGrabbedTValue = Mathf.Max(m_BeGrabbedTValue - 1, 0);
		}
	}

	protected void HandleCounter_BehaviorGapCheck()
	{
		m_BehaviorValid = true;
		if ((float)m_BeGrabbedTValue < (float)m_BeGrabbedThreshold / 2f)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventFleeComplete, base.curPlayerContext);
		}
	}

	protected override float Utility()
	{
		return UtilityFormula(m_BeGrabbedTValue >= m_BeGrabbedThreshold, r_scaleBeGrabbed, Uti_AcDurationInterval(BehaviorType.CastOffGrab));
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		bool flag = ((m_BehaviorValid && Random.Range(0f, 1f) > 0.5f) ? true : false);
		bool flag2 = ((m_BehaviorValid && Random.Range(0f, 1f) > 0.5f) ? true : false);
		m_BehaviorValid = false;
		base.curPlayerCtrl.DoBehavior(base.curPlayerContext.IsGrabbed() ? moveX : 0f, base.curPlayerContext.IsGrabbed() ? moveY : 0f, jump: false, grab: false, base.curPlayerContext.IsGrabbed() && flag, base.curPlayerContext.IsGrabbed() && flag, base.curPlayerContext.IsGrabbed() && flag2, base.curPlayerContext.IsGrabbed() && flag2);
	}

	public override void OnDrawGizmos()
	{
	}

	public static float UtilityFormula(bool isGrabbed, float scaleInDeadZone, float normalizedAcInvl)
	{
		return (isGrabbed ? 1f : 0f) * normalizedAcInvl * scaleInDeadZone;
	}
}
