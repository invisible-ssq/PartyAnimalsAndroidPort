using System;
using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudio2_Decals : XFurStudioModule
{
	public enum MixingMode
	{
		Overlay,
		Add,
		Multiply
	}

	[Serializable]
	public class DecalDefinition
	{
		public Color color = Color.white;

		public Texture sourceDecal;

		public Vector2 offset;

		public Vector2 tiling = Vector2.one;

		public MixingMode mixingMode;
	}

	[Serializable]
	public class PerProfileDecals
	{
		public bool enabled;

		[NonSerialized]
		public bool[] folds = new bool[4];

		public RenderTexture finalOutput;

		public List<DecalDefinition> decals = new List<DecalDefinition>();
	}

	[SerializeField]
	protected Shader DecalsShader;

	private static Material decalsMat;

	public List<PerProfileDecals> ProfileDecals = new List<PerProfileDecals>();

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	public static void DestroyMaterial()
	{
		if ((bool)decalsMat)
		{
			UnityEngine.Object.DestroyImmediate(decalsMat);
		}
	}

	public override void Load()
	{
		if ((bool)base.Owner.MainRenderer.renderer && ProfileDecals.Count != base.Owner.MainRenderer.materials.Length)
		{
			ProfileDecals = new List<PerProfileDecals>();
			for (int i = 0; i < base.Owner.MainRenderer.materials.Length; i++)
			{
				ProfileDecals.Add(new PerProfileDecals());
				ProfileDecals[i].enabled = base.Owner.MainRenderer.isFurMaterial[i];
			}
		}
		if (!decalsMat && (bool)DecalsShader)
		{
			decalsMat = new Material(DecalsShader);
		}
	}

	private void GenerateDecals()
	{
		for (int i = 0; i < ProfileDecals.Count; i++)
		{
			RenderTexture.ReleaseTemporary(ProfileDecals[i].finalOutput);
			RenderTexture temporary;
			if ((bool)base.Owner.FurDataProfiles[i].FurColorMap)
			{
				temporary = RenderTexture.GetTemporary(base.Owner.FurDataProfiles[i].FurColorMap.width, base.Owner.FurDataProfiles[i].FurColorMap.height);
				Graphics.Blit(base.Owner.FurDataProfiles[i].FurColorMap, temporary);
			}
			else
			{
				temporary = RenderTexture.GetTemporary(1024, 1024);
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = temporary;
				GL.Clear(clearDepth: true, clearColor: true, Color.white);
				RenderTexture.active = active;
			}
			ProfileDecals[i].finalOutput = RenderTexture.GetTemporary(temporary.width, temporary.height);
			ProfileDecals[i].finalOutput.name = "XFUR DECAL";
			RenderTexture temporary2 = RenderTexture.GetTemporary(temporary.width, temporary.height);
			for (int j = 0; j < ProfileDecals[i].decals.Count; j++)
			{
				decalsMat.SetTexture("_Decal", ProfileDecals[i].decals[j].sourceDecal ? ProfileDecals[i].decals[j].sourceDecal : Texture2D.blackTexture);
				decalsMat.SetVector("_DecalOffsetTiling", new Vector4(ProfileDecals[i].decals[j].offset.x, ProfileDecals[i].decals[j].offset.y, ProfileDecals[i].decals[j].tiling.x, ProfileDecals[i].decals[j].tiling.y));
				decalsMat.SetFloat("_MixMode", (float)ProfileDecals[i].decals[j].mixingMode);
				decalsMat.SetColor("_DecalColor", ProfileDecals[i].decals[j].color);
				Graphics.Blit(temporary, ProfileDecals[i].finalOutput, decalsMat);
				Graphics.Blit(ProfileDecals[i].finalOutput, temporary);
			}
			RenderTexture.ReleaseTemporary(temporary);
			RenderTexture.ReleaseTemporary(temporary2);
		}
	}

	public override void MainRenderLoop(MaterialPropertyBlock block, int furProfileIndex)
	{
		if (!criticalError && base.enabled)
		{
			if (!decalsMat && (bool)DecalsShader)
			{
				decalsMat = new Material(DecalsShader);
			}
			GenerateDecals();
			if (ProfileDecals[furProfileIndex].enabled && (bool)ProfileDecals[furProfileIndex].finalOutput)
			{
				block.SetTexture("_XFurMainColorMap", ProfileDecals[furProfileIndex].finalOutput);
			}
		}
	}

	public override void Unload()
	{
		UnloadResources();
	}

	public override void UnloadResources()
	{
		for (int i = 0; i < ProfileDecals.Count; i++)
		{
			RenderTexture.ReleaseTemporary(ProfileDecals[i].finalOutput);
		}
	}
}
