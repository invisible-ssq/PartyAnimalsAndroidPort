using System;
using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using Pathfinding.Util;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

public class UtilityMovement : BasicMove
{
	public enum DurationUti
	{
		KeepRuning,
		GapRuning
	}

	protected Func<IPlayerContext, IPlayerContext, bool> m_FlockFunc = null;

	protected bool m_IsSteerDir = true;

	protected float m_ActionCoolDownInSec = 0f;

	protected Vector3 m_LastPosition;

	public SharedInt moveIntoCornerLevel;

	protected static readonly Vector3[] steerCheckDirections = new Vector3[8]
	{
		Vector3.left,
		new Vector3(-0.5f, 0f, 0.5f).normalized,
		Vector3.right,
		new Vector3(0.5f, 0f, 0.5f).normalized,
		Vector3.forward,
		new Vector3(0.5f, 0f, -0.5f).normalized,
		Vector3.back,
		new Vector3(-0.5f, 0f, -0.5f).normalized
	};

	protected static List<BoundBoxCheckResult> s_DeadZoneBoundCheckResult = new List<BoundBoxCheckResult>();

	protected static List<BoundBoxCheckResult> s_DangerZoneBoundCheckResult = new List<BoundBoxCheckResult>();

	protected static List<BoundBoxCheckResult> s_BarrierBoundCheckResult = new List<BoundBoxCheckResult>();

	public virtual BehaviorType Behavior => BehaviorType.Invalid;

	public UtilityMovement(float utilityGapTotal)
		: base(utilityGapTotal)
	{
	}

	public UtilityMovement()
		: base(0.1f)
	{
	}

	public override void OnAwake()
	{
		base.OnAwake();
		m_FlockFunc = (IPlayerContext a, IPlayerContext b) => (a.GetPosition() - b.GetPosition()).magnitude <= 2f + b.GetActionRadius() && b.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Normal && a != b;
		m_LastPosition = base.curPlayerContext.GetPosition();
		base.curPlayerContext.AddAction(HandleCounter_ActionMapCoolDown, 0.1f);
		RegisterCounter(HandleCounter_DistanceCheck, 3f, Counter.CountDown.UpdateTime);
	}

	protected virtual float Utility()
	{
		return 0f;
	}

	protected virtual Vector3 Direction()
	{
		return (NextFramePos() - base.curPlayerContext.GetPosition()).normalized;
	}

