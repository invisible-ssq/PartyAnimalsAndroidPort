using BehaviorDesigner.Runtime.Tasks;
using NeoAi.BehaviorTree.Movements.UntilityMove;
using Pathfinding;
using UnityEngine;

namespace NeoAi;

[TaskCategory("NeoAi/ShockWave")]
public class FollowBarrierInShock : UtilityMovement
{
	public readonly float r_scaleFollow = 12f;

	public override BehaviorType Behavior => BehaviorType.FollowBarrierInShock;

	protected IShockWaveScene curShockScene => base.curSceneContext as IShockWaveScene;

	protected override Vector3 NextFramePos()
	{
		Vector3 safeZone = base.curSceneContext.GetSafeZone(base.curPlayerContext, (SafeZoneHint x) => 50f / Mathf.Max(1f, (base.curPlayerContext.GetPosition() - x.Position).sqrMagnitude));
		return base.curPlayerContext.GetPosition() + (safeZone - base.curPlayerContext.GetPosition()).normalized * 2f;
	}

	protected override float Utility()
	{
		Vector3 barrierVelocity = curShockScene.GetBarrierVelocity(base.curPlayerContext);
		bool barrierInside = curShockScene.IsInBarrier(base.curPlayerContext);
		float barrierDistance = curShockScene.GetBarrierDistance(base.curPlayerContext);
		return UtilityFormula(curShockScene.IsWindBursting(), barrierInside, barrierDistance, barrierVelocity, r_scaleFollow, Uti_AcDurationInterval(BehaviorType.FollowBarrierInShock));
	}

	protected override void Execute(float moveX, float moveY, bool jumpByHeight)
	{
		if (base.curPlayerCtrl != null)
		{
			base.curPlayerCtrl.DoBehavior(moveX, moveY, base.curPlayerContext.IsClimbing() || jumpByHeight, base.curPlayerContext.IsClimbing(), punch: false, headPunch: false, kick: false, !base.curPlayerContext.IsClimbing());
		}
	}

	public static float UtilityFormula(bool isWindBursting, bool barrierInside, float barrierDis, Vector3 velocity, float scaleFollow, float normalizedAcInvl)
	{
		if (!isWindBursting)
		{
			return 0f;
		}
		if (velocity.magnitude < 0.5f && barrierInside)
		{
			return 0f;
		}
		if (barrierDis > 8f)
		{
			return 0f;
		}
		return normalizedAcInvl * scaleFollow;
	}
}
