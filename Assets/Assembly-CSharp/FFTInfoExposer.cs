using UnityEngine;
using UnityEngine.UI;

public class FFTInfoExposer : MonoBehaviour
{
	public WavesGenerator WavesGenerator;

	public RenderTexture displacement;

	public RenderTexture derivatives;

	public RenderTexture turbulence;

	public Texture2D gaussianNoise;

	public RenderTexture precomputedData;

	public RenderTexture initialSpectrum;

	private void Start()
	{
		if (WavesGenerator != null)
		{
			displacement = WavesGenerator.cascade2.Displacement;
			derivatives = WavesGenerator.cascade2.Derivatives;
			turbulence = WavesGenerator.cascade2.Turbulence;
			gaussianNoise = WavesGenerator.cascade2.GaussianNoise;
			precomputedData = WavesGenerator.cascade2.PrecomputedData;
			initialSpectrum = WavesGenerator.cascade2.InitialSpectrum;
			try
			{
				Shader.SetGlobalTexture("_Displacement_c0", WavesGenerator.cascade0.Displacement);
				Shader.SetGlobalTexture("_Displacement_c1", WavesGenerator.cascade1.Displacement);
				Shader.SetGlobalTexture("_Displacement_c2", WavesGenerator.cascade2.Displacement);
				Shader.SetGlobalTexture("_Derivatives_c0", WavesGenerator.cascade0.Derivatives);
				Shader.SetGlobalTexture("_Derivatives_c1", WavesGenerator.cascade1.Derivatives);
				Shader.SetGlobalTexture("_Derivatives_c2", WavesGenerator.cascade2.Derivatives);
				GameObject.Find("FFT_Canvas/Group/RawImage 0").GetComponent<RawImage>().texture = displacement;
				GameObject.Find("FFT_Canvas/Group/RawImage 1").GetComponent<RawImage>().texture = derivatives;
				GameObject.Find("FFT_Canvas/Group/RawImage 2").GetComponent<RawImage>().texture = turbulence;
				GameObject.Find("FFT_Canvas/Group/RawImage 3").GetComponent<RawImage>().texture = gaussianNoise;
				GameObject.Find("FFT_Canvas/Group/RawImage 4").GetComponent<RawImage>().texture = precomputedData;
				GameObject.Find("FFT_Canvas/Group/RawImage 5").GetComponent<RawImage>().texture = initialSpectrum;
			}
			catch
			{
			}
		}
	}

	private void Update()
	{
	}
}
