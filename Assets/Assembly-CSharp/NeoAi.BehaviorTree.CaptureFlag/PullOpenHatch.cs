using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
public class PullOpenHatch : CaptureFlagPatrol
{
	public readonly float r_DirectionFixGapTotal = 0.2f;

	protected bool m_ResetFlag = false;

	[SerializeField]
	protected ICfOpenHatchContext m_Target = null;

	protected bool m_ChangingTowards = false;

	protected float m_ChangingTowardsInSec = 0f;

	protected float m_RunningTimeInSec = 0f;

	private Vector3 m_PreCheckTargetPos = Vector3.zero;

	private bool m_ForceDirectionFix = false;

	public override BehaviorType Behavior => BehaviorType.PullOpenHatch;

	protected float ChangingTowardsInSec => (!m_ChangingTowards) ? 0f : (base.RunningInSec - m_ChangingTowardsInSec);

	public override void OnAwake()
	{
		base.OnAwake();
		m_Target = base.curCfPlayerContext.GetMyOpenHatchContext();
		m_IsSteerDir = false;
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_RunCheck, 1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_OpenHatchCheck, 0.5f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_JumpCheck, 4f, Counter.CountDown.UpdateTime);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventGrabWeaponObstruct, HandleEvent_GrabTreasureObstruct);
	}

	public override TaskStatus OnUpdate()
	{
		if (m_RunningTimeInSec >= 0f)
		{
			m_RunningTimeInSec -= BehaviorManager.instance.deltaTime;
		}
		UpdateCounters();
		if (!ShouldPullHatch())
		{
			base.curCfSceneContext.DoneGrabbingHatch(base.curPlayerContext);
		}
		if (HasArrived())
		{
			m_ChangingTowards = true;
			m_ChangingTowardsInSec = base.RunningInSec;
		}
		if (m_ChangingTowards)
		{
			DoTowards();
		}
		else
		{
			DoSeek();
		}
		if (base.curCfPlayerContext.IsOpenHatchGrabbed())
		{
			DoPullHatch();
			if (m_Target.GetIsInCoolDown())
			{
				base.curCfSceneContext.DoneGrabbingHatch(base.curPlayerContext);
			}
		}
		return TaskStatus.Running;
	}

	public override void OnStart()
	{
		m_Target = base.curCfPlayerContext.GetMyOpenHatchContext();
		m_ChangingTowards = false;
		m_RunningTimeInSec = 0f;
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = base.curCfPlayerContext.GetMyOpenHatchContext();
		m_ChangingTowards = false;
		m_RunningTimeInSec = 0f;
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.curCfSceneContext.DoneGrabbingHatch(base.curPlayerContext);
		m_Target = null;
		base.OnInterrupt(runTask);
	}

	protected bool ShouldPullHatch()
	{
		if (base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetPossessedAssessment() < 5)
		{
			return false;
		}
		if (base.curCfPlayerContext.GetMyOpenHatchContext().GetIsInCoolDown())
		{
			return false;
		}
		if (base.curCfSceneContext.GetHatchGrabberForMe(base.curPlayerContext) != base.curPlayerContext)
		{
			return false;
		}
		if (base.curPlayerContext.IsWeaponGrabbed())
		{
			return false;
		}
		return true;
	}

	protected override bool HasArrived()
	{
		if (m_Target == null)
		{
			return true;
		}
		if (m_WayPoints.Count == 0)
		{
			return true;
		}
		if (m_WaypointIndex < 0)
		{
			return true;
		}
		float num = 1f;
		if (Vector3.Magnitude(base.curPlayerContext.GetPosition() - m_WayPoints[m_WaypointIndex]) < num && base.curPlayerContext.GetPosition().y - m_WayPoints[m_WaypointIndex].y < heightGapWhenNav)
		{
			if (m_WayPoints.Count - 1 == m_WaypointIndex)
			{
				return true;
			}
			NextWayPoint();
			return false;
		}
		return false;
	}

	protected override void CalculateWayPoints()
	{
		base.CalculateWayPoints();
		if (m_Target == null)
		{
			m_WayPoints.Add(Vector3.zero);
			return;
		}
		Vector3 position = m_Target.GetPosition();
		Vector3 pullDirection = m_Target.GetPullDirection();
		Vector3 normalized = (base.curPlayerContext.GetPosition() - position).normalized;
		Vector3 vector = Vector3.Cross(pullDirection, normalized);
		Vector3 zero = Vector3.zero;
		zero = ((vector.y > 0f) ? new Vector3(pullDirection.z, 0f, 0f - pullDirection.x).normalized : ((!(vector.y < 0f)) ? pullDirection : new Vector3(0f - pullDirection.z, 0f, pullDirection.x).normalized));
		Vector3 item = position + zero * 0.1f;
		m_WayPoints.Add(item);
	}

	protected virtual void DoTowards()
	{
		if (m_Target != null)
		{
			Vector3 position = m_Target.GetPosition();
			Vector3 normalized = (position - base.curPlayerContext.GetPosition()).normalized;
			Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
			float moveX = normalized2.x;
			float moveY = normalized2.z;
			Vector3 normalized3 = (position - m_WayPoints[m_WayPoints.Count - 1]).normalized;
			bool flag = false;
			Vector3 position2 = base.curPlayerContext.GetPosition();
			float num = Vector3.Magnitude(position - base.curPlayerContext.GetPosition());
			if (Vector3.Magnitude(position - base.curPlayerContext.GetPosition()) < 0.75f)
			{
				moveX = 0f;
				moveY = 0f;
				flag = true;
			}
			bool flag2 = base.curCfPlayerContext.IsGrabbingObjs() && !base.curCfPlayerContext.IsOpenHatchGrabbed();
			if (flag2)
			{
				m_ForceDirectionFix = true;
				HandleCounter_DirectionFix();
			}
			if (base.curPlayerCtrl != null)
			{
				base.curPlayerCtrl.DoBehavior(moveX, moveY, jump: false, flag && !flag2, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	protected virtual void DoPullHatch()
	{
		float x = m_Target.GetPullDirection().x;
		float z = m_Target.GetPullDirection().z;
		base.curPlayerCtrl.DoBehavior(x, z, jump: false, grab: true, punch: false, headPunch: false, kick: false, run: false);
	}

	protected void HandleEvent_GrabTreasureObstruct(IPlayerContext player)
	{
		if (player.GetId() == base.curPlayerContext.GetId())
		{
			m_ResetFlag = true;
		}
	}

	protected void HandleCounter_DirectionFix()
	{
		Vector3 position = m_Target.GetPosition();
		if (m_WayPoints.Count <= 0 || !(Vector3.Magnitude(position - m_PreCheckTargetPos) < 1f) || m_ForceDirectionFix)
		{
			m_PreCheckTargetPos = position;
			m_ForceDirectionFix = false;
			CalculateWayPoints();
			NextWayPoint();
		}
	}

	protected void HandleCounter_OpenHatchCheck()
	{
		if (m_Target != null && m_Target != null && !HasArrived())
		{
			m_ChangingTowards = false;
		}
	}

	protected void HandleCounter_RunCheck()
	{
		float num = Uti_SolidPower(base.curPlayerContext);
		float num2 = Random.Range(0f, 1f);
		if (num > num2 && base.curCfPlayerContext.IsOpenHatchGrabbed())
		{
			m_RunningTimeInSec = 1f;
		}
	}

	protected void HandleCounter_JumpCheck()
	{
		if (!base.curCfPlayerContext.IsOpenHatchGrabbed())
		{
			float x = base.curPlayerContext.GetForward().x;
			float z = base.curPlayerContext.GetForward().z;
			Execute(x, z, jumpByHeight: true);
		}
	}

	protected override float Utility()
	{
		return ShouldPullHatch() ? 20f : 0f;
	}
}
