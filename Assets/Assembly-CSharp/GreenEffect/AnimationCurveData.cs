using UnityEngine;

namespace GreenEffect;

[CreateAssetMenu(menuName = "LUO_LI/AnimationCurveData", fileName = "AnimationCurveData")]
public class AnimationCurveData : ScriptableObject
{
	[ClampedCurve(0f, 0f, 1f, 1f)]
	public AnimationCurve Curve;
}
