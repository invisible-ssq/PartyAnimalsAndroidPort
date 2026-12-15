using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public class XFurStudio2_Physics : XFurStudioModule
{
	private struct PhysicsSimulationData
	{
		public RenderTexture internalPass0;

		public RenderTexture internalPass1;

		public RenderTexture physicsPass;
	}

	public ModuleQuality quality = ModuleQuality.Normal;

	public bool disableOnLOD = false;

	public float gravityStrength = 0.5f;

	public float physicsSensitivity = 0.35f;

	private int toPass = 0;

	[SerializeField]
	protected bool[] perMatPhysics;

	private int internalRes;

	private PhysicsSimulationData[] perProfilePhysicsData;

	[SerializeField]
	protected Shader PhysicsShader;

	private Material physicsMat;

	private Vector3 prevPos;

	public override void Setup(XFurStudioInstance xfurOwner, bool update = false)
	{
		if (!update)
		{
			moduleName = "Fur Physics";
			version = "2.0";
			moduleStatus = 2;
			experimentalFeatures = false;
			isEnabled = true;
			hasMobileMode = true;
			hasSRPMode = true;
		}
		xfurInstance = xfurOwner;
	}

	public virtual void SetQuality(ModuleQuality targetQuality)
	{
		quality = targetQuality;
		switch (quality)
		{
		case ModuleQuality.VeryLow:
			internalRes = 16;
			break;
		case ModuleQuality.Low:
			internalRes = 32;
			break;
		case ModuleQuality.Normal:
			internalRes = 64;
			break;
		case ModuleQuality.High:
			internalRes = 128;
			break;
		}
	}

	protected void PhysicsPass(int pass = 0)
	{
		if (internalRes < 16)
		{
			SetQuality(quality);
		}
		if (pass == 0)
		{
			prevPos = base.Owner.transform.position;
		}
		RenderTextureDescriptor desc = new RenderTextureDescriptor(internalRes, internalRes, RenderTextureFormat.ARGBHalf, 0, 0);
		Matrix4x4 localToWorldMatrix = base.Owner.CurrentFurRenderer.renderer.transform.localToWorldMatrix;
		Mesh currentMesh = base.Owner.CurrentMesh;
		for (int i = 0; i < perProfilePhysicsData.Length; i++)
		{
			if (perMatPhysics[i] && base.Owner.MainRenderer.isFurMaterial[i])
			{
				RenderTexture temporary = RenderTexture.GetTemporary(desc);
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = temporary;
				physicsMat.SetFloat("_XFurBasicMode", (base.Owner.RenderingMode == XFurStudioInstance.XFurRenderingMode.BasicShells) ? 1 : 0);
				physicsMat.SetMatrix("_XFurObjectMatrix", base.Owner.transform.localToWorldMatrix);
				switch (pass)
				{
				case 0:
					GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
					physicsMat.SetVector("_WorldPosition", base.Owner.transform.position);
					physicsMat.SetPass(0);
					Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, i);
					Graphics.Blit(temporary, perProfilePhysicsData[i].internalPass0);
					break;
				case 1:
					GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
					physicsMat.SetFloat("_XFurPhysicsSensitivity", physicsSensitivity * 150f);
					physicsMat.SetFloat("_XFurGravityStrength", gravityStrength);
					physicsMat.SetVector("_WorldPosition", base.Owner.transform.position);
					physicsMat.SetVector("_WorldDirection", prevPos - base.Owner.transform.position);
					physicsMat.SetTexture("_InputMap", perProfilePhysicsData[i].internalPass0);
					physicsMat.SetPass(1);
					Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, i);
					Graphics.Blit(temporary, perProfilePhysicsData[i].internalPass1);
					break;
				case 2:
					GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
					physicsMat.SetTexture("_InputMap", perProfilePhysicsData[i].internalPass1);
					physicsMat.SetTexture("_PhysicsMap", perProfilePhysicsData[i].physicsPass);
					physicsMat.SetPass(2);
					Graphics.DrawMeshNow(currentMesh, localToWorldMatrix, i);
					Graphics.Blit(temporary, perProfilePhysicsData[i].physicsPass);
					break;
				}
				RenderTexture.active = active;
				RenderTexture.ReleaseTemporary(temporary);
			}
		}
	}

	public override void Load()
	{
		if (perMatPhysics == null || perMatPhysics.Length != base.Owner.MainRenderer.furProfiles.Length)
		{
			perMatPhysics = new bool[base.Owner.MainRenderer.furProfiles.Length];
			for (int i = 0; i < perMatPhysics.Length; i++)
			{
				perMatPhysics[i] = true;
			}
		}
		if (!Application.isPlaying)
		{
			return;
		}
		SetQuality(quality);
		RenderTextureDescriptor desc = new RenderTextureDescriptor(internalRes, internalRes, RenderTextureFormat.ARGBHalf, 0, 0);
		perProfilePhysicsData = new PhysicsSimulationData[perMatPhysics.Length];
		for (int j = 0; j < perProfilePhysicsData.Length; j++)
		{
			if (perMatPhysics[j] && base.Owner.MainRenderer.isFurMaterial[j])
			{
				perProfilePhysicsData[j] = new PhysicsSimulationData
				{
					physicsPass = RenderTexture.GetTemporary(desc),
					internalPass0 = RenderTexture.GetTemporary(desc),
					internalPass1 = RenderTexture.GetTemporary(desc)
				};
				XFurStudioAPI.LoadPaintResources();
				XFurStudioAPI.FillTexture(base.Owner, new Color(0f, 0f, 0f), perProfilePhysicsData[j].internalPass0, new Color(0f, 0f, 0f));
				XFurStudioAPI.FillTexture(base.Owner, new Color(0f, 0f, 0f), perProfilePhysicsData[j].internalPass1, new Color(0f, 0f, 0f));
				XFurStudioAPI.FillTexture(base.Owner, new Color(1f, 1f, 1f), perProfilePhysicsData[j].physicsPass, new Color(1f, 1f, 1f));
				perProfilePhysicsData[j].internalPass0.name = "XFUR2_PHYSPASS_A" + j + "_" + base.Owner.name;
				perProfilePhysicsData[j].internalPass1.name = "XFUR2_PHYSPASS_B" + j + "_" + base.Owner.name;
				perProfilePhysicsData[j].physicsPass.name = "XFUR2_PHYSPASS_C" + j + "_" + base.Owner.name;
			}
		}
		if (!physicsMat)
		{
			physicsMat = new Material(PhysicsShader);
		}
	}

	public override void MainLoop()
	{
		if (Application.isPlaying)
		{
			PhysicsPass(toPass);
			toPass = ((toPass == 0) ? 1 : 0);
			PhysicsPass(2);
		}
	}

	public override void MainRenderLoop(MaterialPropertyBlock block, int furProfileIndex)
	{
		if (!perMatPhysics[furProfileIndex] || (bool)perProfilePhysicsData[furProfileIndex].physicsPass)
		{
		}
		block.SetTexture("_XFurPhysics", perProfilePhysicsData[furProfileIndex].physicsPass);
	}

	public override void Unload()
	{
		if (perProfilePhysicsData == null)
		{
			return;
		}
		for (int i = 0; i < perProfilePhysicsData.Length; i++)
		{
			if (perMatPhysics[i])
			{
				RenderTexture.ReleaseTemporary(perProfilePhysicsData[i].internalPass0);
				RenderTexture.ReleaseTemporary(perProfilePhysicsData[i].internalPass1);
				RenderTexture.ReleaseTemporary(perProfilePhysicsData[i].physicsPass);
			}
		}
	}

	public override void UnloadResources()
	{
		base.UnloadResources();
		if ((bool)physicsMat)
		{
			UnityEngine.Object.DestroyImmediate(physicsMat);
		}
	}
}
