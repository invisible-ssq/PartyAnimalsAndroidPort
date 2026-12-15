using UnityEngine;

namespace NeoAi.BehaviorTree;

public class PowerUntility : Untility<float>
{
	protected readonly float m_PowerUpperLimit = 1f;

	public PowerUntility(AnimationCurve curve, float PowerUpperLimit = 1f)
		: base(curve)
	{
		m_PowerUpperLimit = PowerUpperLimit;
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01(Mathf.Abs(key) / m_PowerUpperLimit);
	}
}
