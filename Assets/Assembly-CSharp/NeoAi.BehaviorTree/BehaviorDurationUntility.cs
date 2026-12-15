using UnityEngine;

namespace NeoAi.BehaviorTree;

public class BehaviorDurationUntility : Untility<float>
{
	protected readonly float m_TimeLowerLimit = 0f;

	protected readonly float m_TimeUpperLimit = 10f;

	public bool isUpdating = false;

	public float duration = 0f;

	public BehaviorDurationUntility(AnimationCurve curve, float TimeLowerLimit = 0f, float TimeUpperLimit = 10f)
		: base(curve)
	{
		m_TimeLowerLimit = TimeLowerLimit;
		m_TimeUpperLimit = TimeUpperLimit;
	}

	public override float NormalizeKey(float key)
	{
		return Mathf.Clamp01((key - m_TimeLowerLimit) / (m_TimeUpperLimit - m_TimeLowerLimit));
	}
}
