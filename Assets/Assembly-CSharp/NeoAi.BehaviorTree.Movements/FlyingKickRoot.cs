using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

[TaskCategory("NeoAi")]
public class FlyingKickRoot : Attack
{
	private struct Distortion
	{
		public float distance;

		public float towards;
	}

	public enum Step
	{
		Invalid,
		Seek,
		Jump,
		Delay,
		Complete
	}

	protected Step m_Step = Step.Invalid;

	protected float m_DelayKickInSec = 0f;

	protected float m_DeadZoneIntensity = 0f;

	private Distortion m_Distortion = default(Distortion);

	public readonly float r_StartKickBaseDis = 0f;

	public readonly float r_DelayKickGap = 0.5f;

	public readonly float r_KickIntensityDec = 0.2f;

	protected Vector3 m_FlyingKickForecast = Vector3.zero;

	public readonly float r_scaleAcDuration = 5f;

	public readonly float r_scaleEnemy = 10f;

	public readonly float r_scaleHost = 5f;

	public Step curStep
	{
		get
		{
			return m_Step;
		}
		set
		{
			if (m_Step != value)
			{
				m_Step = value;
			}
		}
	}

	public override BehaviorType Behavior => BehaviorType.JumpKick;

	public float DistortionDistance => m_Distortion.distance;

	public float DistortionTowards => m_Distortion.towards;

	public FlyingKickRoot()
		: base(0.1f)
	{
		r_StartKickBaseDis = Random.Range(2f, 3.5f);
	}

