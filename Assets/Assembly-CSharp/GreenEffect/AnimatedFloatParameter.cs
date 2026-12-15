using System;
using UnityEngine;

namespace GreenEffect;

[Serializable]
public struct AnimatedFloatParameter
{
	public string name;

	public float value;

	[ClampedCurve(0f, 0f, 1f, 1f)]
	public AnimationCurve curve;
}
