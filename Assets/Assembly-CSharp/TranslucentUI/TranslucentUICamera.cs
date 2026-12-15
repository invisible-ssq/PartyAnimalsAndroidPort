using UnityEngine;

namespace TranslucentUI;

[AddComponentMenu("TranslucentUI/TranslucentUICamera")]
public class TranslucentUICamera : MonoBehaviour
{
	private Material blurBackgroundMat;

	private int screenHeight;

	private int screenWidth;

	[Range(0f, 1f)]
	public float blurValue = 0f;

	public BlurKernelSize kernalSize = BlurKernelSize.Big;

	[Range(0f, 4f)]
	public int DownSample = 2;

	[Range(0f, 4f)]
	public int Iterations = 4;

	private RenderTexture BlurRT { get; set; } = null;


	private void Awake()
	{
		Shader shader = Shader.Find("Recreate/UI/CameraBlur");
		if (shader != null)
		{
			blurBackgroundMat = new Material(shader);
		}
		BlurRT = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
		screenHeight = Screen.height;
		screenWidth = Screen.width;
		BlurRT.Create();
	}

	private void BlurBackground(RenderTexture source, RenderTexture destination)
	{
		if (blurBackgroundMat == null)
		{
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, source.format);
		int num = (int)kernalSize;
		for (int i = 0; i < Iterations; i++)
		{
			float value = (float)i * 0.6f + 0.6f;
			blurBackgroundMat.SetFloat("_Radius", value);
			Graphics.Blit(source, temporary, blurBackgroundMat, num + 1);
			source.DiscardContents();
			if (i == Iterations - 1)
			{
				Graphics.Blit(temporary, destination, blurBackgroundMat, num + 2);
				continue;
			}
			Graphics.Blit(temporary, source, blurBackgroundMat, num + 2);
			temporary.DiscardContents();
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (screenWidth != Screen.width && screenHeight != Screen.height)
		{
			screenWidth = Screen.width;
			screenHeight = Screen.height;
			BlurRT = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32);
		}
		if (Iterations == 0)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (blurBackgroundMat != null)
		{
			blurBackgroundMat.SetFloat("_Value", blurValue);
		}
		int width = (int)Mathf.Lerp(Screen.width, Screen.width >> DownSample, blurValue);
		int height = (int)Mathf.Lerp(Screen.height, Screen.height >> DownSample, blurValue);
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, source.format);
		Graphics.Blit(source, temporary);
		BlurBackground(temporary, destination);
		RenderTexture.ReleaseTemporary(temporary);
	}
}
