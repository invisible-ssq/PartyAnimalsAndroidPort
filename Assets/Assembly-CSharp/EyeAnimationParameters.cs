using System;
using UnityEngine;

[Serializable]
public class EyeAnimationParameters
{
	[Range(0f, 1f)]
	public float normalTransitionDuration = 0.1f;

	[Space(30f)]
	[Range(0f, 1f)]
	public float blinkDuration = 0.3f;

	[Range(0f, 1f)]
	public float blinkTransitionDuration = 0.1f;

	public AnimationCurve blink_ShrunkCurve;

	public AnimationCurve blink_ExpandCurve;

	[Space(30f)]
	[Range(0f, 1f)]
	public float passoutDuration = 0.3f;

	[Range(0f, 1f)]
	public float passoutTransitionDuration = 0.1f;

	public AnimationCurve passout_SwelledCurve;

	public AnimationCurve passout_PassoutCurve;

	[Space(30f)]
	[Range(0f, 1f)]
	public float hardTransitionDuration = 0.1f;

	public AnimationCurve hard_ShrunkCurve;

	[Space(30f)]
	[Range(0f, 1f)]
	public float harderTransitionDuration = 0.1f;

	public AnimationCurve harder_ShrunkCurve;

	[Space(30f)]
	public AnimationCurve transitionCurve;

	[Space(60f)]
	public float blinkTimeSpanMin = 2f;

	public float blinkTimeSpanMax = 10f;

	public float blinkSpeedMin = 0.8f;

	public float blinkSpeedMax = 1.5f;

	[Range(0f, 1f)]
	public float blinkTwiceProbability = 0.5f;

	public float blinkTwiceSpanMin = 0.6f;

	public float blinkTwiceSpanMax = 1.2f;
}
