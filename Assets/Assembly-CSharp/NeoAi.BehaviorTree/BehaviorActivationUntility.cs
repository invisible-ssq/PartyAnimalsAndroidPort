using UnityEngine;

namespace NeoAi.BehaviorTree;

public class BehaviorActivationUntility : BehaviorDurationUntility
{
	public enum Activation
	{
		Active,
		Deactive
	}

	protected readonly float m_DeTimeLowerLimit = 0f;

	protected readonly float m_DeTimeUpperLimit = 10f;

	public BehaviorActivationUntility(AnimationCurve curve, float AcTimeLowerLimit = 0f, float AcTimeUpperLimit = 10f)
		: base(curve, AcTimeLowerLimit, AcTimeUpperLimit)
	{
		m_DeTimeLowerLimit = AcTimeLowerLimit;
		m_DeTimeUpperLimit = AcTimeUpperLimit;
	}

	public BehaviorActivationUntility(AnimationCurve curve, float AcTimeLowerLimit = 0f, float AcTimeUpperLimit = 10f, float DeTimeLowerLimit = 0f, float DeTimeUpperLimit = 10f)
		: base(curve, AcTimeLowerLimit, AcTimeUpperLimit)
	{
		m_DeTimeLowerLimit = DeTimeLowerLimit;
		m_DeTimeUpperLimit = DeTimeUpperLimit;
	}

	public override float NormalizeKey(float param1, float param2)
	{
		if (Mathf.Abs(param2 - 0f) < 0.1f)
		{
			return Mathf.Clamp01((param1 - m_TimeLowerLimit) / (m_TimeUpperLimit - m_TimeLowerLimit));
		}
		return Mathf.Clamp01((param1 - m_DeTimeLowerLimit) / (m_DeTimeUpperLimit - m_DeTimeLowerLimit));
	}
}
