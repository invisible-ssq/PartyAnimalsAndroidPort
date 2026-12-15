using System;
using UnityEngine;

[Serializable]
public struct DisplaySpectrumSettings
{
	[Range(0f, 1f)]
	public float scale;

	public float windSpeed;

	public float windDirection;

	public float fetch;

	[Range(0f, 1f)]
	public float spreadBlend;

	[Range(0f, 1f)]
	public float swell;

	public float peakEnhancement;

	public float shortWavesFade;
}
