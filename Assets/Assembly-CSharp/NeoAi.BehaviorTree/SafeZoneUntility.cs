using System.Collections.Generic;
using UnityEngine;

namespace NeoAi.BehaviorTree;

public class SafeZoneUntility : Untility<float>
{
	protected readonly float m_SafeZoneLowerLimit = 5f;

	public SafeZoneUntility(AnimationCurve curve, float SafeZoneLowerLimit = 5f)
		: base(curve)
	{
		m_SafeZoneLowerLimit = SafeZoneLowerLimit;
	}

	public override float Evaluate(float key)
	{
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(key)));
	}

	public virtual float Evaluate(Vector3 key, IEnumerable<Bounds> deadZoneBounds, ref Bounds closeBoundBox)
	{
		float num = 10000f;
		IEnumerator<Bounds> enumerator = deadZoneBounds.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Bounds current = enumerator.Current;
			if (current.Contains(new Vector3(key.x, current.center.y, key.z)))
			{
				num = 0f;
				break;
			}
			float num2 = current.SqrDistance(new Vector3(key.x, current.center.y, key.z));
			if (num2 < num)
			{
				num = num2;
				closeBoundBox = current;
			}
		}
		float key2 = Mathf.Sqrt(num);
		return Mathf.Clamp01(m_Curve.Evaluate(NormalizeKey(key2)));
	}

	public override float NormalizeKey(float key)
	{
		float num = Mathf.Clamp(key, 0f, m_SafeZoneLowerLimit);
		return num / m_SafeZoneLowerLimit;
	}
}
