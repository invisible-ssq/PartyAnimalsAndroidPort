using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_FXModule : XFur_SystemModule
{
	[SerializeField]
	protected FurFXConfiguration snowSettings = new FurFXConfiguration(0, vanishMode: true, Color.white, new Color(0.3f, 0.3f, 0.3f, 0.15f));

	[SerializeField]
	protected FurFXConfiguration bloodSettings = new FurFXConfiguration(0, vanishMode: true, new Color(0.5f, 0f, 0f), new Color(0.15f, 0f, 0f, 0f), 30f, wind: false, clumps: true, null, 1f, 0.8f);

	[SerializeField]
	protected FurFXConfiguration waterSettings = new FurFXConfiguration(0, vanishMode: true, new Color(0.5f, 0.5f, 0.5f), new Color(0.3f, 0.3f, 0.3f, 0.85f));

	[SerializeField]
	protected FurFXConfiguration customFX0Settings;

	[SerializeField]
	protected bool forceUpdateNormals;

	[SerializeField]
	protected bool autoFixMeshTransform;

	[SerializeField]
	protected int maxIterations = 4;

	private float timerNormals;

	private float timerFX;

	private float prevTime;

	private float secondCounter;

	private int currentIteration;

	private Texture2D fxTexture0 = null;

	private Mesh mesh;

	private int[] fVert;

	private int currentVert;

	private Color[] cols;

	private Vector3[] norms;

	private int skipFrame;

	[SerializeField]
	protected int vertexBuffer = 512;

	public float localWindStrength;

	private bool fxReady;

	public override void Module_Start(XFur_System owner)
	{
		systemOwner = owner;
		if (!fxTexture0)
		{
			fxTexture0 = systemOwner.XFur_CreateVertexData("FUR_VERTICES");
			fxTexture0.filterMode = FilterMode.Point;
			fxTexture0.wrapMode = TextureWrapMode.Clamp;
			cols = new Color[fxTexture0.width * fxTexture0.height];
			mesh = new Mesh();
			if ((bool)systemOwner.GetComponent<SkinnedMeshRenderer>())
			{
				systemOwner.GetComponent<SkinnedMeshRenderer>().BakeMesh(mesh);
			}
			norms = (systemOwner.GetComponent<SkinnedMeshRenderer>() ? mesh.normals : systemOwner.Mesh.normals);
			if (systemOwner.manualMeshIndex < 0)
			{
				fVert = systemOwner.database.meshData[systemOwner.database.XFur_ContainsMeshData(systemOwner.OriginalMesh)].furVertices;
			}
			else
			{
				fVert = systemOwner.database.meshData[systemOwner.database.XFur_ContainsMeshData(systemOwner.manualMeshIndex)].furVertices;
			}
		}
		timerFX = Time.timeSinceLevelLoad;
		systemOwner.XFur_UpdateFurMaterials();
	}

	public override void Module_Execute()
	{
		int num = vertexBuffer;
		if (base.State == XFurModuleState.Enabled && currentIteration < maxIterations && prevTime + 1f / (float)maxIterations * (float)currentIteration + Time.deltaTime * (float)UnityEngine.Random.Range(0, 16) < Time.timeSinceLevelLoad)
		{
			if (currentVert == 0)
			{
				if ((systemOwner.lodModule.XFur_LODLevel > 0 || systemOwner.lodModule.State != XFurModuleState.Enabled) && (bool)systemOwner.GetComponent<SkinnedMeshRenderer>() && forceUpdateNormals)
				{
					systemOwner.GetComponent<SkinnedMeshRenderer>().BakeMesh(mesh);
					norms = (systemOwner.GetComponent<SkinnedMeshRenderer>() ? mesh.normals : systemOwner.Mesh.normals);
				}
				if (systemOwner.lodModule.State == XFurModuleState.Enabled && systemOwner.lodModule.XFur_LODLevel == 0)
				{
					num = vertexBuffer / 4;
				}
			}
			if (base.State == XFurModuleState.Enabled)
			{
				Vector3 zero = Vector3.zero;
				float num2 = 0f;
				snowSettings.direction = systemOwner.transform.root.InverseTransformDirection(XFur_WeatherSystem.snowDirection);
				waterSettings.direction = systemOwner.transform.root.InverseTransformDirection(XFur_WeatherSystem.rainDirection);
				Vector3 direction = snowSettings.direction;
				Vector3 direction2 = waterSettings.direction;
				float num3 = timerFX - prevTime;
				for (int i = currentVert; i < currentVert + num; i++)
				{
					if (i < fVert.Length)
					{
						zero = (autoFixMeshTransform ? systemOwner.transform.TransformDirection(norms[fVert[i]]) : norms[fVert[i]]);
						if (bloodSettings.fxMode == 0)
						{
							cols[i].r = 0f;
						}
						cols[i].r -= ((!(cols[i].r > 0f)) ? 0f : (bloodSettings.vanishOverTime ? (num3 / bloodSettings.vanishingTime) : 0f));
						num2 = direction.x * zero.x + direction.y * zero.y + direction.z * zero.z;
						if (snowSettings.fxMode != 0 && snowSettings.fxMode != 3)
						{
							cols[i].g += ((!(cols[i].g < 1f)) ? 0f : ((num2 < 0f - snowSettings.normalFalloff) ? (num3 * XFur_WeatherSystem.snowStrength) : 0f));
						}
						else if (snowSettings.fxMode == 0)
						{
							cols[i].g = 0f;
						}
						cols[i].g -= ((!(cols[i].g > 0f)) ? 0f : (snowSettings.vanishOverTime ? (num3 / snowSettings.vanishingTime) : 0f));
						num2 = direction2.x * zero.x + direction2.y * zero.y + direction2.z * zero.z;
						if (waterSettings.fxMode != 0 && waterSettings.fxMode != 3)
						{
							cols[i].b += ((!(cols[i].b < 1f)) ? 0f : ((num2 < 0f - waterSettings.normalFalloff) ? (num3 * XFur_WeatherSystem.rainStrength * 0.5f) : 0f));
						}
						else if (waterSettings.fxMode == 0)
						{
							cols[i].b = 0f;
						}
						cols[i].b -= ((!(cols[i].b > 0f)) ? 0f : (waterSettings.vanishOverTime ? (num3 / waterSettings.vanishingTime) : 0f));
					}
				}
				currentVert += num;
				if (currentVert >= fVert.Length)
				{
					fxTexture0.SetPixels(cols);
					fxTexture0.Apply();
					fxReady = true;
					prevTime = timerFX;
					currentIteration++;
					timerFX = Time.timeSinceLevelLoad;
					currentVert = 0;
				}
			}
		}
		if (Time.timeSinceLevelLoad > secondCounter)
		{
			secondCounter = Time.timeSinceLevelLoad + 1f;
			currentIteration = 0;
		}
	}

	public override void Module_UpdateFurData(ref MaterialPropertyBlock m)
	{
		m.SetFloat("_LocalWindStrength", (base.State == XFurModuleState.Enabled) ? localWindStrength : 0f);
		m.SetFloat("_FXTexSize", (base.State == XFurModuleState.Enabled && fxTexture0 != null) ? fxTexture0.width : 64);
		m.SetTexture("_FurFXMap", (base.State == XFurModuleState.Enabled && fxReady) ? fxTexture0 : Texture2D.blackTexture);
		m.SetFloat("_FX0Penetration", (base.State == XFurModuleState.Enabled) ? bloodSettings.furPenetration : 0f);
		m.SetColor("_FXColor0", (base.State == XFurModuleState.Enabled) ? bloodSettings.fxColor : Color.black);
		m.SetColor("_FXSpecSmooth0", (base.State == XFurModuleState.Enabled) ? bloodSettings.fxSpecSmooth : Color.black);
		m.SetFloat("_FX1Penetration", (base.State == XFurModuleState.Enabled) ? snowSettings.furPenetration : 0f);
		m.SetColor("_FXColor1", (base.State == XFurModuleState.Enabled) ? snowSettings.fxColor : Color.black);
		m.SetColor("_FXSpecSmooth1", (base.State == XFurModuleState.Enabled) ? snowSettings.fxSpecSmooth : Color.black);
		m.SetFloat("_FX2Penetration", (base.State == XFurModuleState.Enabled) ? waterSettings.furPenetration : 0f);
		m.SetColor("_FXColor2", (base.State == XFurModuleState.Enabled) ? waterSettings.fxColor : Color.black);
		m.SetColor("_FXSpecSmooth2", (base.State == XFurModuleState.Enabled) ? waterSettings.fxSpecSmooth : Color.black);
	}

	public override void Module_InstancedFurData(Material mat)
	{
		mat.SetFloat("_LocalWindStrength", (base.State == XFurModuleState.Enabled) ? localWindStrength : 0f);
		mat.SetFloat("_FXTexSize", (base.State == XFurModuleState.Enabled && fxTexture0 != null) ? fxTexture0.width : 64);
		mat.SetTexture("_FurFXMap", (base.State == XFurModuleState.Enabled && fxTexture0 != null) ? fxTexture0 : Texture2D.blackTexture);
		mat.SetFloat("_FX0Penetration", (base.State == XFurModuleState.Enabled) ? bloodSettings.furPenetration : 0f);
		mat.SetColor("_FXColor0", (base.State == XFurModuleState.Enabled) ? bloodSettings.fxColor : Color.black);
		mat.SetColor("_FXSpecSmooth0", (base.State == XFurModuleState.Enabled) ? bloodSettings.fxSpecSmooth : Color.black);
		mat.SetFloat("_FX1Penetration", (base.State == XFurModuleState.Enabled) ? snowSettings.furPenetration : 0f);
		mat.SetColor("_FXColor1", (base.State == XFurModuleState.Enabled) ? snowSettings.fxColor : Color.black);
		mat.SetColor("_FXSpecSmooth1", (base.State == XFurModuleState.Enabled) ? snowSettings.fxSpecSmooth : Color.black);
	}

	public override void Module_End()
	{
		if (!Application.isPlaying)
		{
		}
	}

	public void ApplyEffect(int effectIndex, int[] vertexIndices, float intensity = 1f)
	{
		switch (effectIndex)
		{
		case 0:
			if (bloodSettings.fxMode != 0 && bloodSettings.fxMode != 1)
			{
				for (int k = 0; k < vertexIndices.Length; k++)
				{
					cols[vertexIndices[k]].r = intensity;
				}
			}
			break;
		case 1:
			if (snowSettings.fxMode != 0 && bloodSettings.fxMode != 1)
			{
				for (int l = 0; l < vertexIndices.Length; l++)
				{
					cols[vertexIndices[l]].g = intensity;
				}
			}
			break;
		case 2:
			if (waterSettings.fxMode != 0 && bloodSettings.fxMode != 1)
			{
				for (int j = 0; j < vertexIndices.Length; j++)
				{
					cols[vertexIndices[j]].b = intensity;
				}
			}
			break;
		case 3:
			if (customFX0Settings.fxMode != 0 && bloodSettings.fxMode != 1)
			{
				for (int i = 0; i < vertexIndices.Length; i++)
				{
					cols[vertexIndices[i]].a = intensity;
				}
			}
			break;
		}
	}
}
