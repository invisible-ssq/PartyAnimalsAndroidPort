using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class GrabWeapon : Patrol
{
	public readonly float r_DirectionFixGapTotal = 0.2f;

	protected bool m_ResetFlag = false;

	protected IWeaponContext m_Target = null;

	protected Vector3 m_PreTargetTowards = Vector3.zero;

	protected bool m_ChangingTowards = false;

	protected float m_ChangingTowardsInSec = 0f;

	public readonly float r_scaleDisDur = 8f;

	public override BehaviorType Behavior => BehaviorType.GrabWeapon;

	protected float ChangingTowardsInSec => (!m_ChangingTowards) ? 0f : (base.RunningInSec - m_ChangingTowardsInSec);

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
		base.curSceneContext.RegisterEvent<IPlayerContext>(SceneEvent.eventGrabWeaponObstruct, HandleEvent_GrabWeaponObstruct);
	}

	public override TaskStatus OnUpdate()
	{
		UpdateCounters();
		if (HasArrived() && !m_ChangingTowards)
		{
			m_ChangingTowards = true;
			m_ChangingTowardsInSec = base.RunningInSec;
		}
		if (m_ChangingTowards)
		{
			DoTowards();
		}
		if (!m_ChangingTowards)
		{
			DoSeek();
		}
		return TaskStatus.Running;
	}

	public override void InterruptTask(Task runTask)
	{
		m_Target = ChooseTarget();
		if (m_Target != null)
		{
			m_ChangingTowards = false;
			m_ChangingTowardsInSec = 0f;
			HandleCounter_DirectionFix();
			base.InterruptTask(runTask);
		}
	}

	public override void OnInterrupt(Task runTask)
	{
		m_Target = null;
		base.OnInterrupt(runTask);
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
		float num = ((m_WayPoints.Count == 1) ? 0.5f : 1f);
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

	protected virtual void DoTowards()
	{
		if (m_Target != null)
		{
			Vector3 normalized = (m_Target.GetPosition() - base.curPlayerContext.GetPosition()).normalized;
			Vector3 normalized2 = new Vector3(normalized.x, 0f, normalized.z).normalized;
			float moveX = normalized2.x;
			float moveY = normalized2.z;
			Vector3 normalized3 = (m_Target.GetPosition() - m_WayPoints[m_WayPoints.Count - 1]).normalized;
			if (Mathf.Abs(Vector3.Dot(m_Target.GetTowards(), base.curPlayerContext.GetForward())) < 0.2f)
			{
				moveX = 0f;
				moveY = 0f;
			}
			if (base.curPlayerCtrl != null)
			{
				base.curPlayerCtrl.DoBehavior(moveX, moveY, jump: false, grab: true, punch: false, headPunch: false, kick: false, run: false);
			}
		}
	}

	protected void HandleCounter_DirectionFix()
	{
		if (m_WayPoints.Count <= 0 || !(Vector3.Dot(m_PreTargetTowards, m_Target.GetTowards()) > 0.75f))
		{
			CalculateWayPoints();
			NextWayPoint();
		}
	}

	protected void HandleEvent_GrabWeaponObstruct(IPlayerContext player)
	{
		if (player.GetId() == base.curPlayerContext.GetId())
		{
			m_ResetFlag = true;
		}
	}

	protected override float Utility()
	{
		if (m_ResetFlag)
		{
			m_ResetFlag = false;
			return 0f;
		}
		List<IWeaponContext> list = ListPool<IWeaponContext>.Claim();
		base.curSceneContext.GetValidWeapons(base.curPlayerContext.GetPosition(), 20f, list);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IWeaponContext target2 = list.ElementAt(num);
			if (!base.curPlayerContext.IsReachable(target2, base.curSceneContext))
			{
				list.RemoveAt(num);
			}
		}
		if (list.Count == 0 && base.curPlayerContext.GetWeapon() == null)
		{
			ListPool<IWeaponContext>.Release(list);
			return 0f;
		}
		int index = 0;
		float num2 = float.MaxValue;
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			IWeaponContext weaponContext = list.ElementAt(num3);
			float sqrMagnitude = (base.curPlayerContext.GetPosition() - weaponContext.GetPosition()).sqrMagnitude;
			if (sqrMagnitude < num2)
			{
				num2 = sqrMagnitude;
				index = num3;
			}
		}
		IWeaponContext target = ((base.curPlayerContext.GetWeapon() != null) ? base.curPlayerContext.GetWeapon() : list[index]);
		if (base.curPlayerContext.GetWeapon() != null && base.curPlayerContext.IsWeaponGrabbed())
		{
			ListPool<IWeaponContext>.Release(list);
			return 0f;
		}
		Dictionary<AgentId, IPlayerContext> players = base.curSceneContext.GetPlayers();
		int num4 = players.Select((KeyValuePair<AgentId, IPlayerContext> keyValuePair) => keyValuePair.Value).Count((IPlayerContext context) => (context.GetPosition() - target.GetPosition()).magnitude < 2.5f);
		if (num4 >= 3)
		{
			ListPool<IWeaponContext>.Release(list);
			return 0f;
		}
		if (ChangingTowardsInSec > 4f && m_ChangingTowards)
		{
			ListPool<IWeaponContext>.Release(list);
			return 0f;
		}
		IPlayerContext nearestEnemy = base.curSceneContext.GetNearestEnemy(new AgentId(base.curPlayerContext.GetId()));
		bool grabing = base.curPlayerContext.GetWeapon() != null && !base.curPlayerContext.IsWeaponGrabbed();
		ListPool<IWeaponContext>.Release(list);
		return UtilityFormula(grabing, (nearestEnemy == null) ? 0f : Uti_Distance(base.curPlayerContext, nearestEnemy), 5f, Uti_Distance(base.curPlayerContext, target), r_scaleDisDur, Uti_AcDurationInterval(BehaviorType.GrabWeapon), m_ChangingTowards ? Uti_ActiveDuration(BehaviorType.GrabWeapon, DurationUti.KeepRuning, ChangingTowardsInSec) : 0f, Uti_DeDurationInterval(BehaviorType.GrabWeapon), Uti_BehaviorUti(BehaviorType.Idle));
	}

	protected override void CalculateWayPoints()
	{
		base.CalculateWayPoints();
		if (m_Target == null)
		{
			return;
		}
		Vector3 towards = m_Target.GetTowards();
		Vector3 normalized = (base.curPlayerContext.GetPosition() - m_Target.GetPosition()).normalized;
		Vector3 vector = Vector3.Cross(towards, normalized);
		Vector3 zero = Vector3.zero;
		zero = ((vector.y > 0f) ? new Vector3(towards.z, 0f, 0f - towards.x).normalized : ((!(vector.y < 0f)) ? towards : new Vector3(0f - towards.z, 0f, towards.x).normalized));
		zero = Matrix4x4.Rotate(Quaternion.Euler(0f, Random.Range(-45f, 45f), 0f)).MultiplyVector(zero);
		Vector3 vector2 = m_Target.GetPosition() + zero * 0.75f;
		if (UtilityMovement.IntoDeadZone(base.curSceneContext, vector2) || !base.curSceneContext.IsPathPossible(vector2))
		{
			base.curSceneContext.SendEvent(SceneEvent.eventGrabWeaponObstruct, base.curPlayerContext);
		}
		if (Vector3.Magnitude(vector2 - base.curPlayerContext.GetPosition()) < 0.5f)
		{
			m_WayPoints.Add(vector2);
			return;
		}
		Vector3 vector3 = m_Target.GetPosition() + zero * 4f;
		if (UtilityMovement.IntoDeadZone(base.curSceneContext, vector3) || !base.curSceneContext.IsPathPossible(vector3))
		{
			m_WayPoints.Add(vector2);
			return;
		}
		m_WayPoints.Add(vector3);
		m_WayPoints.Add(vector2);
	}

	protected override void NextWayPoint()
	{
		base.NextWayPoint();
		if (m_Target != null)
		{
			m_PreTargetTowards = m_Target.GetTowards();
		}
	}

	private IWeaponContext ChooseTarget()
	{
		List<IWeaponContext> list = ListPool<IWeaponContext>.Claim();
		base.curSceneContext.GetValidWeapons(base.curPlayerContext.GetPosition(), 20f, list);
		List<IWeaponContext>.Enumerator enumerator = list.GetEnumerator();
		float num = float.MaxValue;
		IWeaponContext result = null;
		while (enumerator.MoveNext())
		{
			IWeaponContext current = enumerator.Current;
			float magnitude = (current.GetPosition() - base.curPlayerContext.GetPosition()).magnitude;
			if (num > magnitude)
			{
				num = magnitude;
				result = current;
			}
		}
		ListPool<IWeaponContext>.Release(list);
		return result;
	}

	public static float UtilityFormula(bool grabing, float normalizedEnemyDis, float scaleEnemyDis, float normalizedDis, float scaleDis, float normalizedAcInvl, float normalizedToDur, float normalizedDeInvl, float behaviorIdle)
	{
		return normalizedDeInvl * normalizedAcInvl * (behaviorIdle * 0.8f + normalizedDis * scaleDis) + (1f - normalizedEnemyDis) * normalizedDis * scaleEnemyDis + normalizedToDur * (grabing ? 10f : 0f);
	}
}
