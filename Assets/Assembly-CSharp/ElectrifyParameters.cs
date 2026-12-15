using System;
using UnityEngine;

[Serializable]
public class ElectrifyParameters
{
	public Shader electrifyMaskShader;

	[Header("Electrify Basic Parameters")]
	public Material skeletonMat;

	public AnimationCurve intensityLoopCurve;

	public float frequencyMin = 0.1f;

	public float frequencyMax = 0.15f;

	[Header("Electrify First Loop")]
	public float firstLoopTimeMin = 0.4f;

	public float firstLoopTimeMax = 0.6f;

	public float firstLoopIntensityMin = 0.7f;

	public float firstLoopIntensityMax = 1f;

	[Header("Electrify Loop")]
	public float secondLoopGapMin = 0.3f;

	public float secondLoopGapMax = 0.6f;

	public float secondLoopTimeMin = 0.2f;

	public float secondLoopTimeMax = 0.3f;

	public float secondLoopIntensityMin = 0.1f;

	public float secondLoopIntensityMax = 0.2f;
}