	public override void OnAwake()
	{
		base.OnAwake();
		base.curPlayerContext.AddAction(HandleCounter_FlyingKickIntensityDec, r_KickIntensityDec);
		RegisterCounter(HandleCounter_FlyingKickDistortion, 1f, Counter.CountDown.UpdateTime);
		m_UnUpdatingInSec = 5f;
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: false, base.UnRunningInSec);
	}

	public override void OnStart()
	{
		base.OnStart();
		curStep = Step.Seek;
		m_DeadZoneIntensity = -1f;
		m_Distortion.distance = 0f;
		m_Distortion.towards = 0f;
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
		curStep = Step.Seek;
		m_DeadZoneIntensity = -1f;
		m_Distortion.distance = 0f;
		m_Distortion.towards = 0f;
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
		curStep = Step.Complete;
		m_DeadZoneIntensity = -1f;
	}

	protected void HandleCounter_FlyingKickIntensityDec()
	{
		if (m_DeadZoneIntensity > 0f)
		{
			m_DeadZoneIntensity -= r_KickIntensityDec;
		}
	}

	protected void HandleCounter_FlyingKickDistortion()
	{
		if (base.RunningInSec > 1.5f && m_Step == Step.Seek)
		{
			m_Distortion.distance += Random.Range(0.1f, 1f);
			m_Distortion.towards -= 0.2f;
		}
	}

	protected override float Utility()
	{
		if (base.curPlayerContext.IsDangerZone())
		{
			return 0f;
		}
		if (curStep == Step.Complete)
		{
			curStep = Step.Invalid;
			return 0f;
		}
		if (curStep != Step.Complete && curStep != 0)
		{
			return 15f;
		}
		IPlayerContext attackTarget = base.curPlayerCtrl.GetAttackTarget();
		if (attackTarget == null)
		{
			return 0f;
		}
		Vector3 vector = attackTarget.GetPosition() - base.curPlayerContext.GetPosition();
		vector = new Vector3(vector.x, 0f, vector.z).normalized;
		if (Vector3.Dot(base.curPlayerContext.GetDirectToDeadZone(), vector) >= 0.5f && base.curPlayerContext.GetDistanceToDeadZone() < 4f)
		{
			m_DeadZoneIntensity = 1f;
		}
		m_FlyingKickForecast = attackTarget.GetPosition() + vector * 5f;
		if (UtilityMovement.IntoDeadZone(base.curSceneContext, m_FlyingKickForecast) || attackTarget.IsDeadZone())
		{
			m_DeadZoneIntensity = 2f;
		}
		if (m_DeadZoneIntensity > 0f)
		{
			return 0f;
		}
		return UtilityFormula(Uti_SolidPower(base.curPlayerContext), r_scaleHost, Uti_JumpKickDisUti(attackTarget), Uti_Towards(attackTarget), r_scaleEnemy, Uti_DeactiveDuration(BehaviorType.JumpKick, DurationUti.GapRuning), Uti_ActiveDuration(BehaviorType.JumpKick), r_scaleAcDuration);
	}

	public override UtiltyBouns GetActiveHierarchyUtility()
	{
		if (base.IsRunning && (curStep == Step.Delay || curStep == Step.Jump))
		{
			return UtiltyBouns.Large;
		}
		return UtiltyBouns.None;
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		if (curStep == Step.Seek)
		{
			DoStep_Seek(moveX, moveY, jumpByHeight, behavior);
		}
		else if (curStep == Step.Jump)
		{
			DoStep_Jump(moveX, moveY, jumpByHeight, behavior);
		}
		else if (curStep == Step.Delay)
		{
			DoStep_Delay(moveX, moveY, jumpByHeight, behavior);
		}
		else if (curStep == Step.Invalid)
		{
			DoStep_Invalid(0f, 0f, jumpByHeight: false);
		}
	}

	private void ExecuteImpl(float moveX, float moveY, bool jumpByHeight, bool behavior = false, bool run = true)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, headPunch: false, !base.curPlayerContext.IsClimbing() && behavior, run || VeryCloseToEnemy());
		}
	}

	protected void DoStep_Seek(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		float[] array = ArrayPool<float>.Claim(5);
		array[0] = moveX;
		array[1] = moveY;
		array[2] = (jumpByHeight ? 1f : 0f);
		array[3] = 1f;
		array[4] = 0f;
		base.curPlayerContext.GetDifficultyContext().OnOverrideDifficultyExecute(this, array);
		moveX = array[0];
		moveY = array[1];
		jumpByHeight = array[2] > 0f;
		bool behavior2 = array[3] > 0f;
		if (array[4] > 0f)
		{
			m_DeadZoneIntensity = 1f;
		}
		ArrayPool<float>.Release(ref array);
		ExecuteImpl(moveX, moveY, jumpByHeight, behavior2);
	}

	protected void DoStep_Jump(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		ExecuteImpl(moveX, moveY, jumpByHeight: true);
		curStep = Step.Delay;
		m_DelayKickInSec = r_DelayKickGap;
	}

	protected void DoStep_Delay(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		m_DelayKickInSec -= BehaviorManager.instance.deltaTime;
		if (m_DelayKickInSec > 0f)
		{
			ExecuteImpl(moveX, moveY, jumpByHeight: false);
			return;
		}
		ExecuteImpl(moveX, moveY, jumpByHeight: false, behavior: true);
		curStep = Step.Complete;
		m_UpdateingInSec = 10f;
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, base.RunningInSec);
	}

	protected void DoStep_Invalid(float moveX, float moveY, bool jumpByHeight, bool behavior = false)
	{
		ExecuteImpl(0f, 0f, jumpByHeight: false, behavior: false, run: false);
	}

	public override void OnDrawGizmos()
	{
		base.OnDrawGizmos();
	}

	public static float UtilityFormula(float normalizedSolidPower, float scaleHost, float normalizedEnemyDis, float normalizedTowards, float scaleEnemy, float normalizedDeDur, float normalizedDur, float scaleAcDur)
	{
		return scaleAcDur * normalizedDur + normalizedDeDur * (normalizedEnemyDis * Mathf.Clamp01(normalizedTowards + 0.2f) * scaleEnemy + normalizedSolidPower * scaleHost);
	}
}
