using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
public class GrabTreasure : CaptureFlagPatrol
{
	public readonly float r_DirectionFixGapTotal = 0.2f;

	protected bool m_ResetFlag = false;

	[SerializeField]
	protected ICfTreasureContext m_Target = null;

	protected bool m_ChangingTowards = false;

	protected float m_ChangingTowardsInSec = 0f;

	protected float m_RunningTimeInSec = 0f;

	protected float m_GrabAttempTimeInSec = 0f;

	protected float m_AbandoneTargetThreshold = 5f;

	protected Vector3 m_LastPos = Vector3.zero;

	[SerializeField]
	protected readonly bool m_NeedGrabbingBothHand = false;

	private Vector3 m_PreCheckTargetPos = Vector3.zero;

	private bool m_ForceDirectionFix = false;

	public float r_scaleAcDur = 2f;

	public override BehaviorType Behavior => BehaviorType.GrabTreasure;

	protected float ChangingTowardsInSec => (!m_ChangingTowards) ? 0f : (base.RunningInSec - m_ChangingTowardsInSec);

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_RunCheck, 1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_TreasureCheck, 0.5f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_WalkingDistanceCheck, 3f, Counter.CountDown.UpdateTime);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventGrabWeaponObstruct, HandleEvent_GrabTreasureObstruct);
	}

	public override TaskStatus OnUpdate()
	{
		if (m_RunningTimeInSec >= 0f)
		{
			m_RunningTimeInSec -= BehaviorManager.instance.deltaTime;
		}
		if (m_Target == null)
		{
			m_Target = ChooseTarget();
			return TaskStatus.Running;
		}
		UpdateCounters();
		if (HasArrived())
		{
			m_GrabAttempTimeInSec += BehaviorManager.instance.deltaTime;
			if (m_GrabAttempTimeInSec > m_AbandoneTargetThreshold)
			{
				m_Target = ChooseTarget(m_Target);
				m_GrabAttempTimeInSec = 0f;
				return TaskStatus.Running;
			}
			m_ChangingTowards = true;
			m_ChangingTowardsInSec = base.RunningInSec;
		}
		else
		{
			m_GrabAttempTimeInSec = 0f;
		}
		if (m_ChangingTowards)
		{
			DoTowards();
		}
		if (!m_ChangingTowards)
		{
			DoSeek();
		}
		if (m_Target != null && m_Target.IsGrabbedBy(base.curCfPlayerContext))
		{
			return TaskStatus.Success;
		}
		return TaskStatus.Running;
	}

	public override void OnStart()
	{
		m_Target = ChooseTarget();
		m_ChangingTowards = false;
		m_RunningTimeInSec = 0f;
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = ChooseTarget();
		m_ChangingTowards = false;
		m_RunningTimeInSec = 0f;
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		m_GrabAttempTimeInSec = 0f;
		base.OnInterrupt(runTask);
	}

	protected override bool HasArrived()
	{
		if (m_Target == null)
		{
			return false;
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
		Vector3 closestPointOnBound = m_Target.GetClosestPointOnBound(base.curPlayerContext.GetPosition());
		Vector3 forward = m_Target.GetForward();
		Vector3 normalized = (base.curPlayerContext.GetPosition() - closestPointOnBound).normalized;
		Vector3 vector = Vector3.Cross(forward, normalized);
		Vector3 zero = Vector3.zero;
		zero = ((vector.y > 0f) ? new Vector3(forward.z, 0f, 0f - forward.x).normalized : ((!(vector.y < 0f)) ? forward : new Vector3(0f - forward.z, 0f, forward.x).normalized));
		Vector3 item = closestPointOnBound + zero * 0.1f;
		m_WayPoints.Add(item);
	}

	protected virtual void DoTowards()
	{
		if (m_Target != null)
		{
			Vector3 closestPointOnBound = m_Target.GetClosestPointOnBound(base.curPlayerContext.GetPosition());
			Vector3 normalized = (closestPointOnBound - base.curPlayerContext.GetPosition()).normalized;
			Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
			float moveX = normalized2.x;
			float moveY = normalized2.z;
			Vector3 normalized3 = (closestPointOnBound - m_WayPoints[m_WayPoints.Count - 1]).normalized;
			bool flag = false;
			if (Vector3.Magnitude(closestPointOnBound - base.curPlayerContext.GetPosition()) < 0.75f)
			{
				moveX = 0f;
				moveY = 0f;
				flag = true;
			}
			if (base.curPlayerCtrl != null)
			{
				base.curPlayerCtrl.DoBehavior(moveX, moveY, jump: false, flag && !m_ForceDirectionFix, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, headPunch: false, kick: false, m_RunningTimeInSec > 0f);
		}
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
		Vector3 closestPointOnBound = m_Target.GetClosestPointOnBound(base.curPlayerContext.GetPosition());
		if (m_WayPoints.Count <= 0 || !(Vector3.Magnitude(closestPointOnBound - m_PreCheckTargetPos) < 1f) || m_ForceDirectionFix)
		{
			m_PreCheckTargetPos = closestPointOnBound;
			m_ForceDirectionFix = false;
			CalculateWayPoints();
			NextWayPoint();
		}
	}

	protected void HandleCounter_TreasureCheck()
	{
		if (m_Target != null)
		{
			if (base.curCfPlayerContext.IsGrabbingObjs() && !m_Target.IsGrabbedBy(base.curCfPlayerContext))
			{
				m_ForceDirectionFix = true;
			}
			if (m_Target.IsGrabbed() && !m_Target.IsGrabbedBy(base.curCfPlayerContext))
			{
				m_Target = ChooseTarget(m_Target);
			}
			if (m_Target != null && !HasArrived())
			{
				m_ChangingTowards = false;
			}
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

	protected void HandleCounter_WalkingDistanceCheck()
	{
		if (Vector3.Distance(base.curPlayerContext.GetPosition(), m_LastPos) < 1f)
		{
			Vector3 normalized = (m_Target.GetPosition() - base.curPlayerContext.GetPosition()).normalized;
			Execute(normalized.x, normalized.y, jumpByHeight: true);
		}
		m_LastPos = base.curPlayerContext.GetPosition();
	}

	private ICfTreasureContext ChooseTarget(ICfTreasureContext exclude = null)
	{
		ICfTreasureContext cfTreasureContext = null;
		if (base.curCfPlayerContext.GetProfession() == Profession.DeliverBoy || base.curCfPlayerContext.GetProfession() == Profession.ThrowBoy)
		{
			cfTreasureContext = base.curCfSceneContext.GetNearestTreasure(base.curCfPlayerContext, checkValid: true, exclude);
		}
		if (base.curCfPlayerContext.GetProfession() == Profession.Gatekeeper)
		{
			IEnumerable<ICfTreasureContext> treasuresNearBy = base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().GetTreasuresNearBy();
			if (treasuresNearBy.GetEnumerator().Current == null)
			{
				cfTreasureContext = base.curCfSceneContext.GetNearestTreasure(base.curCfPlayerContext, checkValid: true, exclude);
			}
			else
			{
				IEnumerator<ICfTreasureContext> enumerator = treasuresNearBy.GetEnumerator();
				if (enumerator.MoveNext())
				{
					cfTreasureContext = enumerator.Current;
				}
			}
		}
		if (base.curCfPlayerContext.GetProfession() == Profession.Attacker)
		{
			IEnumerable<ICfTreasureContext> treasuresHolding = base.curCfPlayerContext.GetEnemyCampContext().GetZoneAdministorContext().GetTreasuresHolding();
			IEnumerator<ICfTreasureContext> enumerator2 = treasuresHolding.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				cfTreasureContext = enumerator2.Current;
			}
			if (cfTreasureContext == null)
			{
				treasuresHolding = base.curCfPlayerContext.GetEnemyCampContext().GetZoneAdministorContext().GetTreasuresNearBy();
				enumerator2 = treasuresHolding.GetEnumerator();
				if (enumerator2.MoveNext())
				{
					cfTreasureContext = enumerator2.Current;
				}
			}
		}
		return cfTreasureContext;
	}

	public override void OnEnd()
	{
	}

	protected override float Utility()
	{
		ICfZoneAdministorContext zoneAdministorContext = base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext();
		if (base.curCfPlayerContext.GetProfession() == Profession.DeliverBoy || base.curCfPlayerContext.GetProfession() == Profession.ThrowBoy)
		{
			List<ICfTreasureContext> list = ListPool<ICfTreasureContext>.Claim();
			base.curCfSceneContext.GetValidTreasures(base.curCfPlayerContext, 100f, list);
			float result = 8f * Mathf.Min(list.Count, 5f) / 5f;
			ListPool<ICfTreasureContext>.Release(list);
			return result;
		}
		if (base.curCfPlayerContext.GetProfession() == Profession.Gatekeeper)
		{
			IEnumerable<ICfTreasureContext> treasuresNearBy = zoneAdministorContext.GetTreasuresNearBy();
			float num = 0f;
			IEnumerator<ICfTreasureContext> enumerator = treasuresNearBy.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ICfTreasureContext current = enumerator.Current;
				float num2 = Uti_Distance(current.GetPosition(), zoneAdministorContext.GetPosition());
				num += num2 * 2f;
			}
			float num3 = Uti_ActiveDuration(BehaviorType.GrabTreasure);
			return num + num3 * r_scaleAcDur * ((num > 0f) ? 1f : 0f);
		}
		if (base.curCfPlayerContext.GetProfession() == Profession.None)
		{
			return 5f;
		}
		return 0f;
	}

	public static float UtilityFormula_Gatekeeper(float normalizedDis, float scaleDis, float normalizedDur, float scaleAcDur)
	{
		return normalizedDis * scaleDis + normalizedDur * scaleAcDur;
	}
}
