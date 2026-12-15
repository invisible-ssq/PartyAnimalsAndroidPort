using UnityEngine;

namespace NeoAi.BehaviorTree;

public class TowardsUntility : Untility<Vector3>
{
	protected readonly float m_TowardsLowerLimit = 0f;

	protected readonly float m_TowardsUpperLimit = 1f;

	public TowardsUntility(AnimationCurve curve, float TowardsLowerLimit = 0f, float TowardsUpperLimit = 1f)
		: base(curve)
	{
		m_TowardsLowerLimit = TowardsLowerLimit;
		m_TowardsUpperLimit = TowardsUpperLimit;
	}

	public override float NormalizeKey(Vector3 v1, Vector3 v2)
	{
		float num = ((v2.magnitude < 0.01f) ? m_TowardsLowerLimit : Vector3.Dot(v1.normalized, v2.normalized));
		return Mathf.Clamp01((num - m_TowardsLowerLimit) / (m_TowardsUpperLimit - m_TowardsLowerLimit));
	}
}
