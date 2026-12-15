using System;
using UnityEngine;

namespace GreenEffect;

[CreateAssetMenu(menuName = "LUO_LI/EffectTargetData", fileName = "EffectTargetData")]
public class EffectTargetData : ScriptableObject
{
	[Serializable]
	public struct PowerUpEffectData
	{
		[ClampedCurve(0f, 0f, 1f, 1f)]
		public AnimationCurve maskIntensity;

		[ClampedCurve(0f, 0f, 1f, 1f)]
		public AnimationCurve powerUpLightIntensityCurve;

		[ClampedCurve(0f, 0f, 1f, 1f)]
		public AnimationCurve powerUpPhaseCurve;

		public AnimatedFloatParameter[] skinMaterialAnimations;
	}

	[Serializable]
	public struct FrozenEffectData
	{
		[ClampedCurve(0f, 0f, 1f, 1f)]
		public AnimationCurve frozenPhase;

		[ClampedCurve(0f, 0f, 1f, 1f)]
		public AnimationCurve crackPhase;
	}

	public FrozenEffectData frozenEffectData;
}
