using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi/RedOctober")]
public class SwimFlee : DeadZoneFlee
{
	protected bool m_IsRoughRuning = false;

	public readonly float r_DirectionFixGapTotal = 0.2f;

	public override BehaviorType Behavior => BehaviorType.SwimFlee;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
	}

	protected override Vector3 NextFramePos()
	{
		if (m_IsRoughRuning)
		{
			return base.curPlayerContext.GetPosition() + (base.curPlayerContext.GetNavPathContext().GetDestination() - base.curPlayerContext.GetPosition()).normalized;
		}
		return base.NextFramePos();
	}

	protected void HandleCounter_DirectionFix()
	{
		base.curPlayerCtrl.Target(ChooseTarget());
	}

	protected override Vector3 ChooseTarget()
	{
		if (!base.curSceneContext.IsPathPossible(base.curPlayerContext.GetPosition()))
		{
			Vector3 safeZone = base.curSceneContext.GetSafeZone(base.curPlayerContext, (SafeZoneHint x) => 100f / (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude);
			m_IsRoughRuning = true;
			return safeZone;
		}
		Vector3 safeZone2 = base.curSceneContext.GetSafeZone(base.curPlayerContext, delegate(SafeZoneHint x)
		{
			float num = 50f / Mathf.Max(1f, (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude);
			float num2 = 0f;
			List<IPlayerContext> list = ListPool<IPlayerContext>.Claim();
			base.curPlayerContext.GetAllEnemys(list, 400f);
			List<IPlayerContext>.Enumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				IPlayerContext current = enumerator.Current;
				num2 += (current.GetPosition() - x.Position).sqrMagnitude / 20f;
			}
			ListPool<IPlayerContext>.Release(list);
			return num * Random.Range(0.75f, 1.25f) + num2;
		});
		m_IsRoughRuning = false;
		return safeZone2;
	}
}
