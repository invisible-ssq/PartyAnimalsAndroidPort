using UnityEngine;

namespace NeoAi.BehaviorTree;

public class HpUntilty : Untility<float>
{
	protected readonly float m_HpUpperLimit = 1f;

	public HpUntilty(AnimationCurve curve, float HpUpperLimit = 1f)
		: base(curve)
	{
		m_HpUpperLimit = HpUpperLimit;
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01(Mathf.Abs(key) / m_HpUpperLimit);
	}
}
