using UnityEngine;

namespace NeoAi.BehaviorTree;

public abstract class Untility<T>
{
	protected AnimationCurve m_Curve;

	public Untility(AnimationCurve curve)
	{
		m_Curve = curve;
	}

	public virtual float Evaluate(T key)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(key)));
	}

	public virtual float Evaluate(T param1, T param2)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(param1, param2)));
	}

	public virtual float NormalizeKey(T key)
	{
		return 0f;
	}

	public virtual float NormalizeKey(T param1, T param2)
	{
		return 0f;
	}
}
