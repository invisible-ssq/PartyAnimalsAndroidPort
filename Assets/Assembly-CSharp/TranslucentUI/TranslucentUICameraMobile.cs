using UnityEngine;

namespace TranslucentUI;

[AddComponentMenu("TranslucentUI/TranslucentUICameraMobile")]
[RequireComponent(typeof(Camera))]
public class TranslucentUICameraMobile : MonoBehaviour
{
	private RenderTexture blurRT = null;

	private Material cameraBlurMat;

	private float lastCameraUpdateTime;

	private float minCameraUpdateGap;

	private int screenHeight;

	private int screenWidth;

	public BlurOption blurOption = BlurOption.BlurBackground;

	[Range(0f, 4f)]
	public int DownSample = 2;

	[Range(0f, 4f)]
	public int Iterations = 2;

	[Range(0f, 60f)]
	public int UpdateFrameRate = 60;

	public RenderTexture BlurRT => blurRT;

	private void Awake()
	{
		cameraBlurMat = new Material(Shader.Find("Recreate/UI/CameraBlurMobile"));
		blurRT = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
		screenHeight = Screen.height;
		screenWidth = Screen.width;
		lastCameraUpdateTime = 0f;
	}

	private void Update()
	{
		minCameraUpdateGap = 1f / (float)UpdateFrameRate;
		if (blurOption != 0)
		{
		}
	}

	private void BlurBackground(RenderTexture source, RenderTexture destination)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		int num = 2 * Iterations;
		for (int i = 0; i < num; i++)
		{
			float num2 = 0.6f;
			float value = (float)i * num2 + num2;
			cameraBlurMat.SetFloat("_Radius", value);
			Graphics.Blit(source, temporary, cameraBlurMat);
			source.DiscardContents();
			if (i == num - 1)
			{
				if (blurOption == BlurOption.BlurBehindUI)
				{
					destination.DiscardContents();
				}
				Graphics.Blit(temporary, destination, cameraBlurMat);
			}
			else
			{
				Graphics.Blit(temporary, source, cameraBlurMat);
				temporary.DiscardContents();
			}
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (screenWidth != Screen.width && screenHeight != Screen.height)
		{
			screenWidth = Screen.width;
			screenHeight = Screen.height;
			blurRT.height = Screen.height;
			blurRT.width = Screen.width;
		}
		if (blurOption == BlurOption.BlurBackground)
		{
			if (Iterations == 0)
			{
				Graphics.Blit(source, destination);
				return;
			}
			int width = Screen.width >> DownSample;
			int height = Screen.height >> DownSample;
			RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, source.format);
			Graphics.Blit(source, temporary);
			BlurBackground(temporary, destination);
			RenderTexture.ReleaseTemporary(temporary);
		}
		else
		{
			if (blurOption != BlurOption.BlurBehindUI)
			{
				return;
			}
			if (Iterations == 0)
			{
				Graphics.Blit(source, blurRT);
				Graphics.Blit(source, destination);
				return;
			}
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime - lastCameraUpdateTime >= minCameraUpdateGap)
			{
				int width2 = Screen.width >> DownSample;
				int height2 = Screen.height >> DownSample;
				RenderTexture temporary2 = RenderTexture.GetTemporary(width2, height2, 0, source.format);
				Graphics.Blit(source, temporary2);
				BlurBackground(temporary2, blurRT);
				RenderTexture.ReleaseTemporary(temporary2);
				lastCameraUpdateTime = Time.unscaledTime;
			}
			Graphics.Blit(source, destination);
		}
	}
}
