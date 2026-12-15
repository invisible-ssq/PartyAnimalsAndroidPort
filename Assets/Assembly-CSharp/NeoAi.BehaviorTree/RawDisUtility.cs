using UnityEngine;

namespace NeoAi.BehaviorTree;

public class RawDisUtility : Untility<float>
{
	public RawDisUtility(AnimationCurve curve)
		: base(curve)
	{
	}

	public override float Evaluate(float key)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(key));
	}
}
