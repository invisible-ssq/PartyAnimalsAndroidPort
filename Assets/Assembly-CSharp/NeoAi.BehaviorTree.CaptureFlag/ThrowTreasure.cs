using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using NeoAi.CaptureFlag;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

[TaskCategory("NeoAi/CaptureFlag")]
public class ThrowTreasure : CaptureFlagPatrol
{
	public readonly float r_DirectionFixGapTotal = 0.2f;

	protected const int m_TreasureGrabbingThreshold = 40;

	protected int m_TreasureGrabbingError = 0;

	protected bool m_ShouldGrab = false;

	protected bool m_ResetFlag = false;

	[SerializeField]
	protected IThrowObjContext m_Target = null;

	protected ICfTreasureContext m_Treasure = null;

	protected bool m_ChangingTowards = false;

	protected float m_ChargeThrowTimer = 0f;

	protected Vector3 m_PlayerLastPosition;

	protected int m_DoTowardsError = 0;

	private Vector3 m_PreCheckTargetPos = Vector3.zero;

	private bool m_ForceDirectionFix = false;

	public override BehaviorType Behavior => BehaviorType.ThrowTreasure;

	public override void OnAwake()
	{
		base.OnAwake();
		m_Target = base.curCfSceneContext.GetMyNearestThrowPos(base.curPlayerContext);
		m_Treasure = base.curCfPlayerContext.GetGrabbedTreasure();
		m_IsSteerDir = false;
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_WalkingDistanceCheck, 5f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_TreasureGrabbingCheck, 0.1f, Counter.CountDown.UpdateTime);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventGrabWeaponObstruct, HandleEvent_GrabTreasureObstruct);
	}

	public override TaskStatus OnUpdate()
	{
		UpdateCounters();
		if (!base.curCfPlayerContext.IsGrabbing(m_Treasure) && base.curCfPlayerContext.GetMyCampContext().GetZoneAdministorContext().IsTreasureHolding(m_Treasure))
		{
			return TaskStatus.Success;
		}
		if (m_TreasureGrabbingError > 40)
		{
			return TaskStatus.Success;
		}
		if (HasArrived())
		{
			m_ChangingTowards = true;
		}
		if (m_ChangingTowards)
		{
			DoTowards();
		}
		else
		{
			DoSeek();
		}
		return TaskStatus.Running;
	}

	public override void OnStart()
	{
		m_Target = base.curCfSceneContext.GetMyNearestThrowPos(base.curPlayerContext);
		m_Treasure = base.curCfPlayerContext.GetGrabbedTreasure();
		m_TreasureGrabbingError = 0;
		m_ChangingTowards = false;
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = base.curCfSceneContext.GetMyNearestThrowPos(base.curPlayerContext);
		m_Treasure = base.curCfPlayerContext.GetGrabbedTreasure();
		m_TreasureGrabbingError = 0;
		m_ChangingTowards = false;
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		base.OnInterrupt(runTask);
	}

	protected virtual void DoTowards()
	{
		if (m_Target == null || m_Treasure == null)
		{
			return;
		}
		Vector3 zero = Vector3.zero;
		bool flag = true;
		Vector3 normalized = (m_Treasure.GetPosition() - base.curPlayerContext.GetPosition()).normalized;
		normalized.y = 0f;
		Vector3 throwDirection = m_Target.GetThrowDirection();
		Vector3 vector = normalized - m_Target.GetThrowDirection();
		bool flag2 = (normalized - m_Target.GetThrowDirection()).magnitude < 1f;
		if (flag2 && base.curCfPlayerContext.IsGrabbingBothHands(m_Treasure))
		{
			m_ChargeThrowTimer += BehaviorManager.instance.deltaTime;
			if (m_ChargeThrowTimer > 3f)
			{
				m_ChargeThrowTimer = 0f;
			}
			zero = m_Target.GetThrowDirection();
		}
		else
		{
			flag = (normalized - base.curPlayerContext.GetForward()).magnitude < 1.5f;
			zero = ((!(base.curCfPlayerContext.IsGrabbingBothHands(m_Treasure) && flag)) ? normalized.normalized : m_Target.GetThrowDirection());
		}
		float x = zero.x;
		float z = zero.z;
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(x, z, jump: false, flag, flag2 && m_ChargeThrowTimer < 1.5f, headPunch: false, kick: false, run: false);
		}
	}

	protected void HandleEvent_GrabTreasureObstruct(IPlayerContext player)
	{
		if (player.GetId() == base.curPlayerContext.GetId())
		{
			m_ResetFlag = true;
		}
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, jumpByHeight, m_ShouldGrab, punch: false, headPunch: false, kick: false, run: false);
		}
	}

	protected void HandleCounter_DirectionFix()
	{
		Vector3 throwPosition = m_Target.GetThrowPosition();
		if (m_WayPoints.Count <= 0 || !(Vector3.Magnitude(throwPosition - m_PreCheckTargetPos) < 1f) || m_ForceDirectionFix)
		{
			m_PreCheckTargetPos = throwPosition;
			m_ForceDirectionFix = false;
			CalculateWayPoints();
			NextWayPoint();
		}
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
		if (Vector3.Magnitude(base.curPlayerContext.GetPosition() - m_WayPoints[m_WaypointIndex]) < num)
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
		Vector3 throwPosition = m_Target.GetThrowPosition();
		Vector3 throwDirection = m_Target.GetThrowDirection();
		Vector3 normalized = (base.curPlayerContext.GetPosition() - throwPosition).normalized;
		Vector3 vector = Vector3.Cross(throwDirection, normalized);
		Vector3 zero = Vector3.zero;
		zero = ((vector.y > 0f) ? new Vector3(throwDirection.z, 0f, 0f - throwDirection.x).normalized : ((!(vector.y < 0f)) ? throwDirection : new Vector3(0f - throwDirection.z, 0f, throwDirection.x).normalized));
		Vector3 item = throwPosition + zero * 0.1f;
		m_WayPoints.Add(item);
	}

	protected void HandleCounter_WalkingDistanceCheck()
	{
		if (!m_ChangingTowards)
		{
			float num = Vector3.Distance(base.curPlayerContext.GetPosition(), m_PlayerLastPosition);
			if (num < 2f)
			{
				Vector3 forward = base.curPlayerContext.GetForward();
				Execute(forward.x, forward.y, jumpByHeight: true);
			}
		}
		else
		{
			m_DoTowardsError++;
			if (m_DoTowardsError > 1)
			{
				Execute(0f, 0f, jumpByHeight: true);
				m_DoTowardsError = 0;
			}
		}
		m_PlayerLastPosition = base.curPlayerContext.GetPosition();
	}

	private void HandleCounter_TreasureGrabbingCheck()
	{
		m_ShouldGrab = !base.curCfPlayerContext.IsGrabbingObjs() || base.curCfPlayerContext.IsTreasureGrabbed();
		if (m_Treasure == null)
		{
			m_Treasure = base.curCfPlayerContext.GetGrabbedTreasure();
			m_TreasureGrabbingError++;
			return;
		}
		bool flag = false;
		if (m_Treasure.IsGrabbedByTeammates(base.curCfPlayerContext))
		{
			m_TreasureGrabbingError += 3;
			flag = true;
		}
		bool flag2 = false;
		if (m_Treasure.IsGrabbedByEnemies(base.curCfPlayerContext))
		{
			m_TreasureGrabbingError += 2;
			flag2 = true;
		}
		if (!base.curCfPlayerContext.IsGrabbing(m_Treasure))
		{
			m_TreasureGrabbingError++;
		}
		else if (!flag2 && !flag)
		{
			m_TreasureGrabbingError = 0;
		}
	}
}
