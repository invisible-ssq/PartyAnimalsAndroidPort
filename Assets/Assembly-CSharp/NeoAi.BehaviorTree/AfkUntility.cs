using UnityEngine;

namespace NeoAi.BehaviorTree;

public class AfkUntility : Untility<float>
{
	protected readonly float m_AfkSecUpperLimit = 10f;

	public AfkUntility(AnimationCurve curve, float AfkSecUpperLimit = 10f)
		: base(curve)
	{
		m_AfkSecUpperLimit = AfkSecUpperLimit;
	}

	public override float Evaluate(float key)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(key)));
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01(Mathf.Abs(key) / m_AfkSecUpperLimit);
	}
}
