using UnityEngine;

namespace XFurStudio2;

public static class XFurStudioAPI
{
	public enum PaintDataMode
	{
		FurMask,
		FurLength,
		FurThickness,
		FurOcclusion,
		FurColor,
		FurColorBlend,
		SnowFX,
		BloodFX,
		WaterFX,
		FurGrooming
	}

	public static Material FillerMaterial;

	public static Material PainterMaterial;

	public static Material UnwrapMaterial;

	public static void LoadPaintResources()
	{
		if (!PainterMaterial)
		{
			PainterMaterial = new Material(Shader.Find("Hidden/XFur Studio 2/Designer/Painter"));
		}
		if (!FillerMaterial)
		{
			FillerMaterial = new Material(Shader.Find("Hidden/XFur Studio 2/Designer/Filler"));
		}
		if (!UnwrapMaterial)
		{
			UnwrapMaterial = new Material(Shader.Find("Hidden/XFur Studio 2/Designer/Auto Unwrap"));
		}
	}

	public static void DisplayBrush(XFurStudioInstance target, int matIndex, Vector3 brushCenter, Vector3 brushNormal, float brushSize, float brushOpacity, float brushHardness, Texture brushTexture, Texture sourceAlbedo, RenderTexture outputAlbedo)
	{
		LoadPaintResources();
		Vector4 one = Vector4.one;
		Matrix4x4 localToWorldMatrix = target.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = target.CurrentMesh;
		PainterMaterial.SetVector("_BrushPosition", brushCenter);
		PainterMaterial.SetFloat("_BrushOpacity", brushOpacity * 2f);
		PainterMaterial.SetFloat("_BrushHardness", brushHardness);
		PainterMaterial.SetColor("_BrushColor", Color.cyan);
		PainterMaterial.SetTexture("_BrushShape", brushTexture);
		PainterMaterial.SetFloat("_BrushSize", brushSize);
		PainterMaterial.SetVector("_BrushNormal", brushNormal);
		PainterMaterial.SetFloat("_PaintR", one.x);
		PainterMaterial.SetFloat("_PaintG", one.y);
		PainterMaterial.SetFloat("_PaintB", one.z);
		PainterMaterial.SetFloat("_PaintA", one.w);
		RenderTexture temporary = RenderTexture.GetTemporary(1024, 1024, 24, RenderTextureFormat.ARGB32);
		RenderTexture temporary2 = RenderTexture.GetTemporary(1024, 1024, 24, RenderTextureFormat.ARGB32);
		Graphics.Blit(sourceAlbedo, temporary);
		PainterMaterial.SetTexture("_InputMap", temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary2;
		GL.Clear(clearDepth: true, clearColor: true, new Color(1f, 1f, 1f, 0f));
		PainterMaterial.SetPass(0);
		Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, matIndex);
		RenderTexture.active = active;
		FillUVCracks(target, temporary2);
		Graphics.Blit(temporary2, outputAlbedo);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public static void Groom(XFurStudioInstance target, int matIndex, Vector3 brushCenter, Vector3 brushNormal, float brushSize, float brushOpacity, float brushHardness, Vector3 groomDirection, bool invert = false)
	{
		LoadPaintResources();
		RenderTexture renderTexture = null;
		if ((bool)target.FurDataProfiles[matIndex].FurData1)
		{
			if (target.FurDataProfiles[matIndex].FurData1.GetType() != typeof(RenderTexture))
			{
				renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurData1.width, target.FurDataProfiles[matIndex].FurData1.height);
				Graphics.Blit(target.FurDataProfiles[matIndex].FurData1, renderTexture);
				target.FurDataProfiles[matIndex].FurData1 = renderTexture;
			}
			else
			{
				renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurData1;
			}
		}
		else
		{
			renderTexture = RenderTexture.GetTemporary(1024, 1024, 24, RenderTextureFormat.ARGB32);
			FillTexture(target, new Color(0.5f, 0.5f, 0.5f, 1f), renderTexture, new Color(0.5f, 0.5f, 0.5f, 1f), matIndex);
			target.FurDataProfiles[matIndex].FurData1 = renderTexture;
		}
		Matrix4x4 localToWorldMatrix = target.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = target.CurrentMesh;
		PainterMaterial.SetVector("_BrushPosition", brushCenter);
		PainterMaterial.SetFloat("_BrushOpacity", brushOpacity);
		PainterMaterial.SetFloat("_BrushHardness", brushHardness);
		PainterMaterial.SetColor("_BrushColor", new Vector4(groomDirection.x, groomDirection.y, groomDirection.z, 1f));
		PainterMaterial.SetFloat("_BrushSize", brushSize);
		PainterMaterial.SetVector("_BrushNormal", brushNormal);
		PainterMaterial.SetFloat("_BrushMixMode", invert ? 1 : 0);
		RenderTextureDescriptor desc = new RenderTextureDescriptor(renderTexture.width, renderTexture.height, RenderTextureFormat.ARGB32, 24);
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		RenderTexture temporary2 = RenderTexture.GetTemporary(desc);
		Graphics.Blit(renderTexture, temporary);
		PainterMaterial.SetTexture("_InputMap", temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary2;
		GL.Clear(clearDepth: true, clearColor: true, new Color(0.5f, 0.5f, 0.5f, 1f));
		PainterMaterial.SetPass(1);
		Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, matIndex);
		RenderTexture.active = active;
		Graphics.Blit(temporary2, renderTexture);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public static void Paint(XFurStudioInstance target, PaintDataMode painterMode, int matIndex, Vector3 brushCenter, Vector3 brushNormal, float brushSize, float brushOpacity, float brushHardness, Color brushColor, Texture brushTexture)
	{
		LoadPaintResources();
		RenderTexture renderTexture = null;
		Vector4 zero = Vector4.zero;
		RenderTextureDescriptor desc = new RenderTextureDescriptor(1024, 1024, RenderTextureFormat.ARGB32);
		Matrix4x4 localToWorldMatrix = target.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = target.CurrentMesh;
		PainterMaterial.SetFloat("_BrushMixMode", 0f);
		switch (painterMode)
		{
		case PaintDataMode.FurMask:
			brushHardness = 1f;
			brushOpacity = 1f;
			zero.x = 1f;
			if ((bool)target.FurDataProfiles[matIndex].FurData0)
			{
				if (target.FurDataProfiles[matIndex].FurData0.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurData0.width, target.FurDataProfiles[matIndex].FurData0.height);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurData0, renderTexture);
					target.FurDataProfiles[matIndex].FurData0 = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurData0;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.white, renderTexture, matIndex);
				target.FurDataProfiles[matIndex].FurData0 = renderTexture;
			}
			break;
		case PaintDataMode.FurLength:
			zero.y = 1f;
			if ((bool)target.FurDataProfiles[matIndex].FurData0)
			{
				if (target.FurDataProfiles[matIndex].FurData0.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurData0.width, target.FurDataProfiles[matIndex].FurData0.height, 24);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurData0, renderTexture);
					target.FurDataProfiles[matIndex].FurData0 = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurData0;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.white, renderTexture, matIndex);
				target.FurDataProfiles[matIndex].FurData0 = renderTexture;
			}
			break;
		case PaintDataMode.FurThickness:
			zero.w = 1f;
			brushColor.a = brushColor.r;
			if ((bool)target.FurDataProfiles[matIndex].FurData0)
			{
				if (target.FurDataProfiles[matIndex].FurData0.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurData0.width, target.FurDataProfiles[matIndex].FurData0.height, 24);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurData0, renderTexture);
					target.FurDataProfiles[matIndex].FurData0 = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurData0;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.white, renderTexture, matIndex);
				target.FurDataProfiles[matIndex].FurData0 = renderTexture;
			}
			break;
		case PaintDataMode.FurOcclusion:
			zero.z = 1f;
			if ((bool)target.FurDataProfiles[matIndex].FurData0)
			{
				if (target.FurDataProfiles[matIndex].FurData0.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurData0.width, target.FurDataProfiles[matIndex].FurData0.height, 24);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurData0, renderTexture);
					target.FurDataProfiles[matIndex].FurData0 = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurData0;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.white, renderTexture, matIndex);
				target.FurDataProfiles[matIndex].FurData0 = renderTexture;
			}
			break;
		case PaintDataMode.FurColor:
			zero.x = (zero.y = (zero.z = 1f));
			if ((bool)target.FurDataProfiles[matIndex].FurColorMap)
			{
				if (target.FurDataProfiles[matIndex].FurColorMap.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurColorMap.width, target.FurDataProfiles[matIndex].FurColorMap.height, 24);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurColorMap, renderTexture);
					target.FurDataProfiles[matIndex].FurColorMap = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurColorMap;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.white, renderTexture, matIndex);
				target.FurDataProfiles[matIndex].FurColorMap = renderTexture;
			}
			break;
		case PaintDataMode.FurColorBlend:
			zero.x = ((brushColor.r != 0.5f) ? 1 : 0);
			zero.y = ((brushColor.g != 0.5f) ? 1 : 0);
			zero.z = ((brushColor.b != 0.5f) ? 1 : 0);
			zero.w = ((brushColor.a != 0.5f) ? 1 : 0);
			if ((bool)target.FurDataProfiles[matIndex].FurColorVariation)
			{
				if (target.FurDataProfiles[matIndex].FurColorVariation.GetType() != typeof(RenderTexture))
				{
					renderTexture = RenderTexture.GetTemporary(target.FurDataProfiles[matIndex].FurColorVariation.width, target.FurDataProfiles[matIndex].FurColorVariation.height, 24);
					Graphics.Blit(target.FurDataProfiles[matIndex].FurColorVariation, renderTexture);
					target.FurDataProfiles[matIndex].FurData0 = renderTexture;
				}
				else
				{
					renderTexture = (RenderTexture)target.FurDataProfiles[matIndex].FurColorVariation;
				}
			}
			else
			{
				renderTexture = RenderTexture.GetTemporary(desc);
				FillTexture(target, Color.clear, renderTexture, Color.clear, matIndex);
				target.FurDataProfiles[matIndex].FurColorVariation = renderTexture;
			}
			break;
		case PaintDataMode.SnowFX:
			zero.x = 0f;
			zero.y = 1f;
			zero.z = 0f;
			zero.w = 0f;
			brushColor = Color.white;
			PainterMaterial.SetFloat("_BrushMixMode", 1f);
			if (target.VFXModule.enabled)
			{
				renderTexture = target.VFXModule.VFXTexture[matIndex];
				break;
			}
			return;
		case PaintDataMode.BloodFX:
			zero.x = 1f;
			zero.y = 0f;
			zero.z = 0f;
			zero.w = 0f;
			brushColor = Color.white;
			PainterMaterial.SetFloat("_BrushMixMode", 1f);
			if (target.VFXModule.enabled)
			{
				renderTexture = target.VFXModule.VFXTexture[matIndex];
				break;
			}
			return;
		case PaintDataMode.WaterFX:
			zero.x = 0f;
			zero.y = 0f;
			zero.z = 1f;
			zero.w = 0f;
			brushColor = Color.white;
			PainterMaterial.SetFloat("_BrushMixMode", 1f);
			if (target.VFXModule.enabled)
			{
				renderTexture = target.VFXModule.VFXTexture[matIndex];
				break;
			}
			return;
		}
		PainterMaterial.SetVector("_BrushPosition", brushCenter);
		PainterMaterial.SetFloat("_BrushOpacity", brushOpacity);
		PainterMaterial.SetFloat("_BrushHardness", brushHardness);
		PainterMaterial.SetColor("_BrushColor", brushColor);
		PainterMaterial.SetTexture("_BrushShape", brushTexture);
		PainterMaterial.SetFloat("_BrushSize", brushSize);
		PainterMaterial.SetVector("_BrushNormal", brushNormal);
		PainterMaterial.SetFloat("_PaintR", zero.x);
		PainterMaterial.SetFloat("_PaintG", zero.y);
		PainterMaterial.SetFloat("_PaintB", zero.z);
		PainterMaterial.SetFloat("_PaintA", zero.w);
		desc = new RenderTextureDescriptor(renderTexture.width, renderTexture.height, RenderTextureFormat.ARGB32, 24);
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		RenderTexture temporary2 = RenderTexture.GetTemporary(desc);
		Graphics.Blit(renderTexture, temporary);
		PainterMaterial.SetTexture("_InputMap", temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary2;
		GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
		PainterMaterial.SetPass(0);
		Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, matIndex);
		RenderTexture.active = active;
		FillUVCracks(target, temporary2);
		Graphics.Blit(temporary2, renderTexture);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public static void FillTexture(XFurStudioInstance target, Color color, RenderTexture sourceTex, Color backgroundColor, int matIndex = 0)
	{
		LoadPaintResources();
		RenderTextureDescriptor desc = new RenderTextureDescriptor(sourceTex.width, sourceTex.height, sourceTex.format, sourceTex.depth);
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		Matrix4x4 localToWorldMatrix = target.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = target.CurrentMesh;
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		GL.Clear(clearDepth: true, clearColor: true, backgroundColor);
		UnwrapMaterial.SetVector("_FillColor", color);
		UnwrapMaterial.SetPass(0);
		Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, matIndex);
		RenderTexture.active = active;
		Graphics.Blit(temporary, sourceTex);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private static void FillTexture(XFurStudioInstance target, Color color, RenderTexture sourceTex, int matIndex = 0)
	{
		LoadPaintResources();
		RenderTextureDescriptor desc = new RenderTextureDescriptor(sourceTex.width, sourceTex.height, sourceTex.format, sourceTex.depth);
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		Matrix4x4 localToWorldMatrix = target.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = target.CurrentMesh;
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		GL.Clear(clearDepth: true, clearColor: true, color);
		UnwrapMaterial.SetColor("_FillColor", color);
		UnwrapMaterial.SetPass(0);
		Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, matIndex);
		RenderTexture.active = active;
		Graphics.Blit(temporary, sourceTex);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private static void FillUVCracks(XFurStudioInstance target, RenderTexture sourceTex, int matIndex = 0)
	{
		LoadPaintResources();
		RenderTextureDescriptor desc = new RenderTextureDescriptor(sourceTex.width, sourceTex.height, sourceTex.format, sourceTex.depth);
		RenderTexture temporary = RenderTexture.GetTemporary(desc);
		RenderTexture temporary2 = RenderTexture.GetTemporary(desc);
		RenderTexture temporary3 = RenderTexture.GetTemporary(desc);
		FillTexture(target, Color.white, temporary3, Color.black, matIndex);
		FillTexture(target, Color.clear, temporary, Color.clear, matIndex);
		Graphics.Blit(sourceTex, temporary);
		if ((bool)FillerMaterial)
		{
			FillerMaterial.SetTexture("_UVLayout", temporary3);
			Graphics.Blit(temporary, temporary2, FillerMaterial);
		}
		Graphics.Blit(temporary2, sourceTex);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary3);
	}
}
