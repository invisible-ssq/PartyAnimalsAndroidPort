using UnityEngine;

namespace NeoAi.BehaviorTree;

public class DistanceUntility : Untility<float>
{
	protected readonly float m_DistanceUpperLimit = 20f;

	public DistanceUntility(AnimationCurve curve, float DistanceUpperLimit = 20f)
		: base(curve)
	{
		m_DistanceUpperLimit = DistanceUpperLimit;
	}

	public override float Evaluate(float key)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(key)));
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01(Mathf.Abs(key) / m_DistanceUpperLimit);
	}
}