	public override void OnFixedUpdate()
	{
		base.OnFixedUpdate();
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, base.RunningInSec);
	}

	public override void OnStart()
	{
		base.OnStart();
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, base.RunningInSec);
	}

	public override void InterruptTask(Task runTask)
	{
		base.InterruptTask(runTask);
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: true, base.RunningInSec);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: false, base.UnRunningInSec);
		base.OnInterrupt(runTask);
	}

	public override bool IsOverlapUtilityAvailable()
	{
		if (!base.IsRunning)
		{
			return false;
		}
		float num = Uti_ActiveDuration(base.curUntilityCounter, Behavior);
		if (num > 0.9f)
		{
			return false;
		}
		return true;
	}

	public virtual bool IsDangerZone()
	{
		return base.curPlayerContext.IsDangerZone();
	}

	protected override void DoFlockBehavior(ref Vector3 dir)
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curSceneContext.GetPlayers(base.curPlayerContext, m_FlockFunc, list);
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		for (int i = 0; i < list.Count; i++)
		{
			IPlayerContext playerContext = list[i];
			zero3 += playerContext.GetPosition() - base.curPlayerContext.GetPosition();
		}
		ListPool<IPlayerContext>.Release(list);
		zero3 = (zero3 * -1f).normalized;
		dir = dir + zero * 0.5f + zero2 * 0.5f + zero3 * 0.5f;
		dir = dir.normalized;
		if (m_IsSteerDir)
		{
			bool isIntoCorner = false;
			bool isIntoCliff = false;
			Bounds forecastBound = default(Bounds);
			DoSteeringDirectionIntertia(dir = SteeringDirection(base.curSceneContext, base.curPlayerContext, dir, Vector3.zero, out isIntoCorner, out isIntoCliff, ref forecastBound), dir);
		}
	}

	protected virtual void DoSteeringDirectionIntertia(Vector3 steering, Vector3 origin)
	{
		if (!(origin.magnitude < 0.01f))
		{
			steering = steering.normalized;
			origin = origin.normalized;
			float num = Vector3.Dot(steering, origin);
			if (num < 0.2f && m_SteerDirInertia <= 0.5f)
			{
				m_SteerDirection = steering;
				m_SteerDirInertia = m_SteerDirGap;
			}
		}
	}

	public override UtiltyBouns GetActiveHierarchyUtility()
	{
		return UtiltyBouns.None;
	}

	protected override void HandleCounter_UnActiveRecord()
	{
		base.HandleCounter_UnActiveRecord();
		if (!base.IsRunning)
		{
			base.curUntilityCounter.CacheDurationUtility(Behavior, isUsing: false, base.UnRunningInSec);
		}
	}

	protected override void HandleCounter_Utility()
	{
		m_ActionUtiltyCalFlag = true;
	}

	protected void HandleCounter_ActionMapCoolDown()
	{
		if (m_ActionCoolDownInSec > 0f)
		{
			m_ActionCoolDownInSec -= 0.1f;
		}
	}

	protected void HandleCounter_DistanceCheck()
	{
		if ((base.curPlayerContext.GetPosition() - m_LastPosition).magnitude < 3f)
		{
			Vector3 forward = base.curPlayerContext.GetForward();
			Vector3 vector = new Vector3(0f - forward.z, 0f, forward.x);
			Vector3 normalized = (Direction() + vector).normalized;
			DoSteeringDirectionIntertia(normalized, forward);
		}
		m_LastPosition = base.curPlayerContext.GetPosition();
	}

	public override float GetUtility()
	{
		if (!base.curSceneContext.IsBehaviorValidInActionMap(base.curPlayerContext, Behavior))
		{
			m_ActionCoolDownInSec = 3f;
		}
		else if (m_ActionUtiltyCalFlag)
		{
			m_ActionUtiltyCalFlag = false;
			m_ActionUtilityValue = Utility();
			base.curUntilityCounter.CacheBehaviorUtility(Behavior, m_ActionUtilityValue);
		}
		if (m_ActionCoolDownInSec > 0f)
		{
			m_ActionUtilityValue = 0f;
		}
		return m_ActionUtilityValue;
	}

	public override void OnDrawGizmos()
	{
	}

	public float Uti_Afk(IPlayerContext v)
	{
		return base.curUntilityCounter.AfkUtility();
	}

	public float Uti_Distance(float d)
	{
		return base.curUntilityCounter.DistanceUtility(d);
	}

	public float Uti_Distance(Vector3 v1, Vector3 v2)
	{
		return base.curUntilityCounter.DistanceUtility((v1 - v2).magnitude);
	}

	public float Uti_Distance(IPlayerContext v1, IPlayerContext v2)
	{
		return base.curUntilityCounter.DistanceUtility((v1.GetPosition() - v2.GetPosition()).magnitude);
	}

	public float Uti_Distance(IPlayerContext v1, IWeaponContext v2)
	{
		return base.curUntilityCounter.DistanceUtility((v1.GetPosition() - v2.GetPosition()).magnitude);
	}

	public float Uti_Velocity(IPlayerContext v)
	{
		return base.curUntilityCounter.VelocityUtility(v.GetVelocity());
	}

	public float Uti_Hp(IPlayerContext v)
	{
		return base.curUntilityCounter.HpUtility(v.GetHp());
	}

	public float Uti_SolidHp(IPlayerContext v)
	{
		return 1f - Uti_Hp(v);
	}

	public float Uti_Power(IPlayerContext v)
	{
		return base.curUntilityCounter.PowerUtility(v.GetPower());
	}

	public float Uti_SolidPower(IPlayerContext v)
	{
		return 1f - Uti_Power(v);
	}

	public float Uti_Towards(IPlayerContext v1, IPlayerContext v2)
	{
		return base.curUntilityCounter.TowardsUtility(v1.GetPosition() - v2.GetPosition(), v2.GetForward());
	}

	public float Uti_DeadCorner(int v)
	{
		return base.curUntilityCounter.DeadCornerUtility(v);
	}

	public static float Uti_BehaviorUti(IPlayerContext checker, BehaviorType behavior)
	{
		return checker.GetBehaviorUtility(behavior);
	}

	public static float Uti_ActiveDuration(INormalizedUtility checker, BehaviorType behavior, DurationUti type = DurationUti.KeepRuning, float offset = 0f)
	{
		bool isUsing = false;
		float num = checker.DurationUtility(behavior, ref isUsing, offset);
		if (type == DurationUti.KeepRuning)
		{
			return isUsing ? num : 0f;
		}
		return isUsing ? (1f - num) : 0f;
	}

	public static float Uti_AcDurationInterval(INormalizedUtility checker, BehaviorType behavior, bool isRuning)
	{
		float num = Uti_ActiveDuration(checker, behavior);
		return isRuning ? num : 1f;
	}

	public static float Uti_DeactiveDuration(INormalizedUtility checker, BehaviorType behavior, DurationUti type = DurationUti.KeepRuning, float offset = 0f)
	{
		bool isUsing = false;
		float num = checker.DurationUtility(behavior, ref isUsing, offset, BehaviorActivationUntility.Activation.Deactive);
		if (type == DurationUti.KeepRuning)
		{
			return isUsing ? 0f : num;
		}
		return isUsing ? 0f : (1f - num);
	}

	public static float Uti_DeDurationInterval(INormalizedUtility checker, BehaviorType behavior)
	{
		bool isUsing = false;
		float num = checker.DurationUtility(behavior, ref isUsing, 0f, BehaviorActivationUntility.Activation.Deactive);
		return isUsing ? 1f : (1f - num);
	}

	public float Uti_JumpKickDisUti(IPlayerContext v1, IPlayerContext v2)
	{
		return base.curUntilityCounter.JumpKickDisUtility((v1.GetPosition() - v2.GetPosition()).magnitude);
	}

	public float Uti_DirectThrowDisUti(IPlayerContext v)
	{
		return base.curUntilityCounter.DirectThrowDisUtility(v.GetDistanceToDeadZone());
	}

	public float Uti_PinwheelThrowDisUti(IPlayerContext v)
	{
		return base.curUntilityCounter.PinwheelThrowDisUtility(v.GetDistanceToDeadZone());
	}

	public float Uti_Afk()
	{
		return Uti_Afk(base.curPlayerContext);
	}

	public float Uti_Distance(IPlayerContext enemy)
	{
		return Uti_Distance(base.curPlayerContext, enemy);
	}

	public float Uti_Velocity()
	{
		return Uti_Velocity(base.curPlayerContext);
	}

	public float Uti_Hp()
	{
		return Uti_Hp(base.curPlayerContext);
	}

	public float Uti_SolidHp()
	{
		return 1f - Uti_Hp();
	}

	public float Uti_Power()
	{
		return Uti_Power(base.curPlayerContext);
	}

	public float Uti_Towards(IPlayerContext v)
	{
		return Uti_Towards(base.curPlayerContext, v);
	}

	public float Uti_Face2Face(IPlayerContext v)
	{
		return 1f - Uti_Towards(v);
	}

	public float Uti_DeadCorner()
	{
		return Uti_DeadCorner(moveIntoCornerLevel.Value);
	}

	public float Uti_BehaviorUti(BehaviorType behavior)
	{
		return Uti_BehaviorUti(base.curPlayerContext, behavior);
	}

	public float Uti_ActiveDuration(BehaviorType behavior, DurationUti durType = DurationUti.KeepRuning, float offset = 0f)
	{
		return Uti_ActiveDuration(base.curUntilityCounter, behavior, durType, offset);
	}

	public float Uti_AcDurationInterval(BehaviorType behavior)
	{
		float num = Uti_ActiveDuration(base.curUntilityCounter, behavior);
		return base.IsRunning ? num : 1f;
	}

	public float Uti_DeactiveDuration(BehaviorType behavior, DurationUti durType = DurationUti.KeepRuning, float offset = 0f)
	{
		return Uti_DeactiveDuration(base.curUntilityCounter, behavior, durType, offset);
	}

	public float Uti_DeDurationInterval(BehaviorType behavior)
	{
		float num = Uti_DeactiveDuration(base.curUntilityCounter, behavior, DurationUti.GapRuning);
		return base.IsRunning ? 1f : num;
	}

	public float Uti_JumpKickDisUti(IPlayerContext v)
	{
		return Uti_JumpKickDisUti(base.curPlayerContext, v);
	}

	public static float Uti_Afk(INormalizedUtility counter)
	{
		return counter.AfkUtility();
	}

	public static float Uti_MatchScore(INormalizedUtility counter, IPlayerContext v1, IPlayerContext v2)
	{
		return counter.ScoreUtility(v1.GetMatchScore(), v2.GetMatchScore());
	}

	public static float Uti_Distance(INormalizedUtility counter, IPlayerContext v1, IPlayerContext v2)
	{
		return counter.DistanceUtility((v1.GetPosition() - v2.GetPosition()).magnitude);
	}

	public static float Uti_Distance(INormalizedUtility counter, Vector3 v1, Vector3 v2)
	{
		return counter.DistanceUtility((v1 - v2).magnitude);
	}

	public static float Uti_DeadZoneDistance(INormalizedUtility counter, IPlayerContext v)
	{
		return counter.DistanceUtility(v.GetDistanceToDeadZone());
	}

	public static float Uti_Velocity(INormalizedUtility counter, IPlayerContext v)
	{
		return counter.VelocityUtility(v.GetVelocity());
	}

	public static float Uti_Hp(INormalizedUtility counter, IPlayerContext v)
	{
		return counter.HpUtility(v.GetHp());
	}

	public static float Uti_SolidHp(INormalizedUtility counter, IPlayerContext v)
	{
		return 1f - counter.HpUtility(v.GetHp());
	}

	public static float Uti_Power(INormalizedUtility counter, IPlayerContext v)
	{
		return counter.PowerUtility(v.GetPower());
	}

	public static float Uti_SolidPower(INormalizedUtility counter, IPlayerContext v)
	{
		return 1f - counter.PowerUtility(v.GetPower());
	}

	public static float Uti_Towards(INormalizedUtility counter, IPlayerContext v1, IPlayerContext v2)
	{
		return counter.TowardsUtility(v1.GetPosition() - v2.GetPosition(), v2.GetForward());
	}

	public static float Uti_DeadCorner(INormalizedUtility counter, int v)
	{
		return counter.DeadCornerUtility(v);
	}

	public static float Uti_SafeZone(INormalizedUtility counter, IPlayerContext v)
	{
		return counter.SafeZoneUtility(v.GetDistanceToDeadZone());
	}

	public static float Uti_DeadZone(INormalizedUtility counter, IPlayerContext v)
	{
		return 1f - Uti_SafeZone(counter, v);
	}

	public static Vector3 SteeringDirection(ISceneContext sceneContext, IPlayerContext hoster, Vector3 hosterDirection, Vector3 enemyPosition, out bool isIntoCorner, out bool isIntoCliff, ref Bounds forecastBound)
	{
		return SteeringDirection(sceneContext, hoster, hosterDirection, enemyPosition, 2f, out isIntoCorner, out isIntoCliff, ref forecastBound);
	}

	public static Vector3 SteeringDirection(ISceneContext sceneContext, IPlayerContext hoster, Vector3 hosterDirection, Vector3 enemyPosition, float forecastDeltaStep, out bool isIntoCorner, out bool isIntoCliff, ref Bounds forecastBound)
	{
		Vector3 position = hoster.GetPosition();
		Vector3 vector = position + hosterDirection * forecastDeltaStep;
		float num = Mathf.Max(sceneContext.GetSceneHeight(vector), sceneContext.GetSceneHeight(position + hosterDirection * 0.75f));
		float num2 = num - position.y;
		Vector3 normalized = hosterDirection.normalized;
		bool flag = false;
		bool flag2 = false;
		isIntoCorner = false;
		bool flag3 = IntoDeadZone(sceneContext, vector);
		float intensity = 0f;
		bool flag4 = IntoBarrierZone(sceneContext, vector, hosterDirection, ref intensity);
		if (num2 > 3.5f)
		{
			if (!IsFloatingBridgeExist(sceneContext, vector, num, hoster.GetPosition(), out forecastBound))
			{
				flag = true;
			}
		}
		else if (num2 < -3.5f)
		{
			flag2 = true;
		}
		bool flag5 = !((double)enemyPosition.sqrMagnitude < 0.01);
		TriangleMeshNode node = null;
		bool flag6 = sceneContext.IsPathPossible(vector, ref node);
		sceneContext.IsPathPossible(position, ref node);
		if (!flag6 && !isIntoCorner && node != null && node.Tag == 5)
		{
			isIntoCorner = true;
		}
		isIntoCliff = flag2 || flag;
		if (flag3 || flag || flag2 || flag4)
		{
			Vector4[] array = ArrayPool<Vector4>.ClaimWithExactLength(steerCheckDirections.Length);
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Vector4.zero;
			}
			float[] array2 = ArrayPool<float>.ClaimWithExactLength(steerCheckDirections.Length);
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = 0f;
			}
			for (int k = 0; k < steerCheckDirections.Length; k++)
			{
				Vector3 vector2 = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 1f) * 45f, 0f) * steerCheckDirections[k];
				vector = position + vector2 * forecastDeltaStep;
				if (flag3)
				{
					float dis = 0f;
					Vector3 dir = Vector3.zero;
					bool flag7 = IntoDeadZone(sceneContext, vector, ref dis, ref dir);
					float num3 = 10f;
					array[k].x = (flag7 ? 1f : (1f - Mathf.Clamp01(dis / num3)));
				}
				if (flag4)
				{
					IntoBarrierZone(sceneContext, vector, vector2, ref intensity);
					array[k].x += intensity * 0.1f;
				}
				num = sceneContext.GetSceneHeight(vector);
				Vector3 worldPos = new Vector3(vector.x, num, vector.z);
				if (sceneContext.IsPathPossible(worldPos, ref node))
				{
					array[k].x += 0.1f;
				}
				if (flag)
				{
					array[k].y = num - position.y;
				}
				if (array[k].y > 0.5f && IsFloatingBridgeExist(sceneContext, vector, num, hoster.GetPosition(), out var _))
				{
					array[k].y = 0f;
				}
				if (flag2)
				{
					array[k].z = position.y - num;
				}
				array[k].w = Vector3.Dot(normalized, vector2);
				if (flag5)
				{
					Vector3 normalized2 = (position - enemyPosition).normalized;
					array[k].w += Vector3.Dot(normalized2, vector2);
				}
			}
			for (int l = 0; l < array.Length; l++)
			{
				if (array[l].x > 0f)
				{
					array2[l] = array[l].x * 10000f;
				}
				if (array[l].y > 0f && flag)
				{
					array2[l] += 10f * Mathf.Abs(array[l].y);
				}
				if (array[l].z > 0f && flag2)
				{
					array2[l] += 10f * Mathf.Abs(array[l].z);
				}
				array2[l] -= array[l].w * 10f;
			}
			int num4 = 0;
			float num5 = float.MaxValue;
			for (int m = 0; m < array2.Length; m++)
			{
				if (num5 > array2[m])
				{
					num5 = array2[m];
					num4 = m;
				}
			}
			normalized = steerCheckDirections[num4].normalized;
			ArrayPool<Vector4>.Release(ref array);
			ArrayPool<float>.Release(ref array2);
		}
		return normalized;
	}

	public static bool IsFloatingBridgeExist(ISceneContext sceneContext, Vector3 forecastPos, float forecastEnvHeight, Vector3 hostPos, out Bounds forecastBound)
	{
		float num = forecastEnvHeight - hostPos.y + 5f;
		Vector3 size = new Vector3(0.5f, num, 0.5f);
		Vector3 center = new Vector3(forecastPos.x, num * 0.3f + hostPos.y, forecastPos.z);
		IEnumerable<TriangleMeshNode> sceneNavMeshNodes = sceneContext.GetSceneNavMeshNodes(forecastBound = new Bounds(center, size));
		if (sceneNavMeshNodes == null)
		{
			return false;
		}
		Vector3[] array = ArrayPool<Vector3>.Claim(4);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Vector3.zero;
		}
		IEnumerator<TriangleMeshNode> enumerator = sceneNavMeshNodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			TriangleMeshNode current = enumerator.Current;
			current.GetVertices(out var v, out var v2, out var v3);
			array[0] = (Vector3)v;
			array[1] = (Vector3)v2;
			array[2] = (Vector3)v3;
			int num2 = 0;
			for (int j = 0; j < 3; j++)
			{
				if (array[j].y < hostPos.y)
				{
					num2++;
				}
			}
			if (num2 > 2)
			{
				Pathfinding.Util.ArrayPool<Vector3>.Release(ref array);
				return true;
			}
		}
		ArrayPool<Vector3>.Release(ref array);
		return false;
	}

	protected static bool Contain(IEnumerable<BoundBoxCheckResult> boxs, int len, float expand = 1f)
	{
		for (int i = 0; i < len; i++)
		{
			BoundBoxCheckResult boundBoxCheckResult = boxs.ElementAt(i);
			if (boundBoxCheckResult.isInSide)
			{
				return true;
			}
			if (expand > 0f && boundBoxCheckResult.distance < expand)
			{
				return true;
			}
		}
		return false;
	}

	public bool IntoDeadZone(Vector3 pos, ref float dis, ref Vector3 dir)
	{
		if (base.curSceneContext == null)
		{
			return false;
		}
		return IntoDeadZone(base.curSceneContext, pos, ref dis, ref dir);
	}

	public static bool IntoDeadZone(ISceneContext scene, Vector3 pos)
	{
		if (scene == null)
		{
			return false;
		}
		int validlen = 0;
		scene.GetBoundBoxResults(NavMeshTag.DeadZone, pos, s_DeadZoneBoundCheckResult, ref validlen);
		return Contain(s_DeadZoneBoundCheckResult, validlen);
	}

	public static bool GetDeadZoneInfo(ISceneContext sceneContext, Vector3 position, ref float distance, ref Vector3 direction)
	{
		return sceneContext?.GetDeadZoneInfo(position, ref distance, ref direction) ?? false;
	}

	public static bool IntoDeadZone(ISceneContext scene, Vector3 pos, ref float dis, ref Vector3 dir)
	{
		if (scene == null)
		{
			return false;
		}
		int validlen = 0;
		scene.GetBoundBoxResults(NavMeshTag.DeadZone, pos, s_DeadZoneBoundCheckResult, ref validlen);
		float num = 10000f;
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < validlen; i++)
		{
			BoundBoxCheckResult boundBoxCheckResult = s_DeadZoneBoundCheckResult.ElementAt(i);
			if (boundBoxCheckResult.isInSide)
			{
				return true;
			}
			if (num > boundBoxCheckResult.distance)
			{
				num = boundBoxCheckResult.distance;
				vector = boundBoxCheckResult.direction;
			}
		}
		dis = num;
		dir = vector;
		float num2 = 0.01f;
		return !(dis > num2);
	}

	public static bool IntoDangerZone(NavMeshTag tag, ISceneContext scene, Vector3 pos)
	{
		if (scene == null)
		{
			return false;
		}
		int validlen = 0;
		scene.GetBoundBoxResults(tag, pos, s_DangerZoneBoundCheckResult, ref validlen);
		return Contain(s_DangerZoneBoundCheckResult, validlen);
	}

	public static bool IntoBarrierZone(ISceneContext scene, Vector3 pos, Vector3 towards, ref float intensity)
	{
		if (scene == null)
		{
			return false;
		}
		int validlen = 0;
		scene.GetBoundBoxResults(NavMeshTag.Barrier, pos, s_BarrierBoundCheckResult, ref validlen);
		float num = 10000f;
		Vector3 vector = Vector3.zero;
		GameObject gameObject = null;
		for (int i = 0; i < validlen; i++)
		{
			BoundBoxCheckResult boundBoxCheckResult = s_BarrierBoundCheckResult.ElementAt(i);
			BarrierHint component = boundBoxCheckResult.trans.gameObject.GetComponent<BarrierHint>();
			intensity = Vector3.Dot(component.hintDirection, towards.normalized);
			intensity *= -1f;
			if (boundBoxCheckResult.isInSide)
			{
				return true;
			}
			if (num > boundBoxCheckResult.distance)
			{
				num = boundBoxCheckResult.distance;
				vector = boundBoxCheckResult.direction;
				gameObject = boundBoxCheckResult.trans.gameObject;
			}
		}
		float num2 = num;
		Vector3 vector2 = vector;
		if (gameObject == null)
		{
			return false;
		}
		BarrierHint component2 = gameObject.GetComponent<BarrierHint>();
		if (component2 == null)
		{
			return false;
		}
		intensity = Vector3.Dot(component2.hintDirection, towards.normalized);
		intensity *= -1f;
		float num3 = 0.01f;
		return !(num2 > num3);
	}

	public static bool GetBarrierZoneInfo(ISceneContext sceneContext, Vector3 position, Vector3 towards, ref float intensity)
	{
		return sceneContext?.GetBarrierZoneInfo(position, towards, ref intensity) ?? false;
	}

	public static bool GetDangerZoneInfo(ISceneContext sceneContext, Vector3 position)
	{
		return sceneContext?.GetDangerZoneInfo(position) ?? false;
	}
}
