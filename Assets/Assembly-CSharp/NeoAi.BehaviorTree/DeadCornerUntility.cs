using UnityEngine;

namespace NeoAi.BehaviorTree;

public class DeadCornerUntility : Untility<int>
{
	protected readonly int m_DeadCornerLowerLimit = 5;

	protected readonly int m_DeadCornerUpperLimit = 20;

	public DeadCornerUntility(AnimationCurve curve, int DeadCornerLowerLimit = 5, int DeadCornerUpperLimit = 20)
		: base(curve)
	{
		m_DeadCornerLowerLimit = DeadCornerLowerLimit;
		m_DeadCornerUpperLimit = DeadCornerUpperLimit;
	}

	public override float NormalizeKey(int key)
	{
		return Mathf.Clamp01((key - m_DeadCornerLowerLimit) / (m_DeadCornerUpperLimit - m_DeadCornerLowerLimit));
	}
}
