using UnityEngine;

namespace NeoAi.BehaviorTree;

public class VelocityUntility : Untility<Vector3>
{
	protected readonly float m_VelocityUpperLimit = 7f;

	public VelocityUntility(AnimationCurve curve, float VelocityUpperLimit = 7f)
		: base(curve)
	{
		m_VelocityUpperLimit = VelocityUpperLimit;
	}

	public override float NormalizeKey(Vector3 key)
	{
		return Mathf.Clamp01(key.magnitude / m_VelocityUpperLimit);
	}
}
