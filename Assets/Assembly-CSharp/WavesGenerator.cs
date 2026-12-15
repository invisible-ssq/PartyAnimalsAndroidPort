using System;
using UnityEngine;
using UnityEngine.Rendering;

public class WavesGenerator : MonoBehaviour
{
	public WavesCascade cascade0;

	public WavesCascade cascade1;

	public WavesCascade cascade2;

	[SerializeField]
	private int size = 256;

	[SerializeField]
	private WavesSettings wavesSettings;

	[SerializeField]
	private bool alwaysRecalculateInitials = false;

	[SerializeField]
	private float lengthScale0 = 250f;

	[SerializeField]
	private float lengthScale1 = 17f;

	[SerializeField]
	private float lengthScale2 = 5f;

	[SerializeField]
	private ComputeShader fftShader;

	[SerializeField]
	private ComputeShader initialSpectrumShader;

	[SerializeField]
	private ComputeShader timeDependentSpectrumShader;

	[SerializeField]
	private ComputeShader texturesMergerShader;

	private Texture2D gaussianNoise;

	private FastFourierTransform fft;

	private Texture2D physicsReadback;

	private void Awake()
	{
		Application.targetFrameRate = -1;
		fft = new FastFourierTransform(size, fftShader);
		gaussianNoise = GetNoiseTexture(size);
		cascade0 = new WavesCascade(size, initialSpectrumShader, timeDependentSpectrumShader, texturesMergerShader, fft, gaussianNoise);
		cascade1 = new WavesCascade(size, initialSpectrumShader, timeDependentSpectrumShader, texturesMergerShader, fft, gaussianNoise);
		cascade2 = new WavesCascade(size, initialSpectrumShader, timeDependentSpectrumShader, texturesMergerShader, fft, gaussianNoise);
		InitialiseCascades();
		physicsReadback = new Texture2D(size, size, TextureFormat.RGBAFloat, mipChain: false);
	}

	private void InitialiseCascades()
	{
		float num = (float)Math.PI * 2f / lengthScale1 * 6f;
		float num2 = (float)Math.PI * 2f / lengthScale2 * 6f;
		cascade0.CalculateInitials(wavesSettings, lengthScale0, 0.0001f, num);
		cascade1.CalculateInitials(wavesSettings, lengthScale1, num, num2);
		cascade2.CalculateInitials(wavesSettings, lengthScale2, num2, 9999f);
		Shader.SetGlobalFloat("LengthScale0", lengthScale0);
		Shader.SetGlobalFloat("LengthScale1", lengthScale1);
		Shader.SetGlobalFloat("LengthScale2", lengthScale2);
	}

	private void Update()
	{
		if (alwaysRecalculateInitials)
		{
			InitialiseCascades();
		}
		cascade0.CalculateWavesAtTime(Time.time);
		cascade1.CalculateWavesAtTime(Time.time);
		cascade2.CalculateWavesAtTime(Time.time);
		RequestReadbacks();
	}

	private Texture2D GetNoiseTexture(int size)
	{
		string text = "GaussianNoiseTexture" + size + "x" + size;
		Texture2D texture2D = Resources.Load<Texture2D>("GaussianNoiseTextures/" + text);
		return texture2D ? texture2D : GenerateNoiseTexture(size, saveIntoAssetFile: true);
	}

	private Texture2D GenerateNoiseTexture(int size, bool saveIntoAssetFile)
	{
		Texture2D texture2D = new Texture2D(size, size, TextureFormat.RGFloat, mipChain: false, linear: true);
		texture2D.filterMode = FilterMode.Point;
		for (int i = 0; i < size; i++)
		{
			for (int j = 0; j < size; j++)
			{
				texture2D.SetPixel(i, j, new Vector4(NormalRandom(), NormalRandom()));
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	private float NormalRandom()
	{
		return Mathf.Cos((float)Math.PI * 2f * UnityEngine.Random.value) * Mathf.Sqrt(-2f * Mathf.Log(UnityEngine.Random.value));
	}

	private void OnDestroy()
	{
		cascade0.Dispose();
		cascade1.Dispose();
		cascade2.Dispose();
	}

	private void RequestReadbacks()
	{
		AsyncGPUReadback.Request(cascade0.Displacement, 0, TextureFormat.RGBAFloat, OnCompleteReadback);
	}

	public float GetWaterHeight(Vector3 position)
	{
		Vector3 waterDisplacement = GetWaterDisplacement(position);
		waterDisplacement = GetWaterDisplacement(position - waterDisplacement);
		waterDisplacement = GetWaterDisplacement(position - waterDisplacement);
		return GetWaterDisplacement(position - waterDisplacement).y;
	}

	public Vector3 GetWaterDisplacement(Vector3 position)
	{
		Color pixelBilinear = physicsReadback.GetPixelBilinear(position.x / lengthScale0, position.z / lengthScale0);
		return new Vector3(pixelBilinear.r, pixelBilinear.g, pixelBilinear.b);
	}

	private void OnCompleteReadback(AsyncGPUReadbackRequest request)
	{
		OnCompleteReadback(request, physicsReadback);
	}

	private void OnCompleteReadback(AsyncGPUReadbackRequest request, Texture2D result)
	{
		if (request.hasError)
		{
			Debug.Log("GPU readback error detected.");
		}
		else if (result != null)
		{
			result.LoadRawTextureData(request.GetData<Color>());
			result.Apply();
		}
	}
}
