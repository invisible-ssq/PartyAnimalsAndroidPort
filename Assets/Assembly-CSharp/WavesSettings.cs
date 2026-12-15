using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New waves settings", menuName = "Ocean/Waves Settings")]
public class WavesSettings : ScriptableObject
{
	public float g;

	public float depth;

	[Range(0f, 1f)]
	public float lambda;

	public DisplaySpectrumSettings local;

	public DisplaySpectrumSettings swell;

	private SpectrumSettings[] spectrums = new SpectrumSettings[2];

	private readonly int G_PROP = Shader.PropertyToID("GravityAcceleration");

	private readonly int DEPTH_PROP = Shader.PropertyToID("Depth");

	private readonly int SPECTRUMS_PROP = Shader.PropertyToID("Spectrums");

	public void SetParametersToShader(ComputeShader shader, int kernelIndex, ComputeBuffer paramsBuffer)
	{
		shader.SetFloat(G_PROP, g);
		shader.SetFloat(DEPTH_PROP, depth);
		FillSettingsStruct(local, ref spectrums[0]);
		FillSettingsStruct(swell, ref spectrums[1]);
		paramsBuffer.SetData(spectrums);
		shader.SetBuffer(kernelIndex, SPECTRUMS_PROP, paramsBuffer);
	}

	private void FillSettingsStruct(DisplaySpectrumSettings display, ref SpectrumSettings settings)
	{
		settings.scale = display.scale;
		settings.angle = display.windDirection / 180f * (float)Math.PI;
		settings.spreadBlend = display.spreadBlend;
		settings.swell = Mathf.Clamp(display.swell, 0.01f, 1f);
		settings.alpha = JonswapAlpha(g, display.fetch, display.windSpeed);
		settings.peakOmega = JonswapPeakFrequency(g, display.fetch, display.windSpeed);
		settings.gamma = display.peakEnhancement;
		settings.shortWavesFade = display.shortWavesFade;
	}

	private float JonswapAlpha(float g, float fetch, float windSpeed)
	{
		return 0.076f * Mathf.Pow(g * fetch / windSpeed / windSpeed, -0.22f);
	}

	private float JonswapPeakFrequency(float g, float fetch, float windSpeed)
	{
		return 22f * Mathf.Pow(windSpeed * fetch / g / g, -0.33f);
	}
}
