using BehaviorDesigner.Runtime.Tasks;
using Pathfinding;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class RoughDeadFlee : DeadZoneFlee
{
	public readonly float r_DirectionFixGapTotal = 0.2f;

	public override BehaviorType Behavior => BehaviorType.RoughDeadFlee;

	public override void OnAwake()
	{
		base.OnAwake();
		RegisterCounter(HandleCounter_DirectionFix, r_DirectionFixGapTotal, Counter.CountDown.UpdateTime);
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, NeedDiscardWeapon(), kick: false, !base.curPlayerContext.IsClimbing());
		}
	}

	protected override Vector3 ChooseTarget()
	{
		return base.curSceneContext.GetSafeZone(base.curPlayerContext, (SafeZoneHint x) => 50f / Mathf.Max(1f, (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude));
	}

	protected override void DoFlockBehavior(ref Vector3 dir)
	{
	}

	protected void HandleCounter_DirectionFix()
	{
		base.curPlayerCtrl.Target(ChooseTarget());
	}
}
