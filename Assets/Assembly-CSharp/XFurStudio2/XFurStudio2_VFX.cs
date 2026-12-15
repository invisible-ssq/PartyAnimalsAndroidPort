using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudio2_VFX : XFurStudioModule
{
	[Serializable]
	public class VFXEffect
	{
		public string name = "New Effect";

		public Color color;

		public Color specular;

		public float penetration;

		public float smoothness;

		public float intensity = 2f;

		public float fadeoutTime = 5f;

		public float normalFalloff = 0.15f;

		public Texture vfxMask;

		public float vfxTiling = 2f;

		public bool updated;
	}

	[SerializeField]
	protected Shader VFXProgressiveShader;

	private static Material vfxMat;

	private RenderTexture[] vfxTexture;

	private int internalRes;

	public bool disableOnLOD;

	protected float updateTime = 0.05f;

	private float timer;

	[SerializeField]
	protected ModuleQuality quality = ModuleQuality.Normal;

	public VFXEffect Snow = new VFXEffect
	{
		name = "SnowFX",
		color = new Color(0.85f, 0.95f, 1f, 1f),
		specular = new Color(0.45f, 0.5f, 0.6f),
		smoothness = 0.5f,
		intensity = 1.25f,
		fadeoutTime = 4f,
		vfxTiling = 2f,
		normalFalloff = 0.75f,
		penetration = 0.65f
	};

	public VFXEffect Rain = new VFXEffect
	{
		name = "RainFX",
		color = Color.white,
		specular = new Color(0.45f, 0.5f, 0.6f),
		smoothness = 0.75f,
		intensity = 1.25f,
		fadeoutTime = 4f,
		vfxTiling = 2f,
		normalFalloff = 0.75f
	};

	public VFXEffect Blood = new VFXEffect
	{
		name = "BloodFX",
		color = new Color(0.75f, 0.05f, 0.05f),
		specular = new Color(0.15f, 0.15f, 0.15f),
		smoothness = 0.2f,
		intensity = 1.25f,
		fadeoutTime = 10f,
		vfxTiling = 2f,
		normalFalloff = 0.75f
	};

	public RenderTexture[] VFXTexture => vfxTexture;

	public override void Setup(XFurStudioInstance xfurOwner, bool update = false)
	{
		if (!update)
		{
			moduleName = "VFX & Weather";
			version = "3.1";
			moduleStatus = 3;
			experimentalFeatures = false;
			isEnabled = true;
			hasMobileMode = true;
			hasSRPMode = true;
		}
		xfurInstance = xfurOwner;
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private static void DestroyMaterial()
	{
		if ((bool)vfxMat)
		{
			UnityEngine.Object.DestroyImmediate(vfxMat);
		}
	}

	public virtual void SetQuality(ModuleQuality targetQuality)
	{
		quality = targetQuality;
		switch (quality)
		{
		case ModuleQuality.VeryLow:
			internalRes = (base.Owner.FurDatabase.MobileMode ? 16 : 32);
			break;
		case ModuleQuality.Low:
			internalRes = (base.Owner.FurDatabase.MobileMode ? 32 : 64);
			break;
		case ModuleQuality.Normal:
			internalRes = (base.Owner.FurDatabase.MobileMode ? 64 : 128);
			break;
		case ModuleQuality.High:
			internalRes = (base.Owner.FurDatabase.MobileMode ? 128 : 256);
			break;
		}
	}

	public override void Load()
	{
		updateTime = UnityEngine.Random.Range(updateTime * 0.9f, updateTime * 1.1f);
		SetQuality(quality);
		RenderTextureDescriptor desc = new RenderTextureDescriptor(internalRes, internalRes, RenderTextureFormat.ARGB32, 0, 2);
		vfxTexture = new RenderTexture[base.Owner.MainRenderer.furProfiles.Length];
		for (int i = 0; i < vfxTexture.Length; i++)
		{
			if (base.Owner.MainRenderer.isFurMaterial[i])
			{
				vfxTexture[i] = RenderTexture.GetTemporary(desc);
				vfxTexture[i].filterMode = FilterMode.Bilinear;
				XFurStudioAPI.LoadPaintResources();
				XFurStudioAPI.FillTexture(base.Owner, Color.clear, vfxTexture[i], Color.clear);
				vfxTexture[i].name = "XFUR2_VFX" + i + "_" + base.Owner.name;
			}
		}
		if (!vfxMat)
		{
			vfxMat = new Material(VFXProgressiveShader);
		}
	}

	public override void MainLoop()
	{
		if (!criticalError && Application.isPlaying && Time.timeSinceLevelLoad > timer)
		{
			VFXPass();
			timer = Time.timeSinceLevelLoad + updateTime;
		}
	}

	public override void MainRenderLoop(MaterialPropertyBlock block, int furProfileIndex)
	{
		if (!criticalError)
		{
			block.SetTexture("_XFurVFXMask", vfxTexture[furProfileIndex]);
			block.SetColor("_XFurVFX1Color", Blood.color);
			block.SetColor("_XFurVFX2Color", Snow.color);
			block.SetFloat("_XFurVFX1Penetration", 1f - Blood.penetration);
			block.SetFloat("_XFurVFX2Penetration", 1f - Snow.penetration);
			block.SetFloat("_XFurVFX3Penetration", 1f - Rain.penetration);
			block.SetFloat("_XFurVFX1Smoothness", Blood.smoothness);
			block.SetFloat("_XFurVFX2Smoothness", Snow.smoothness);
			block.SetFloat("_XFurVFX3Smoothness", Rain.smoothness);
		}
	}

	public override void Unload()
	{
		if (vfxTexture == null)
		{
			return;
		}
		for (int i = 0; i < vfxTexture.Length; i++)
		{
			if ((bool)vfxTexture[i])
			{
				RenderTexture.ReleaseTemporary(vfxTexture[i]);
			}
		}
	}

	protected void VFXPass()
	{
		if (internalRes < 16)
		{
			Unload();
			Load();
		}
		if (!vfxMat)
		{
			vfxMat = new Material(VFXProgressiveShader);
		}
		Matrix4x4 localToWorldMatrix = base.Owner.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = base.Owner.CurrentMesh;
		RenderTextureDescriptor desc = new RenderTextureDescriptor(internalRes, internalRes, RenderTextureFormat.ARGB32, 0, 2);
		for (int i = 0; i < vfxTexture.Length; i++)
		{
			if ((bool)vfxTexture[i] && base.Owner.MainRenderer.isFurMaterial[i])
			{
				RenderTexture temporary = RenderTexture.GetTemporary(desc);
				vfxMat.SetFloat("_XFurBasicMode", (base.Owner.RenderingMode == XFurStudioInstance.XFurRenderingMode.BasicShells) ? 1 : 0);
				vfxMat.SetMatrix("_XFurObjectMatrix", base.Owner.transform.localToWorldMatrix);
				vfxMat.SetTexture("_InputMap", vfxTexture[i]);
				vfxMat.SetTexture("_VFXMask0", Blood.vfxMask ? Blood.vfxMask : Texture2D.whiteTexture);
				vfxMat.SetFloat("_VFXTiling0", Blood.vfxTiling);
				vfxMat.SetFloat("_FXAdd0", 0f);
				vfxMat.SetFloat("_FXMelt0", 1f / Blood.fadeoutTime * updateTime);
				vfxMat.SetTexture("_VFXMask1", Snow.vfxMask ? Snow.vfxMask : Texture2D.whiteTexture);
				vfxMat.SetFloat("_VFXTiling1", Snow.vfxTiling);
				vfxMat.SetFloat("_FXAdd1", Snow.intensity * updateTime);
				vfxMat.SetFloat("_FXMelt1", 1f / Snow.fadeoutTime * updateTime);
				vfxMat.SetFloat("_FXFalloff1", Snow.normalFalloff);
				vfxMat.SetTexture("_VFXMask2", Rain.vfxMask ? Rain.vfxMask : Texture2D.whiteTexture);
				vfxMat.SetFloat("_VFXTiling2", Rain.vfxTiling);
				vfxMat.SetFloat("_FXAdd2", Rain.intensity * updateTime);
				vfxMat.SetFloat("_FXMelt2", 1f / Rain.fadeoutTime * updateTime);
				vfxMat.SetFloat("_FXFalloff2", Rain.normalFalloff);
				if ((bool)XFurStudioInstance.WindZone)
				{
					vfxMat.SetVector("_XFurVFX1Direction", XFurStudioInstance.WindZone.SnowDirection);
					vfxMat.SetVector("_XFurVFX2Direction", XFurStudioInstance.WindZone.RainDirection);
					vfxMat.SetFloat("_XFurVFX1GlobalAdd", XFurStudioInstance.WindZone.SnowIntensity);
					vfxMat.SetFloat("_XFurVFX2GlobalAdd", XFurStudioInstance.WindZone.RainIntensity);
				}
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = temporary;
				GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
				vfxMat.SetPass(0);
				Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, i);
				RenderTexture.active = active;
				Graphics.Blit(temporary, vfxTexture[i]);
				RenderTexture.ReleaseTemporary(temporary);
			}
		}
	}
}
