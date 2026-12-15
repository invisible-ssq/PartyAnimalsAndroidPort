using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class DirectThrow : Patrol
{
	protected enum State
	{
		None,
		Seeking,
		Grabbing,
		Throwing,
		Finish
	}

	protected IPlayerContext m_Target = null;

	protected State m_ExcState = State.None;

	protected readonly float r_DirectionFixGapTotal = 0.2f;

	protected readonly float r_CalDeadZoneGapTotal = 0.1f;

	protected float m_GrabbingBegin = 0f;

	protected Vector3 m_PreSeekPosition = Vector3.zero;

	protected int m_SeekObstructCount = 0;

	public static readonly float r_ScaleDisDir = 8f;

	public static readonly float r_ScaleAcDur = 10f;

	public override BehaviorType Behavior => BehaviorType.DirectThrow;

	protected float GrabbingDur
	{
		get
		{
			if (m_ExcState != State.Grabbing)
			{
				return -1f;
			}
			return base.RunningInSec - m_GrabbingBegin;
		}
	}

	protected bool isGrabbing(IPlayerContext target)
	{
		if (m_Target == null)
		{
			return false;
		}
		return base.curPlayerContext.IsGrabbing(m_Target);
	}

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_CheckSeekObstruct, 0.1f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_CalDeadZoneInfo, r_CalDeadZoneGapTotal, Counter.CountDown.UpdateTime);
		m_FlockFunc = (IPlayerContext a, IPlayerContext b) => (a.GetPosition() - b.GetPosition()).magnitude <= 5f + b.GetActionRadius() && b.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Normal && a != b && b != m_Target;
		m_IsSteerDir = false;
	}

	public override void OnStart()
	{
		base.OnStart();
		m_ExcState = State.Seeking;
		m_Target = base.curPlayerCtrl.GetAttackTarget();
		m_IsUpdating = true;
		m_SeekObstructCount = 0;
		CalculateWayPoints();
		NextWayPoint();
	}

	public override TaskStatus OnUpdate()
	{
		UpdateCounters();
		if (m_ExcState == State.Finish)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
		if (base.curPlayerCtrl.GetAttackTarget() == null)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
		switch (m_ExcState)
		{
		case State.Seeking:
			OnUpdateSeeking();
			break;
		case State.Grabbing:
			OnUpdateGrabbing();
			break;
		case State.Throwing:
			OnUpdateThrowing();
			break;
		}
		return TaskStatus.Running;
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
		m_ExcState = State.Seeking;
		m_Target = base.curPlayerCtrl.GetAttackTarget();
		m_IsUpdating = true;
		m_SeekObstructCount = 0;
		CalculateWayPoints();
		NextWayPoint();
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		m_ExcState = State.None;
		base.OnInterrupt(runTask);
	}

	protected virtual void OnUpdateSeeking()
	{
		DoSeek();
		if (HasArrived())
		{
			m_GrabbingBegin = base.RunningInSec;
			m_ExcState = State.Grabbing;
		}
		if (m_Target == null)
		{
			return;
		}
		if (base.curPlayerContext.GetDistanceToDeadZone() < 0.5f)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
		if (!base.curPlayerContext.IsReachable(m_Target, base.curSceneContext))
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		m_Target.GetAllEnemys(list, 100f);
		List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
		int num = 0;
		float sqrMagnitude = (base.curPlayerContext.GetPosition() - m_Target.GetPosition()).sqrMagnitude;
		float num2 = 0f;
		float num3 = 10000f;
		while (enumerator.MoveNext())
		{
			IPlayerContext current = enumerator.Current;
			if (current.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Normal)
			{
				float sqrMagnitude2 = (current.GetPosition() - m_Target.GetPosition()).sqrMagnitude;
				if (num2 < sqrMagnitude2)
				{
					num2 = sqrMagnitude2;
				}
				if (num3 > sqrMagnitude2)
				{
					num3 = sqrMagnitude2;
				}
				num++;
			}
		}
		ListPool<IPlayerContext>.Release(list);
		int num4 = 2;
		if (num >= num4 && sqrMagnitude - num3 * 3f > 0f)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
	}

	protected virtual void OnUpdateGrabbing()
	{
		DoGrab();
		if (isGrabbing(m_Target))
		{
			m_ExcState = State.Throwing;
		}
		if (!base.curPlayerContext.IsReachable(m_Target, base.curSceneContext))
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
	}

	protected virtual void OnUpdateThrowing()
	{
		DoThrow();
		if (throwValid() || !isGrabbing(m_Target))
		{
			if (base.curPlayerCtrl != null)
			{
				base.curPlayerCtrl.DoBehavior(0f, 0f, jump: false, grab: false, punch: false, headPunch: false, kick: false, run: false);
			}
			m_ExcState = State.Finish;
		}
	}

	protected override void DoSeek()
	{
		Vector3 vector = Position();
		Vector3 normalized = (NextFramePos() - vector).normalized;
		Vector3 dir = new Vector3(normalized.x, 0f, normalized.z).normalized;
		DoFlockBehavior(ref dir);
		DoFinalDirModifiy(ref dir);
		float x = dir.x;
		float z = dir.z;
		bool jump = false;
		for (int i = 0; i < m_CheckHeightSteps.Length; i++)
		{
			float num = m_CheckHeightSteps[i];
			if (!base.curPlayerContext.IsJump() && base.curSceneContext != null)
			{
				float sceneHeight = base.curSceneContext.GetSceneHeight(vector + dir * num);
				if (sceneHeight - vector.y > heightGapWhenNav && sceneHeight - vector.y < 2.5f)
				{
					m_JumpExecuteInertia = m_JumpExecuteGap;
					jump = true;
					break;
				}
			}
		}
		if (m_JumpExecuteInertia > 0f)
		{
			m_JumpExecuteInertia -= BehaviorManager.instance.deltaTime;
			jump = true;
		}
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(x, z, jump, grab: false, punch: false, headPunch: false, kick: false, run: true);
		}
	}

	private void DoGrab()
	{
		if (m_Target != null)
		{
			Vector3 normalized = (m_WayPoints[0] - base.curPlayerContext.GetPosition()).normalized;
			Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
			float x = normalized2.x;
			float z = normalized2.z;
			if (base.curPlayerCtrl != null)
			{
				base.curPlayerCtrl.DoBehavior(x, z, jump: false, grab: true, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	protected virtual void DoThrow()
	{
		Vector3 vector = base.curPlayerContext.GetDirectToDeadZone();
		if (!throwValid_Dis() && !base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector * 1f))
		{
			Vector3 vector2 = vector;
			Vector3 vector3 = vector;
			for (int i = 0; i < 8; i++)
			{
				vector2 = Matrix4x4.Rotate(Quaternion.Euler(0f, 10f, 0f)) * vector2;
				if (base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector2 * 1f))
				{
					vector = vector2;
					break;
				}
				vector3 = Matrix4x4.Rotate(Quaternion.Euler(0f, -10f, 0f)) * vector3;
				if (base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition() + vector3 * 1f))
				{
					vector = vector3;
					break;
				}
			}
		}
		if (base.curPlayerContext.GetDistanceToDeadZone() < 3f)
		{
			Vector3 vector4 = m_Target.GetSolidTransform().position - base.curPlayerContext.GetPosition();
			Vector3 normalized = new Vector3(vector4.x, 0f, vector4.z).normalized;
			float num = Vector3.Dot(normalized, base.curPlayerContext.GetDirectToDeadZone());
			if (num < 0.5f)
			{
				vector = normalized * -1f;
			}
		}
		Vector3 normalized2 = new Vector3(vector.x, 0f, vector.z).normalized;
		float moveX = normalized2.x;
		float moveY = normalized2.z;
		bool punch = base.curPlayerContext.GetDistanceToDeadZone() < 5f;
		if (base.curPlayerContext.GetDistanceToDeadZone() < 0.5f)
		{
			moveX = 0f;
			moveY = 0f;
		}
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, jump: false, grab: true, punch, headPunch: false, kick: false, run: true);
		}
	}

	protected void HandleCounter_CheckSeekObstruct()
	{
		if (m_ExcState != State.Throwing)
		{
			if ((m_PreSeekPosition - base.curPlayerContext.GetPosition()).magnitude < 0.2f)
			{
				m_SeekObstructCount++;
			}
			else
			{
				m_SeekObstructCount = Mathf.Max(m_SeekObstructCount - 1, 0);
			}
			if (m_SeekObstructCount > 10)
			{
				base.curSceneContext.SendEvent(SceneEvent.eventThrowObstruct, base.curPlayerContext);
			}
			m_PreSeekPosition = base.curPlayerContext.GetPosition();
		}
	}

	protected virtual void HandleCounter_DirectionFix()
	{
		CalculateWayPoints();
		NextWayPoint();
	}

	protected virtual void HandleCounter_CalDeadZoneInfo()
	{
		if (m_ExcState == State.Throwing)
		{
			base.curPlayerContext.CalcaulteDeadZoneInfo(base.curSceneContext);
		}
	}

	protected virtual bool throwValid()
	{
		if (base.curPlayerContext.IsDeadZone() || base.curPlayerContext.GetDistanceToDeadZone() < 0.5f)
		{
			return true;
		}
		return throwValid_Dis() && throwValid_Vel() && throwValid_HoldingBoost();
	}

	protected bool throwValid_Dis()
	{
		return base.curPlayerContext.GetDistanceToDeadZone() < 1.5f;
	}

	protected bool throwValid_Vel()
	{
		return true;
	}

	protected bool throwValid_HoldingBoost()
	{
		return GrabbingDur > 1f;
	}

	protected override void CalculateWayPoints()
	{
		base.CalculateWayPoints();
		float[] array = ArrayPool<float>.Claim(4);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = 0f;
		}
		base.curPlayerContext.GetDifficultyContext().OnOverrideDifficultyExecute(this, array);
		bool flag = array[0] > 0f;
		Vector3 item = new Vector3(array[1], array[2], array[3]);
		ArrayPool<float>.Release(ref array);
		if (!flag)
		{
			base.curSceneContext.SendEvent(SceneEvent.eventThrowComplete, base.curPlayerContext);
		}
		m_WayPoints.Add(item);
	}

	protected override void NextWayPoint()
	{
		if (m_WayPoints.Count != 0)
		{
			m_WaypointIndex = Mathf.Min(m_WaypointIndex + 1, m_WayPoints.Count - 1);
			base.curPlayerCtrl.Target(m_WayPoints[m_WaypointIndex], keepTarget: true);
		}
	}

	protected override float Utility()
	{
		if (base.curPlayerContext.IsWeaponGrabbed())
		{
			return 0f;
		}
		m_Target = base.curPlayerCtrl.GetAttackTarget();
		if (m_Target == null)
		{
			return 0f;
		}
		if (!m_Target.IsUnbalance())
		{
			return 0f;
		}
		return UtilityFormula(Uti_DirectThrowDisUti(m_Target), r_ScaleDisDir, Uti_ActiveDuration(BehaviorType.DirectThrow), r_ScaleAcDur);
	}

	public override void OnDrawGizmos()
	{
		if (m_Target != null)
		{
		}
	}

	public static float UtilityFormula(float normalizedDis, float scaleDis, float normalizedDur, float scaleAcDur)
	{
		return normalizedDis * scaleDis + normalizedDur * scaleAcDur;
	}
}
