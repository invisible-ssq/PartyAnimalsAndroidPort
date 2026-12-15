using UnityEngine;

namespace NeoAi.BehaviorTree;

public class JumpKickDisUtility : DistanceUntility
{
	public JumpKickDisUtility(AnimationCurve curve, float DistanceUpperLimit = 20f)
		: base(curve, DistanceUpperLimit)
	{
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01(Mathf.Abs(key));
	}
}
