using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class Idle : UtilityMovement
{
	public readonly float radius = 15f;

	protected bool m_WalkingAround = false;

	protected float m_HalfBreakInSec = 1f;

	public readonly float r_scaleEnemy = 10f;

	public readonly float r_scaleHost = 2f;

	public override BehaviorType Behavior => BehaviorType.Idle;

	public Idle()
	{
		RegisterCounter(HandleCounter_WalkAround, 5f, Counter.CountDown.UpdateTime);
		RegisterCounter(HandleCounter_HalfBreak, 2f, Counter.CountDown.UpdateTime);
	}

	protected void HandleCounter_WalkAround()
	{
		m_WalkingAround = Random.Range(0f, 2f) > 1f;
		if (m_WalkingAround)
		{
			Vector3 safeZone = base.curSceneContext.GetSafeZone(base.curPlayerContext, delegate(SafeZoneHint x)
			{
				float num = Mathf.Max(1f, (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude);
				return num * Random.Range(0.25f, 1.75f);
			});
			base.curPlayerCtrl.Target(safeZone);
		}
	}

	protected void HandleCounter_HalfBreak()
	{
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, radius * radius);
		float num = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			num += (base.curPlayerContext.GetPosition() - list[i].GetPosition()).magnitude / radius;
		}
		num = 1f - num;
		if (num > 0.85f && Random.Range(0f, 3f) > 2f)
		{
			m_HalfBreakInSec += 1f;
		}
		ListPool<IPlayerContext>.Release(list);
	}

	protected override bool HasArrived()
	{
		if (m_WalkingAround)
		{
			return base.HasArrived();
		}
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curSceneContext.GetPlayers(base.curPlayerContext, m_FlockFunc, list);
		bool result = list.Count == 0;
		ListPool<IPlayerContext>.Release(list);
		return result;
	}

	protected override float Utility()
	{
		if (m_HalfBreakInSec > 0f)
		{
			m_HalfBreakInSec -= r_utilityGapTotal;
			return 10f;
		}
		List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
		base.curPlayerContext.GetAllEnemys(list, radius * radius);
		float[] array = ArrayPool<float>.Claim(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = Uti_Distance(list[i]);
		}
		float num = 0f;
		for (int j = 0; j < list.Count; j++)
		{
			num += array[j];
		}
		for (int k = 0; k < list.Count; k++)
		{
			array[k] = Uti_Towards(list[k]);
		}
		float num2 = 0f;
		for (int l = 0; l < list.Count; l++)
		{
			num2 += array[l];
		}
		ArrayPool<float>.Release(ref array);
		ListPool<IPlayerContext>.Release(list);
		return UtilityFormula(Uti_Hp(), r_scaleHost, num, num2, r_scaleEnemy);
	}

	protected override Vector3 NextFramePos()
	{
		return m_WalkingAround ? base.NextFramePos() : base.curPlayerContext.GetPosition();
	}

	public static float UtilityFormula(float normalizedHp, float scaleHp, float normalizedEnemyDisSum, float normalizedEnemyTowardSum, float scaleEnemy)
	{
		float num = Mathf.Max(1f - normalizedEnemyDisSum, 0f);
		return scaleEnemy * Mathf.Max(0.3f - normalizedEnemyDisSum - normalizedEnemyTowardSum, 0f) + scaleHp * (1f - normalizedHp) * num;
	}
}
