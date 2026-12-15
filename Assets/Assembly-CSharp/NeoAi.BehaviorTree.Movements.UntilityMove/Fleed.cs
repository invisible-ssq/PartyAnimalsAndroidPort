using System.Collections.Generic;
using System.Linq;
using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class Fleed : UtilityMovement
{
	public readonly float r_DirectionGapTotal = 0.1f;

	public readonly float r_FleedDisLowerLimit = 20f;

	protected Vector3 m_Direction = Vector3.zero;

	protected Vector3 m_PreDirection = Vector3.zero;

	public readonly float r_scaleEnemyDis = 2f;

	public readonly float r_scaleAcDur = 5f;

	public override BehaviorType Behavior => BehaviorType.Flee;

	public override void OnStart()
	{
		base.curPlayerCtrl.Target(ChooseTarget());
		base.OnStart();
	}

	public override void InterruptTask(Task runTask)
	{
		base.curPlayerCtrl.Target(ChooseTarget());
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
		m_PreDirection = Vector3.zero;
	}

	protected override bool HasArrived()
	{
		if (base.HasArrived())
		{
			base.curPlayerCtrl.Target(ChooseTarget());
		}
		return false;
	}

	protected Vector3 ChooseTarget()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, 25f);
		Vector3 centerPos = Vector3.zero;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				centerPos += list[i].GetPosition();
			}
			centerPos /= (float)list.Count;
		}
		ListPool<IPlayerContext>.Release(ref list);
		Vector3 safeZone = base.curSceneContext.GetSafeZone(base.curPlayerContext, delegate(SafeZoneHint x)
		{
			float num = Vector3.Dot((base.curPlayerContext.GetPosition() - centerPos).normalized, (x.Position - base.curPlayerContext.GetPosition()).normalized);
			if ((x.Position - base.curPlayerContext.GetPosition()).sqrMagnitude < 9f)
			{
				num -= 1f;
			}
			return num;
		});
		return safeZone + (base.curPlayerContext.GetPosition() - centerPos).normalized * 2f;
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
		dir = dir + zero * 0.5f + zero2 * 0.5f + zero3 * 1f;
		dir = dir.normalized;
		if (m_IsSteerDir)
		{
			bool isIntoCorner = false;
			bool isIntoCliff = false;
			Bounds forecastBound = default(Bounds);
			DoSteeringDirectionIntertia(dir = UtilityMovement.SteeringDirection(base.curSceneContext, base.curPlayerContext, dir, Vector3.zero, out isIntoCorner, out isIntoCliff, ref forecastBound), dir);
		}
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		IPlayerContext nearestEnemy = base.curSceneContext.GetNearestEnemy(new AgentId(base.curPlayerContext.GetId()));
		float magnitude = (base.curPlayerContext.GetPosition() - nearestEnemy.GetPosition()).magnitude;
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, jumpByHeight, grab: false, punch: false, headPunch: false, kick: false, (nearestEnemy != null && magnitude < 5f) ? true : false);
		}
	}

	protected override void DoFinalDirModifiy(ref Vector3 dir)
	{
		base.DoFinalDirModifiy(ref dir);
		if (Vector3.Dot(dir, m_PreDirection) >= 0.95f)
		{
			m_Direction = m_PreDirection;
			dir = m_PreDirection;
		}
		m_PreDirection = m_Direction;
	}

	protected override float Utility()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, r_FleedDisLowerLimit * r_FleedDisLowerLimit);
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
		float[] array = ArrayPool<float>.ClaimWithExactLength(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = UtilityMovement.Uti_Distance(base.curUntilityCounter, base.curPlayerContext, list[i]);
		}
		float result = UtilityFormula(array, r_scaleEnemyDis, Uti_AcDurationInterval(Behavior), r_scaleAcDur);
		ListPool<IPlayerContext>.Release(list);
		ArrayPool<float>.Release(ref array);
		return result;
	}

	public static float UtilityFormula(float[] normalizedEnemyDiss, float scaleEnemy, float normalizedAcInvl, float scaleAcDur)
	{
		float num = 0f;
		for (int i = 0; i < normalizedEnemyDiss.Length; i++)
		{
			float num2 = normalizedEnemyDiss[i] * scaleEnemy;
			num += num2;
		}
		return num;
	}
}
