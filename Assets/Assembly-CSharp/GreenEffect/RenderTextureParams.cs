using System;
using UnityEngine;

namespace GreenEffect;

[Serializable]
public struct RenderTextureParams
{
	public string tag;

	public RenderPass targetPass;

	public RenderTextureScaleFactor downScale;

	public RenderTextureDepthType depth;

	public RenderTextureFormat format;

	public Color clearColor;

	public void CreateRT(ref RenderTexture renderTexture)
	{
		if (renderTexture != null)
		{
			renderTexture.Release();
		}
		int width = Screen.width >> (int)downScale;
		int height = Screen.height >> (int)downScale;
		renderTexture = new RenderTexture(width, height, (int)depth, format);
	}

	public bool IsRTResolutionObsoleted(RenderTexture renderTexture)
	{
		int num = Screen.width >> (int)downScale;
		int num2 = Screen.height >> (int)downScale;
		if (renderTexture.width != num || renderTexture.height != num2)
		{
			return true;
		}
		return false;
	}
}
