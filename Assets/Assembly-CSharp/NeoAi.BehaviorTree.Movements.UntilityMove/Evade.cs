using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class Evade : UtilityMovement
{
	public readonly float r_DirectionGapTotal = 0.1f;

	public readonly float r_EvadeDisLowerLimit = 7f;

	protected Vector3 m_Direction = Vector3.zero;

	protected bool m_QuickRoll = false;

	protected float m_ForecastDeltaStep = 1f;

	protected IPlayerContext m_Target = null;

	public readonly float r_scaleEnemyVelocity = 5f;

	public readonly float r_scaleAcDur = 5f;

	public IPlayerContext EvageTarget => m_Target;

	public override BehaviorType Behavior => BehaviorType.Evade;

	public Evade()
		: base(0.0333f)
	{
		RegisterCounter(HandleCounter_Direction, r_DirectionGapTotal, Counter.CountDown.UpdateTime);
	}

	public override void OnStart()
	{
		HandleCounter_Direction();
		m_QuickRoll = true;
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		HandleCounter_Direction();
		m_QuickRoll = true;
		base.InterruptTask(runTask);
	}

	public override TaskStatus OnUpdate()
	{
		return base.OnUpdate();
	}

	protected override Vector3 NextFramePos()
	{
		return base.curPlayerContext.GetPosition() + m_Direction * 2f;
	}

	protected override bool HasArrived()
	{
		return false;
	}

	public bool IsQuickRollAvailable()
	{
		return m_QuickRoll;
	}

	public void QuickRollExecuted()
	{
		m_QuickRoll = false;
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		float[] array = ArrayPool<float>.Claim(5);
		array[0] = moveX;
		array[1] = moveY;
		array[2] = 1f;
		array[3] = 1f;
		array[4] = m_ForecastDeltaStep;
		base.curPlayerContext.GetDifficultyContext().OnOverrideDifficultyExecute(this, array);
		moveX = array[0];
		moveY = array[1];
		bool headPunch = array[2] > 0f;
		bool run = array[3] > 0f;
		m_ForecastDeltaStep = array[4];
		ArrayPool<float>.Release(ref array);
		Vector3 pos = base.curPlayerContext.GetPosition() + m_Direction * 2f;
		if (UtilityMovement.IntoDeadZone(base.curSceneContext, pos))
		{
			base.curSceneContext.SendEvent(SceneEvent.eventFleeComplete, base.curPlayerContext);
		}
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, jumpByHeight, grab: false, punch: false, headPunch, kick: false, run);
		}
	}

	protected virtual void HandleCounter_Direction()
	{
		m_Direction = Direction();
		bool isIntoCorner = false;
		bool isIntoCliff = false;
		Bounds forecastBound = default(Bounds);
		Vector3 steering = UtilityMovement.SteeringDirection(base.curSceneContext, base.curPlayerContext, m_Direction, (m_Target == null) ? Vector3.zero : m_Target.GetPosition(), m_ForecastDeltaStep, out isIntoCorner, out isIntoCliff, ref forecastBound);
		DoSteeringDirectionIntertia(steering, m_Direction);
		if (isIntoCorner)
		{
			moveIntoCornerLevel.Value++;
		}
	}

	protected override float Utility()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, r_EvadeDisLowerLimit * r_EvadeDisLowerLimit);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			IPlayerContext playerContext = list.ElementAt(num);
			if (!base.curPlayerContext.IsReachable(playerContext, base.curSceneContext) || playerContext.GetCharacterBasicState() == PhysicCharacterController.CharacterBasicState.Unconcious)
			{
				list.RemoveAt(num);
			}
		}
		if (list.Count == 0)
		{
			return 0f;
		}
		if (base.RunningInSec > 2.5f)
		{
			return 0f;
		}
		float[] array = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array2 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		float[] array3 = ArrayPool<float>.ClaimWithExactLength(list.Count);
		bool[] array4 = ArrayPool<bool>.ClaimWithExactLength(list.Count);
		bool[] array5 = ArrayPool<bool>.ClaimWithExactLength(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, list[i]);
			array2[i] = UtilityMovement.Uti_Towards(base.curUntilityCounter, base.curPlayerContext, list[i]);
			array3[i] = UtilityMovement.Uti_Velocity(base.curUntilityCounter, list[i]);
			array4[i] = list[i].IsKick() || list[i].IsPunch() || list[i].IsHeadbutt();
			array5[i] = list[i].IsJump();
		}
		float result = UtilityFormula(array, array2, array3, array4, array5, r_scaleEnemyVelocity, UtilityMovement.Uti_ActiveDuration(base.curUntilityCounter, Behavior), r_scaleAcDur, Uti_DeDurationInterval(Behavior));
		ListPool<IPlayerContext>.Release(list);
		ArrayPool<float>.Release(ref array);
		ArrayPool<float>.Release(ref array2);
		ArrayPool<float>.Release(ref array3);
		ArrayPool<bool>.Release(ref array4);
		ArrayPool<bool>.Release(ref array5);
		return result;
	}

	protected override Vector3 Direction()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, r_EvadeDisLowerLimit * r_EvadeDisLowerLimit);
		List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
		Vector3 zero = Vector3.zero;
		float num = -1f;
		IPlayerContext playerContext = null;
		while (enumerator.MoveNext())
		{
			IPlayerContext current = enumerator.Current;
			if (base.curPlayerContext.IsReachable(current, base.curSceneContext) && current.GetCharacterBasicState() != 0)
			{
				float num2 = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, current);
				float num3 = UtilityMovement.Uti_Towards(base.curUntilityCounter, base.curPlayerContext, current);
				float num4 = UtilityMovement.Uti_Velocity(base.curUntilityCounter, current);
				float num5 = num2 * (num3 + num4) * 100f;
				if (num < num5)
				{
					num = num5;
					playerContext = current;
				}
			}
		}
		m_Target = playerContext;
		if (playerContext == null)
		{
			return Vector3.zero;
		}
		ListPool<IPlayerContext>.Release(list);
		return Direction(base.curPlayerContext.GetPosition(), playerContext.GetPosition(), playerContext.GetVelocity());
	}

	public static float UtilityFormula(float[] normalizedEnemyDiss, float[] normalizedEnemyTowards, float[] normalizedEnemyVelocitys, bool[] scaleEnemiesPunching, bool[] scaleEnemiesJumping, float scaleEnemyVelocity, float normalizedAcDur, float scaleAcDur, float normalizedDeInvl)
	{
		float num = 0f;
		for (int i = 0; i < normalizedEnemyDiss.Length; i++)
		{
			float num2 = normalizedEnemyTowards[i] * normalizedEnemyDiss[i] * normalizedEnemyVelocitys[i] * scaleEnemyVelocity * (scaleEnemiesPunching[i] ? 1.2f : 1f) * (scaleEnemiesJumping[i] ? 1.2f : 1f);
			num += num2;
		}
		return normalizedDeInvl * num + normalizedAcDur * scaleAcDur;
	}

	public static Vector3 Direction(Vector3 host, Vector3 neighbor, Vector3 neighborVelocity)
	{
		Vector3 normalized = (host - neighbor).normalized;
		if ((double)neighborVelocity.sqrMagnitude < 0.1)
		{
			return normalized;
		}
		Vector3 normalized2 = neighborVelocity.normalized;
		Vector3[] array = ArrayPool<Vector3>.Claim(2);
		array[0] = Quaternion.Euler(0f, 90f, 0f) * normalized2;
		array[1] = Quaternion.Euler(0f, -90f, 0f) * normalized2;
		Vector3 vector = neighbor + normalized2 * 1f;
		Vector3 vector2 = host + array[0] * 1f;
		Vector3 vector3 = host + array[1] * 1f;
		Vector3 result = (((vector2 - vector).magnitude > (vector3 - vector).magnitude) ? array[0] : array[1]);
		ArrayPool<Vector3>.Release(ref array);
		return result;
	}
}
