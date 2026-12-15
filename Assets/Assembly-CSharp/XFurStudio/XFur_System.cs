using System.Collections.Generic;
using SystemConfig;
using UnityEngine;

namespace XFurStudio;

[ExecuteAlways]
public class XFur_System : MonoBehaviour
{
	public static Dictionary<Material, Material[]> materialReferences;

	public Dictionary<Material, Material[]> runMaterialReferences;

	public XFur_FXModule fxModule = new XFur_FXModule();

	public XFur_LODModule lodModule = new XFur_LODModule();

	public XFur_PhysicsModule physicsModule = new XFur_PhysicsModule();

	public XFur_CoatingModule coatingModule = new XFur_CoatingModule();

	public XFur_SystemModule[] customModules;

	public Renderer skinRenderer;

	public XFur_DatabaseModule database;

	public bool srpMode;

	public bool instancedMode;

	public int manualMeshIndex = -1;

	public Renderer rend;

	public XFur_MaterialProperties[] materialProfiles = new XFur_MaterialProperties[0];

	[SerializeField]
	protected Mesh originalMesh;

	public int materialProfileIndex;

	public bool updateDynamically = true;

	public Texture2D bumpEmpty;

	private Material[] sharedMats;

	private float timerStep;

	private Texture2D normalTexture;

	private string internalVersion = "1.5";

	private bool generateLayers;

	private int layersSoFar;

	public bool forceUpdate { get; set; }

	public string Version => internalVersion;

	public Mesh Mesh
	{
		get
		{
			if ((bool)GetComponent<MeshFilter>())
			{
				return GetComponent<MeshFilter>().sharedMesh;
			}
			return GetComponent<SkinnedMeshRenderer>().sharedMesh;
		}
	}

	public Mesh OriginalMesh => originalMesh;

	public Texture2D NormalTexture => normalTexture;

	public string[] FurMatNames
	{
		get
		{
			List<string> list = new List<string>();
			for (int i = 0; i < sharedMats.Length; i++)
			{
				list.Add(i + ". " + materialProfiles[i].originalMat.name);
			}
			return list.ToArray();
		}
	}

	public GUIContent[] FurMatGUIS
	{
		get
		{
			List<GUIContent> list = new List<GUIContent>();
			for (int i = 0; i < sharedMats.Length; i++)
			{
				if (materialProfiles.Length > i && (bool)materialProfiles[i].originalMat)
				{
					list.Add(new GUIContent(i + ". " + materialProfiles[i].originalMat.name));
				}
			}
			return list.ToArray();
		}
	}

	public int FurMaterials
	{
		get
		{
			int num = 0;
			for (int i = 0; i < materialProfiles.Length; i++)
			{
				if (materialProfiles[i].originalMat.shader.name.Contains("XFur") && !materialProfiles[i].originalMat.shader.name.Contains("Legacy"))
				{
					num++;
				}
			}
			return num;
		}
	}

	public XFur_MaterialProperties[] FurProfiles => materialProfiles;

	private void OnEnable()
	{
		rend = GetComponent<Renderer>();
	}

	private void Awake()
	{
		if (Application.isPlaying)
		{
			XFurQualitySwitch component = GetComponent<XFurQualitySwitch>();
			if (component == null)
			{
				base.gameObject.AddComponent<XFurQualitySwitch>();
			}
		}
	}

	private void Start()
	{
		XFur_Start();
		sharedMats = GetComponent<Renderer>().sharedMaterials;
		rend = GetComponent<Renderer>();
		for (int i = 0; i < materialProfiles.Length; i++)
		{
			materialProfiles[i].enableFullShadows = false;
			materialProfiles[i].buffShadowLayers = -32f;
		}
	}

	public void XFur_Start()
	{
		rend = GetComponent<Renderer>();
		sharedMats = GetComponent<Renderer>().sharedMaterials;
		if (materialProfiles.Length != sharedMats.Length)
		{
			materialProfiles = new XFur_MaterialProperties[sharedMats.Length];
			for (int i = 0; i < materialProfiles.Length; i++)
			{
				materialProfiles[i] = new XFur_MaterialProperties();
				materialProfiles[i].originalMat = sharedMats[i];
				materialProfiles[i].SynchToOriginalMat();
				materialProfiles[i].furmatIndex = i;
			}
		}
		XFur_MaterialProperties[] array = materialProfiles;
		foreach (XFur_MaterialProperties xFur_MaterialProperties in array)
		{
			if (xFur_MaterialProperties.furmatType == 2)
			{
				UpdateSharedData(xFur_MaterialProperties);
			}
		}
		if (((bool)GetComponent<MeshFilter>() && (bool)GetComponent<MeshFilter>().sharedMesh && !GetComponent<MeshFilter>().sharedMesh.name.Contains("_XFMSH_PATCHED")) || ((bool)GetComponent<SkinnedMeshRenderer>() && (bool)GetComponent<SkinnedMeshRenderer>().sharedMesh && !GetComponent<SkinnedMeshRenderer>().sharedMesh.name.Contains("_XFMSH_PATCHED")))
		{
			XFur_UpdateMeshData();
		}
		if ((bool)GetComponent<MeshFilter>() && !GetComponent<MeshFilter>().sharedMesh)
		{
			GetComponent<MeshFilter>().sharedMesh = originalMesh;
		}
		if ((bool)GetComponent<SkinnedMeshRenderer>() && !GetComponent<SkinnedMeshRenderer>().sharedMesh)
		{
			GetComponent<SkinnedMeshRenderer>().sharedMesh = originalMesh;
		}
		if (coatingModule != null)
		{
			coatingModule.Module_Start(this);
		}
		if (lodModule != null)
		{
			lodModule.Module_Start(this);
		}
		if (physicsModule != null)
		{
			physicsModule.Module_Start(this);
		}
		if (fxModule != null)
		{
			fxModule.Module_Start(this);
		}
		ApplyFurProperties();
	}

	public void XFur_UpdateFurMaterials()
	{
		ApplyFurProperties();
	}

	public void ApplyFurProperties(int profileIndex = -1)
	{
		if (!database)
		{
			return;
		}
		if (bumpEmpty == null)
		{
			bumpEmpty = database.bumpEmpty;
		}
		if ((!rend || !rend.isVisible) && timerStep > 0f)
		{
			return;
		}
		if (profileIndex == -1)
		{
			XFur_MaterialProperties[] array = materialProfiles;
			foreach (XFur_MaterialProperties xFur_MaterialProperties in array)
			{
				if (xFur_MaterialProperties.furmatType == 2)
				{
					SynchFurProperties(xFur_MaterialProperties);
				}
			}
		}
		else if (materialProfiles[profileIndex].furmatType == 2 && profileIndex < materialProfiles.Length)
		{
			SynchFurProperties(materialProfiles[profileIndex]);
		}
	}

	private void LateUpdate()
	{
		for (int i = 0; i < materialProfiles.Length; i++)
		{
			if (materialProfiles[i].furmatType == 2 && materialProfiles[i].furmatShadowsMode != 0 && materialProfiles[i].buffShadowLayers != materialProfiles[i].fullShadowLayers)
			{
				materialProfiles[i].enableFullShadows = false;
				materialProfiles[i].buffShadowLayers = materialProfiles[i].fullShadowLayers;
				GenerateSubrenders(materialProfiles[i]);
				ApplyFurProperties();
			}
			if (materialProfiles[i].furmatType != 2 || materialProfiles[i].furmatShadowsMode == 0 || materialProfiles[i].enableFullShadows)
			{
				continue;
			}
			if (materialProfiles[i].furmatShadowsMode != 0 && ((float)materialProfiles[i].subRenders.Length != materialProfiles[i].fullShadowLayers || materialProfiles[i].subRenders[0] == null))
			{
				GenerateSubrenders(materialProfiles[i]);
				ApplyFurProperties();
			}
			materialProfiles[i].originalSynch = false;
			Renderer[] subRenders = materialProfiles[i].subRenders;
			foreach (Renderer renderer in subRenders)
			{
				if (renderer != null)
				{
					renderer.gameObject.hideFlags = HideFlags.HideAndDontSave;
					if (renderer.GetComponent<Renderer>().sharedMaterials.Length > 1)
					{
						Material[] sharedMaterials = new Material[1] { renderer.GetComponent<Renderer>().sharedMaterial };
						renderer.GetComponent<Renderer>().sharedMaterials = sharedMaterials;
					}
					renderer.gameObject.SetActive(materialProfiles[i].furmatShadowsMode == 1);
					if ((bool)renderer.GetComponent<MeshFilter>())
					{
						renderer.transform.parent = base.transform;
					}
				}
			}
			materialProfiles[i].enableFullShadows = true;
		}
		if (updateDynamically && ((Time.timeSinceLevelLoad > timerStep && physicsModule.State != XFurModuleState.Enabled && !instancedMode && (lodModule.State == XFurModuleState.Disabled || lodModule.XFur_LODLevel > 0 || timerStep == 0f)) || forceUpdate))
		{
			ApplyFurProperties();
			timerStep = Time.timeSinceLevelLoad + Random.Range(0.15f, 0.75f);
			forceUpdate = false;
		}
		if (Application.isPlaying)
		{
			lodModule.Module_Execute();
			if (lodModule.State == XFurModuleState.Disabled || lodModule.XFur_LODLevel > 1)
			{
				physicsModule.Module_Execute();
			}
			if (lodModule.State == XFurModuleState.Disabled || lodModule.XFur_LODLevel > 0)
			{
				coatingModule.Module_Execute();
				fxModule.Module_Execute();
			}
		}
	}

	private void OnDisable()
	{
		if ((bool)GetComponent<MeshFilter>())
		{
			GetComponent<MeshFilter>().sharedMesh = originalMesh;
		}
		if ((bool)GetComponent<SkinnedMeshRenderer>())
		{
			GetComponent<SkinnedMeshRenderer>().sharedMesh = originalMesh;
		}
		if ((!Application.isPlaying || Object.FindObjectsOfType<XFur_System>().Length == 0) && materialReferences != null && materialReferences.Count > 0)
		{
			for (int i = 0; i < materialProfiles.Length; i++)
			{
				if (!materialProfiles[i].originalMat || !materialReferences.ContainsKey(materialProfiles[i].originalMat))
				{
					continue;
				}
				for (int j = 0; j < materialReferences[materialProfiles[i].originalMat].Length; j++)
				{
					if ((bool)materialReferences[materialProfiles[i].originalMat][j])
					{
						Object.DestroyImmediate(materialReferences[materialProfiles[i].originalMat][j]);
					}
				}
				materialReferences[materialProfiles[i].originalMat] = null;
			}
			materialReferences.Clear();
		}
		if (Application.isPlaying && instancedMode)
		{
			for (int k = 0; k < materialProfiles.Length; k++)
			{
				if (runMaterialReferences != null && runMaterialReferences[materialProfiles[k].originalMat] != null)
				{
					for (int l = 0; l < runMaterialReferences[materialProfiles[k].originalMat].Length; l++)
					{
						Object.DestroyImmediate(runMaterialReferences[materialProfiles[k].originalMat][l]);
					}
				}
				runMaterialReferences[materialProfiles[k].originalMat] = null;
			}
			runMaterialReferences.Clear();
		}
		sharedMats = rend.sharedMaterials;
		XFur_MaterialProperties[] array = materialProfiles;
		foreach (XFur_MaterialProperties xFur_MaterialProperties in array)
		{
			if ((bool)xFur_MaterialProperties.originalMat)
			{
				if (xFur_MaterialProperties.furmatType == 2)
				{
					sharedMats[xFur_MaterialProperties.furmatIndex] = xFur_MaterialProperties.originalMat;
				}
				rend.sharedMaterials = sharedMats;
			}
			Renderer[] subRenders = xFur_MaterialProperties.subRenders;
			foreach (Renderer renderer in subRenders)
			{
				if (renderer != null)
				{
					Object.DestroyImmediate(renderer.gameObject);
				}
			}
		}
		if (coatingModule != null)
		{
			coatingModule.Module_End();
		}
		if (lodModule != null)
		{
			lodModule.Module_End();
		}
		if (physicsModule != null)
		{
			physicsModule.Module_End();
		}
		if (fxModule != null)
		{
			fxModule.Module_End();
		}
	}

	public void XFur_LoadFurProfile(XFur_CoatingProfile profile, int materialIndex)
	{
		LoadXFurProfileAsset(profile, materialIndex);
	}

	public void LoadXFurProfileAsset(XFur_CoatingProfile profile, int materialIndex)
	{
		CopyFurProperties(profile.profile, ref materialProfiles[materialIndex]);
		ApplyFurProperties();
	}

	public void CopyFurProperties(XFur_MaterialProperties src, ref XFur_MaterialProperties dest)
	{
		dest.furmatAnisoOffset = src.furmatAnisoOffset;
		dest.furmatBaseColor = src.furmatBaseColor;
		dest.furmatBaseTex = src.furmatBaseTex;
		dest.furmatCollision = src.furmatCollision;
		dest.furmatData0 = src.furmatData0;
		dest.furmatData1 = src.furmatData1;
		dest.furmatFurColorA = src.furmatFurColorA;
		dest.furmatFurColorB = src.furmatFurColorB;
		dest.furmatFurColorMap = src.furmatFurColorMap;
		dest.furmatFurCutoff = src.furmatFurCutoff;
		dest.furmatFurLength = src.furmatFurLength;
		dest.furmatFurNoiseMap = src.furmatFurNoiseMap;
		dest.furmatFurOcclusion = src.furmatFurOcclusion;
		dest.furmatFurRim = src.furmatFurRim;
		dest.furmatFurRimPower = src.furmatFurRimPower;
		dest.furmatFurSmoothness = src.furmatFurSmoothness;
		dest.furmatFurSpecular = src.furmatFurSpecular;
		dest.furmatFurThickness = src.furmatFurThickness;
		dest.furmatFurUV1 = src.furmatFurUV1;
		dest.furmatFurUV2 = src.furmatFurUV2;
		dest.furmatGlossSpecular = src.furmatGlossSpecular;
		dest.furmatNormalmap = src.furmatNormalmap;
		dest.furmatOcclusion = src.furmatOcclusion;
		dest.furmatSmoothness = src.furmatSmoothness;
		dest.furmatSpecular = src.furmatSpecular;
		dest.furmatUV1 = src.furmatUV1;
		dest.furmatPowerUpIntensity = src.furmatPowerUpIntensity;
	}

	public void AutoUpgradeMaterial(XFur_MaterialProperties mat)
	{
		if (mat.furmatType == 1)
		{
			Material originalMat = mat.originalMat;
			Material material = new Material(database.highQualityShaders[database.highQualityShaders.Length - 1]);
			material.SetTexture("_BaseTex", originalMat.GetTexture("_MainTex"));
			material.SetTexture("_FurColorMap", originalMat.GetTexture("_FurColorMap"));
			material.SetTexture("_Normalmap", originalMat.GetTexture("_BumpMap"));
			material.SetTexture("_GlossSpecular", originalMat.GetTexture("_GlossMap"));
			material.SetTexture("_FurNoiseMap", originalMat.GetTexture("_FurMap"));
			material.SetTexture("_FurData0", originalMat.GetTexture("_FurData"));
			material.SetTexture("_FurData1", originalMat.GetTexture("_FurDirMap"));
			material.SetColor("_BaseColor", originalMat.GetColor("_Color"));
			material.SetColor("_BaseSpecular", originalMat.GetColor("_SpecColor"));
			material.SetColor("_FurSpecular", originalMat.GetColor("_FurSpecular"));
			material.SetColor("_RimColor", originalMat.GetColor("_FurRimColor"));
			material.SetColor("_FurColorA", originalMat.GetColor("_FurColor") * 0.5f);
			material.SetColor("_FurColorB", originalMat.GetColor("_FurColor"));
			material.SetFloat("_BaseSmoothness", originalMat.GetFloat("_Glossiness"));
			material.SetFloat("_FurSmoothness", originalMat.GetFloat("_FurGloss") * 0.5f);
			material.SetFloat("_FurLength", originalMat.GetFloat("_FurLength"));
			material.SetFloat("_FurThin", originalMat.GetFloat("_FurFade") * 0.6f);
			material.SetFloat("_FurCutoff", originalMat.GetFloat("_Cutoff"));
			material.SetFloat("_FurRimStrength", originalMat.GetFloat("_FurRim") * 0.125f);
			material.SetFloat("_FurOcclusion", originalMat.GetFloat("_FurOcclusion"));
			material.SetFloat("_LocalWindStrength", originalMat.GetFloat("_LocalWindSpeed"));
			material.SetFloat("_FurDirection", originalMat.GetFloat("_FurDirection"));
			material.SetFloat("_UV1Scale1", originalMat.GetTextureScale("_FurMap").x);
			material.SetFloat("_UV1Scale2", originalMat.GetTextureScale("_FurMap").x);
			material.SetFloat("_TriplanarScale", originalMat.HasProperty("_FurTiling") ? originalMat.GetFloat("_FurTiling") : 2f);
			if (originalMat.shader.name.Contains("Aniso"))
			{
				material.EnableKeyword("ANISOTROPIC_ON");
			}
			else
			{
				material.DisableKeyword("ANISOTROPIC_ON");
			}
			material.SetFloat("_TriplanarMode", originalMat.shader.name.Contains("Triplanar") ? 1 : 0);
			originalMat.shader = material.shader;
			originalMat.shaderKeywords = material.shaderKeywords;
			originalMat.CopyPropertiesFromMaterial(material);
			Object.DestroyImmediate(material);
			mat.furmatType = 2;
			mat.furmatSamples = 2;
		}
	}

	public void UpdateSharedData(XFur_MaterialProperties mat)
	{
		if (mat.furmatType != 2)
		{
			return;
		}
		if (materialReferences == null)
		{
			materialReferences = new Dictionary<Material, Material[]>();
		}
		if (runMaterialReferences == null)
		{
			runMaterialReferences = new Dictionary<Material, Material[]>();
		}
		if (!database || !mat.originalMat || !mat.originalMat.shader.name.Contains("XFur") || mat.originalMat.shader.name.Contains("Legacy") || mat.originalMat.name.Contains("_LODInstance_"))
		{
			return;
		}
		if (!Application.isPlaying || !instancedMode)
		{
			if (materialReferences.ContainsKey(mat.originalMat) && materialReferences[mat.originalMat] != null && materialReferences[mat.originalMat].Length == database.highQualityShaders.Length + database.lowQualityShaders.Length + 2 && !(materialReferences[mat.originalMat][0] == null))
			{
				return;
			}
			if (!materialReferences.ContainsKey(mat.originalMat))
			{
				Material[] array = new Material[database.highQualityShaders.Length + database.lowQualityShaders.Length + 2];
				for (int i = 0; i < database.highQualityShaders.Length; i++)
				{
					array[i] = new Material(database.highQualityShaders[i]);
					array[i].CopyPropertiesFromMaterial(mat.originalMat);
					array[i].name = mat.originalMat.name + "_" + database.highQualityShaders[i].name.Split("/"[0])[database.highQualityShaders[i].name.Split("/"[0]).Length - 1];
				}
				for (int j = 0; j < database.lowQualityShaders.Length; j++)
				{
					array[j + database.highQualityShaders.Length] = new Material(database.lowQualityShaders[j]);
					array[j + database.highQualityShaders.Length].CopyPropertiesFromMaterial(mat.originalMat);
					array[j + database.highQualityShaders.Length].name = mat.originalMat.name + "_" + database.lowQualityShaders[j].name.Split("/"[0])[database.lowQualityShaders[j].name.Split("/"[0]).Length - 1];
				}
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length] = new Material(database.DynamicShellSkin);
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length].CopyPropertiesFromMaterial(mat.originalMat);
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length].name = mat.originalMat.name + "_XFurBasePass";
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1] = new Material(database.DynamicShellShader);
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1].CopyPropertiesFromMaterial(mat.originalMat);
				array[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1].name = mat.originalMat.name + "_XFurDynPass";
				materialReferences.Add(mat.originalMat, array);
				return;
			}
			Material[] array2 = new Material[database.highQualityShaders.Length + database.lowQualityShaders.Length + 2];
			for (int k = 0; k < database.highQualityShaders.Length; k++)
			{
				if (materialReferences[mat.originalMat] != null)
				{
					for (int l = 0; l < materialReferences[mat.originalMat].Length; l++)
					{
						if (materialReferences[mat.originalMat][l] != null && materialReferences[mat.originalMat][l].shader == database.highQualityShaders[k])
						{
							array2[k] = materialReferences[mat.originalMat][l];
						}
					}
				}
				if (!array2[k])
				{
					array2[k] = new Material(database.highQualityShaders[k]);
					array2[k].CopyPropertiesFromMaterial(mat.originalMat);
					array2[k].name = mat.originalMat.name + "_" + database.highQualityShaders[k].name.Split("/"[0])[database.highQualityShaders[k].name.Split("/"[0]).Length - 1];
				}
			}
			for (int m = 0; m < database.lowQualityShaders.Length; m++)
			{
				if (materialReferences[mat.originalMat] != null)
				{
					for (int n = 0; n < materialReferences[mat.originalMat].Length; n++)
					{
						if (materialReferences[mat.originalMat][n] != null && materialReferences[mat.originalMat][n].shader == database.lowQualityShaders[m])
						{
							array2[m + database.highQualityShaders.Length] = materialReferences[mat.originalMat][n];
						}
					}
				}
				if (!array2[m + database.highQualityShaders.Length])
				{
					array2[m + database.highQualityShaders.Length] = new Material(database.lowQualityShaders[m]);
					array2[m + database.highQualityShaders.Length].CopyPropertiesFromMaterial(mat.originalMat);
					array2[m + database.highQualityShaders.Length].name = mat.originalMat.name + "_" + database.lowQualityShaders[m].name.Split("/"[0])[database.lowQualityShaders[m].name.Split("/"[0]).Length - 1];
				}
			}
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length] = new Material(database.DynamicShellSkin);
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length].CopyPropertiesFromMaterial(mat.originalMat);
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length].name = mat.originalMat.name + "_XFurBasePass";
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1] = new Material(database.DynamicShellShader);
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1].CopyPropertiesFromMaterial(mat.originalMat);
			array2[database.highQualityShaders.Length + database.lowQualityShaders.Length + 1].name = mat.originalMat.name + "_XFurDynPass";
			List<Material> list = new List<Material>(array2);
			if (materialReferences[mat.originalMat] != null)
			{
				for (int num = 0; num < materialReferences[mat.originalMat].Length; num++)
				{
					if (materialReferences[mat.originalMat][num] != null && !list.Contains(materialReferences[mat.originalMat][num]))
					{
						Object.DestroyImmediate(materialReferences[mat.originalMat][num]);
					}
				}
			}
			materialReferences[mat.originalMat] = array2;
		}
		else
		{
			if (runMaterialReferences.ContainsKey(mat.originalMat) && runMaterialReferences[mat.originalMat] != null && runMaterialReferences[mat.originalMat].Length == database.highQualityShaders.Length + database.lowQualityShaders.Length && !(runMaterialReferences[mat.originalMat][0] == null))
			{
				return;
			}
			if (!runMaterialReferences.ContainsKey(mat.originalMat))
			{
				Material[] array3 = new Material[database.highQualityShaders.Length + database.lowQualityShaders.Length];
				for (int num2 = 0; num2 < database.highQualityShaders.Length; num2++)
				{
					array3[num2] = new Material(database.highQualityShaders[num2]);
					array3[num2].name = mat.originalMat.name + "_INSTANCED_" + database.highQualityShaders[num2].name.Split("/"[0])[database.highQualityShaders[num2].name.Split("/"[0]).Length - 1];
				}
				for (int num3 = 0; num3 < database.lowQualityShaders.Length; num3++)
				{
					array3[num3 + database.highQualityShaders.Length] = new Material(database.lowQualityShaders[num3]);
					array3[num3 + database.highQualityShaders.Length].name = mat.originalMat.name + "_INSTANCED_" + database.lowQualityShaders[num3].name.Split("/"[0])[database.lowQualityShaders[num3].name.Split("/"[0]).Length - 1];
				}
				runMaterialReferences.Add(mat.originalMat, array3);
				return;
			}
			Material[] array4 = new Material[database.highQualityShaders.Length + database.lowQualityShaders.Length];
			for (int num4 = 0; num4 < database.highQualityShaders.Length; num4++)
			{
				if (runMaterialReferences[mat.originalMat] != null)
				{
					for (int num5 = 0; num5 < runMaterialReferences[mat.originalMat].Length; num5++)
					{
						if (runMaterialReferences[mat.originalMat][num5] != null && runMaterialReferences[mat.originalMat][num5].shader == database.highQualityShaders[num4])
						{
							array4[num4] = runMaterialReferences[mat.originalMat][num5];
						}
					}
				}
				if (!array4[num4])
				{
					array4[num4] = new Material(database.highQualityShaders[num4]);
					array4[num4].name = mat.originalMat.name + "_INSTANCED_" + database.highQualityShaders[num4].name.Split("/"[0])[database.highQualityShaders[num4].name.Split("/"[0]).Length - 1];
				}
			}
			for (int num6 = 0; num6 < database.lowQualityShaders.Length; num6++)
			{
				if (runMaterialReferences[mat.originalMat] != null)
				{
					for (int num7 = 0; num7 < runMaterialReferences[mat.originalMat].Length; num7++)
					{
						if (runMaterialReferences[mat.originalMat][num7] != null && runMaterialReferences[mat.originalMat][num7].shader == database.lowQualityShaders[num6])
						{
							array4[num6 + database.highQualityShaders.Length] = runMaterialReferences[mat.originalMat][num7];
						}
					}
				}
				if (!array4[num6 + database.highQualityShaders.Length])
				{
					array4[num6 + database.highQualityShaders.Length] = new Material(database.lowQualityShaders[num6]);
					array4[num6 + database.highQualityShaders.Length].name = mat.originalMat.name + "_INSTANCED_" + database.lowQualityShaders[num6].name.Split("/"[0])[database.lowQualityShaders[num6].name.Split("/"[0]).Length - 1];
				}
			}
			List<Material> list2 = new List<Material>(array4);
			if (runMaterialReferences[mat.originalMat] != null)
			{
				for (int num8 = 0; num8 < runMaterialReferences[mat.originalMat].Length; num8++)
				{
					if (runMaterialReferences[mat.originalMat][num8] != null && !list2.Contains(runMaterialReferences[mat.originalMat][num8]))
					{
						Object.DestroyImmediate(runMaterialReferences[mat.originalMat][num8]);
					}
				}
			}
			runMaterialReferences[mat.originalMat] = array4;
		}
	}

	private void OnWillRenderObject()
	{
		if (!Application.isPlaying)
		{
			if (((bool)GetComponent<MeshFilter>() && (bool)GetComponent<MeshFilter>().sharedMesh && !GetComponent<MeshFilter>().sharedMesh.name.Contains("_XFMSH_PATCHED")) || ((bool)GetComponent<SkinnedMeshRenderer>() && (bool)GetComponent<SkinnedMeshRenderer>().sharedMesh && !GetComponent<SkinnedMeshRenderer>().sharedMesh.name.Contains("_XFMSH_PATCHED")))
			{
				XFur_UpdateMeshData();
			}
			physicsModule.Module_OnRender();
		}
		XFur_MaterialProperties[] array = materialProfiles;
		foreach (XFur_MaterialProperties xFur_MaterialProperties in array)
		{
			if (!Application.isPlaying)
			{
				if (xFur_MaterialProperties.furmatType == 2)
				{
					SynchFurProperties(xFur_MaterialProperties);
				}
				if (!xFur_MaterialProperties.originalSynch && xFur_MaterialProperties.furmatType == 2)
				{
					if (materialReferences.ContainsKey(xFur_MaterialProperties.originalMat))
					{
						Material[] array2 = materialReferences[xFur_MaterialProperties.originalMat];
						foreach (Material material in array2)
						{
							if (material == null)
							{
								UpdateSharedData(xFur_MaterialProperties);
								break;
							}
							material.CopyPropertiesFromMaterial(xFur_MaterialProperties.originalMat);
						}
					}
					xFur_MaterialProperties.originalSynch = true;
				}
			}
			if (xFur_MaterialProperties.originalSynch || Application.isPlaying || xFur_MaterialProperties.furmatType != 2)
			{
				continue;
			}
			if (materialReferences.ContainsKey(xFur_MaterialProperties.originalMat))
			{
				Material[] array3 = materialReferences[xFur_MaterialProperties.originalMat];
				foreach (Material material2 in array3)
				{
					material2.CopyPropertiesFromMaterial(xFur_MaterialProperties.originalMat);
				}
			}
			xFur_MaterialProperties.originalSynch = true;
		}
	}

	public void XFur_SwitchMaterialSamples(XFur_MaterialProperties mat)
	{
		if (mat.furmatType != 2)
		{
			return;
		}
		if (!Application.isPlaying || !instancedMode)
		{
			if (mat.furmatShadowsMode == 0 && materialReferences.ContainsKey(mat.originalMat))
			{
				if ((bool)database && materialReferences[mat.originalMat] != null)
				{
					if (mat.lowQualityLod && database.lowQualityShaders.Length > mat.furmatSamples)
					{
						sharedMats = rend.sharedMaterials;
						sharedMats[mat.furmatIndex] = materialReferences[mat.originalMat][mat.furmatSamples + database.highQualityShaders.Length];
						rend.sharedMaterials = sharedMats;
					}
					else if (database.highQualityShaders.Length > mat.furmatSamples)
					{
						sharedMats = rend.sharedMaterials;
						sharedMats[mat.furmatIndex] = materialReferences[mat.originalMat][mat.furmatSamples];
						rend.sharedMaterials = sharedMats;
					}
				}
			}
			else if (materialReferences.ContainsKey(mat.originalMat))
			{
				if (!database || materialReferences[mat.originalMat] == null || !database.DynamicShellSkin)
				{
					return;
				}
				sharedMats = rend.sharedMaterials;
				sharedMats[mat.furmatIndex] = materialReferences[mat.originalMat][database.highQualityShaders.Length + database.lowQualityShaders.Length];
				rend.sharedMaterials = sharedMats;
				Renderer[] subRenders = mat.subRenders;
				foreach (Renderer renderer in subRenders)
				{
					if (renderer != null)
					{
						renderer.sharedMaterial = materialReferences[mat.originalMat][database.highQualityShaders.Length + database.lowQualityShaders.Length + 1];
					}
				}
			}
			else
			{
				sharedMats = rend.sharedMaterials;
				if (mat.furmatType == 2)
				{
					sharedMats[mat.furmatIndex] = mat.originalMat;
				}
				rend.sharedMaterials = sharedMats;
			}
		}
		else if (mat.furmatShadowsMode == 0 && runMaterialReferences.ContainsKey(mat.originalMat))
		{
			if ((bool)database && runMaterialReferences[mat.originalMat] != null)
			{
				if (mat.lowQualityLod && database.lowQualityShaders.Length > mat.furmatSamples)
				{
					sharedMats = rend.sharedMaterials;
					sharedMats[mat.furmatIndex] = runMaterialReferences[mat.originalMat][mat.furmatSamples + database.highQualityShaders.Length];
					rend.sharedMaterials = sharedMats;
				}
				else if (database.highQualityShaders.Length > mat.furmatSamples)
				{
					sharedMats = rend.sharedMaterials;
					sharedMats[mat.furmatIndex] = runMaterialReferences[mat.originalMat][mat.furmatSamples];
					rend.sharedMaterials = sharedMats;
				}
			}
		}
		else if (runMaterialReferences.ContainsKey(mat.originalMat))
		{
			if ((bool)database && runMaterialReferences[mat.originalMat] != null && database.lowQualityShaders.Length > mat.furmatSamples)
			{
				sharedMats = rend.sharedMaterials;
				sharedMats[mat.furmatIndex] = runMaterialReferences[mat.originalMat][mat.furmatSamples + database.highQualityShaders.Length];
				rend.sharedMaterials = sharedMats;
			}
		}
		else
		{
			sharedMats = rend.sharedMaterials;
			if (mat.furmatType == 2)
			{
				sharedMats[mat.furmatIndex] = mat.originalMat;
			}
			rend.sharedMaterials = sharedMats;
		}
	}

	private void SynchFurProperties(XFur_MaterialProperties mat)
	{
		if (!database || mat.furmatIndex > sharedMats.Length)
		{
			return;
		}
		if (bumpEmpty == null)
		{
			bumpEmpty = database.bumpEmpty;
		}
		if (mat.furmatType != 2)
		{
			return;
		}
		if ((bool)mat.originalMat && !materialReferences.ContainsKey(mat.originalMat))
		{
			UpdateSharedData(mat);
		}
		XFur_SwitchMaterialSamples(mat);
		if (srpMode || mat.furmatIndex < 0 || !mat.originalMat)
		{
			return;
		}
		if (mat.furmatNormalmap == null)
		{
			mat.furmatNormalmap = bumpEmpty;
		}
		MaterialPropertyBlock m = new MaterialPropertyBlock();
		if (!Application.isPlaying || !instancedMode)
		{
			rend.GetPropertyBlock(m);
			int num = 0;
			m.SetFloat("_TriplanarMode", (num > 1) ? mat.originalMat.GetFloat("_TriplanarMode") : ((float)mat.furmatTriplanar));
			m.SetFloat("_SkinMode", (num > 1) ? mat.originalMat.GetFloat("_SkinMode") : ((float)mat.furmatRenderSkin));
			m.SetFloat("_UV2Grooming", (num > 1) ? mat.originalMat.GetFloat("_UV2Grooming") : ((float)mat.furmatForceUV2Grooming));
			m.SetFloat("_SelfCollision", (num > 1) ? mat.originalMat.GetFloat("_SelfCollision") : ((float)mat.furmatCollision));
			m.SetFloat("_TriplanarScale", (num > 1) ? mat.originalMat.GetFloat("_TriplanarScale") : mat.furmatTriplanarScale);
			if (mat.furmatReadBaseSkin > 0 && num < 2)
			{
				m.SetColor("_BaseColor", mat.furmatBaseColor);
				m.SetColor("_BaseSpecular", mat.furmatSpecular);
				m.SetTexture("_BaseTex", mat.furmatBaseTex ? mat.furmatBaseTex : Texture2D.whiteTexture);
				m.SetFloat("_HasGlossMap", mat.furmatGlossSpecular ? 1 : 0);
				m.SetTexture("_GlossSpecular", mat.furmatGlossSpecular ? mat.furmatGlossSpecular : Texture2D.blackTexture);
				m.SetFloat("_BaseSmoothness", mat.furmatSmoothness);
				m.SetTexture("_Normalmap", mat.furmatNormalmap ? mat.furmatNormalmap : (bumpEmpty ? bumpEmpty : Texture2D.blackTexture));
				m.SetTexture("_OcclusionMap", mat.furmatOcclusion ? mat.furmatOcclusion : Texture2D.whiteTexture);
			}
			else
			{
				m.SetColor("_BaseColor", mat.originalMat.GetColor("_BaseColor"));
				m.SetColor("_BaseSpecular", mat.originalMat.GetColor("_BaseSpecular"));
				m.SetTexture("_BaseTex", mat.originalMat.GetTexture("_BaseTex") ? mat.originalMat.GetTexture("_BaseTex") : Texture2D.whiteTexture);
				m.SetFloat("_HasGlossMap", mat.originalMat.GetTexture("_GlossSpecular") ? 1 : 0);
				m.SetTexture("_GlossSpecular", mat.originalMat.GetTexture("_GlossSpecular") ? mat.originalMat.GetTexture("_GlossSpecular") : Texture2D.blackTexture);
				m.SetFloat("_BaseSmoothness", mat.originalMat.GetFloat("_BaseSmoothness"));
				m.SetTexture("_Normalmap", mat.originalMat.GetTexture("_Normalmap") ? mat.originalMat.GetTexture("_Normalmap") : (bumpEmpty ? bumpEmpty : Texture2D.blackTexture));
				m.SetTexture("_OcclusionMap", mat.originalMat.GetTexture("_OcclusionMap") ? mat.originalMat.GetTexture("_OcclusionMap") : Texture2D.whiteTexture);
			}
			if (mat.furmatReadBaseFur > 0 && num < 2)
			{
				if (mat.furmatReadFurNoise > 0 && num < 2)
				{
					m.SetTexture("_FurNoiseMap", mat.furmatFurNoiseMap ? mat.furmatFurNoiseMap : Texture2D.whiteTexture);
				}
				else
				{
					m.SetTexture("_FurNoiseMap", mat.originalMat.GetTexture("_FurNoiseMap") ? mat.originalMat.GetTexture("_FurNoiseMap") : Texture2D.whiteTexture);
				}
				m.SetTexture("_FurColorMap", mat.furmatFurColorMap ? mat.furmatFurColorMap : Texture2D.whiteTexture);
				m.SetTexture("_FurData0", mat.furmatData0 ? mat.furmatData0 : Texture2D.whiteTexture);
				m.SetTexture("_FurData1", mat.furmatData1 ? mat.furmatData1 : Texture2D.whiteTexture);
				m.SetColor("_FurColorA", mat.furmatFurColorA);
				m.SetColor("_FurColorB", mat.furmatFurColorB);
				m.SetColor("_FurSpecular", mat.furmatFurSpecular);
				m.SetFloat("_FurSmoothness", mat.furmatFurSmoothness);
				m.SetFloat("_FurOcclusion", mat.furmatFurOcclusion);
				m.SetFloat("_FurLength", mat.furmatFurLength);
				m.SetFloat("_FurThin", mat.furmatFurThickness);
				m.SetFloat("_UV1Scale1", mat.furmatFurUV1);
				m.SetFloat("_UV1Scale2", mat.furmatFurUV2);
				m.SetColor("_RimColor", mat.furmatFurRim);
				m.SetFloat("_FurRimStrength", mat.furmatFurRimPower);
				m.SetVector("_FurDirection", mat.furmatDirection);
				m.SetFloat("_PowerUpIntensity", mat.furmatPowerUpIntensity);
			}
			else
			{
				m.SetTexture("_FurNoiseMap", mat.originalMat.GetTexture("_FurNoiseMap") ? mat.originalMat.GetTexture("_FurNoiseMap") : Texture2D.whiteTexture);
				m.SetTexture("_FurColorMap", mat.originalMat.GetTexture("_FurColorMap") ? mat.originalMat.GetTexture("_FurColorMap") : Texture2D.whiteTexture);
				m.SetTexture("_FurData0", mat.originalMat.GetTexture("_FurData0") ? mat.originalMat.GetTexture("_FurData0") : Texture2D.whiteTexture);
				m.SetTexture("_FurData1", mat.originalMat.GetTexture("_FurData1") ? mat.originalMat.GetTexture("_FurData1") : Texture2D.whiteTexture);
				m.SetColor("_FurColorA", mat.originalMat.GetColor("_FurColorA"));
				m.SetColor("_FurColorB", mat.originalMat.GetColor("_FurColorB"));
				m.SetColor("_FurSpecular", mat.originalMat.GetColor("_FurSpecular"));
				m.SetFloat("_FurOcclusion", mat.originalMat.GetFloat("_FurOcclusion"));
				m.SetFloat("_FurSmoothness", mat.originalMat.GetFloat("_FurSmoothness"));
				m.SetFloat("_FurLength", mat.originalMat.GetFloat("_FurLength"));
				m.SetFloat("_FurThin", mat.originalMat.GetFloat("_FurThin"));
				m.SetFloat("_UV1Scale1", mat.originalMat.GetFloat("_UV1Scale1"));
				m.SetFloat("_UV1Scale2", mat.originalMat.GetFloat("_UV1Scale2"));
				m.SetColor("_RimColor", mat.originalMat.GetColor("_RimColor"));
				m.SetFloat("_FurRimStrength", mat.originalMat.GetFloat("_FurRimStrength"));
				m.SetVector("_FurDirection", mat.originalMat.GetVector("_FurDirection"));
				m.SetFloat("_PowerUpIntensity", mat.originalMat.GetFloat("_PowerUpIntensity"));
			}
			lodModule.Module_UpdateFurData(ref m);
			coatingModule.Module_UpdateFurData(ref m);
			physicsModule.Module_UpdateFurData(ref m);
			fxModule.Module_UpdateFurData(ref m);
			SetPropertyBlock(m, mat.furmatIndex);
			return;
		}
		int furMaterials = FurMaterials;
		Material material = sharedMats[mat.furmatIndex];
		material.SetFloat("_TriplanarMode", (furMaterials > 1) ? mat.originalMat.GetFloat("_TriplanarMode") : ((float)mat.furmatTriplanar));
		material.SetFloat("_SkinMode", (furMaterials > 1) ? mat.originalMat.GetFloat("_SkinMode") : ((float)mat.furmatRenderSkin));
		material.SetFloat("_UV2Grooming", (furMaterials > 1) ? mat.originalMat.GetFloat("_UV2Grooming") : ((float)mat.furmatForceUV2Grooming));
		material.SetFloat("_SelfCollision", (furMaterials > 1) ? mat.originalMat.GetFloat("_SelfCollision") : ((float)mat.furmatCollision));
		material.SetFloat("_TriplanarScale", (furMaterials > 1) ? mat.originalMat.GetFloat("_TriplanarScale") : mat.furmatTriplanarScale);
		if (mat.furmatReadBaseSkin > 0 && furMaterials < 2)
		{
			material.SetColor("_BaseColor", mat.furmatBaseColor);
			material.SetColor("_BaseSpecular", mat.furmatSpecular);
			material.SetTexture("_BaseTex", mat.furmatBaseTex ? mat.furmatBaseTex : Texture2D.whiteTexture);
			material.SetFloat("_HasGlossMap", mat.furmatGlossSpecular ? 1 : 0);
			material.SetTexture("_GlossSpecular", mat.furmatGlossSpecular ? mat.furmatGlossSpecular : Texture2D.blackTexture);
			material.SetFloat("_BaseSmoothness", mat.furmatSmoothness);
			material.SetTexture("_Normalmap", mat.furmatNormalmap ? mat.furmatNormalmap : (bumpEmpty ? bumpEmpty : Texture2D.blackTexture));
			material.SetTexture("_OcclusionMap", mat.furmatOcclusion ? mat.furmatOcclusion : Texture2D.whiteTexture);
		}
		else
		{
			material.SetColor("_BaseColor", mat.originalMat.GetColor("_BaseColor"));
			material.SetColor("_BaseSpecular", mat.originalMat.GetColor("_BaseSpecular"));
			material.SetTexture("_BaseTex", mat.originalMat.GetTexture("_BaseTex") ? mat.originalMat.GetTexture("_BaseTex") : Texture2D.whiteTexture);
			material.SetFloat("_HasGlossMap", mat.originalMat.GetTexture("_GlossSpecular") ? 1 : 0);
			material.SetTexture("_GlossSpecular", mat.originalMat.GetTexture("_GlossSpecular") ? mat.originalMat.GetTexture("_GlossSpecular") : Texture2D.blackTexture);
			material.SetFloat("_BaseSmoothness", mat.originalMat.GetFloat("_BaseSmoothness"));
			material.SetTexture("_Normalmap", mat.originalMat.GetTexture("_Normalmap") ? mat.originalMat.GetTexture("_Normalmap") : (bumpEmpty ? bumpEmpty : Texture2D.blackTexture));
			material.SetTexture("_OcclusionMap", mat.originalMat.GetTexture("_OcclusionMap") ? mat.originalMat.GetTexture("_OcclusionMap") : Texture2D.whiteTexture);
		}
		if (mat.furmatReadBaseFur > 0 && furMaterials < 2)
		{
			if (mat.furmatReadFurNoise > 0 && furMaterials < 2)
			{
				material.SetTexture("_FurNoiseMap", mat.furmatFurNoiseMap ? mat.furmatFurNoiseMap : Texture2D.whiteTexture);
			}
			else
			{
				material.SetTexture("_FurNoiseMap", mat.originalMat.GetTexture("_FurNoiseMap") ? mat.originalMat.GetTexture("_FurNoiseMap") : Texture2D.whiteTexture);
			}
			material.SetTexture("_FurColorMap", mat.furmatFurColorMap ? mat.furmatFurColorMap : Texture2D.whiteTexture);
			material.SetTexture("_FurData0", mat.furmatData0 ? mat.furmatData0 : Texture2D.whiteTexture);
			material.SetTexture("_FurData1", mat.furmatData1 ? mat.furmatData1 : Texture2D.whiteTexture);
			material.SetColor("_FurColorA", mat.furmatFurColorA);
			material.SetColor("_FurColorB", mat.furmatFurColorB);
			material.SetColor("_FurSpecular", mat.furmatFurSpecular);
			material.SetFloat("_FurSmoothness", mat.furmatFurSmoothness);
			material.SetFloat("_FurOcclusion", mat.furmatFurOcclusion);
			material.SetFloat("_FurLength", mat.furmatFurLength);
			material.SetFloat("_FurThin", mat.furmatFurThickness);
			material.SetFloat("_UV1Scale1", mat.furmatFurUV1);
			material.SetFloat("_UV1Scale2", mat.furmatFurUV2);
			material.SetColor("_RimColor", mat.furmatFurRim);
			material.SetFloat("_FurRimStrength", mat.furmatFurRimPower);
			material.SetFloat("_PowerUpIntensity", mat.furmatPowerUpIntensity);
			m.SetVector("_FurDirection", mat.furmatDirection);
		}
		else
		{
			material.SetTexture("_FurNoiseMap", mat.originalMat.GetTexture("_FurNoiseMap") ? mat.originalMat.GetTexture("_FurNoiseMap") : Texture2D.whiteTexture);
			material.SetTexture("_FurColorMap", mat.originalMat.GetTexture("_FurColorMap") ? mat.originalMat.GetTexture("_FurColorMap") : Texture2D.whiteTexture);
			material.SetTexture("_FurData0", mat.originalMat.GetTexture("_FurData0") ? mat.originalMat.GetTexture("_FurData0") : Texture2D.whiteTexture);
			material.SetTexture("_FurData1", mat.originalMat.GetTexture("_FurData1") ? mat.originalMat.GetTexture("_FurData1") : Texture2D.whiteTexture);
			material.SetColor("_FurColorA", mat.originalMat.GetColor("_FurColorA"));
			material.SetColor("_FurColorB", mat.originalMat.GetColor("_FurColorB"));
			material.SetColor("_FurSpecular", mat.originalMat.GetColor("_FurSpecular"));
			material.SetFloat("_FurOcclusion", mat.originalMat.GetFloat("_FurOcclusion"));
			material.SetFloat("_FurSmoothness", mat.originalMat.GetFloat("_FurSmoothness"));
			material.SetFloat("_FurLength", mat.originalMat.GetFloat("_FurLength"));
			material.SetFloat("_FurThin", mat.originalMat.GetFloat("_FurThin"));
			material.SetFloat("_UV1Scale1", mat.originalMat.GetFloat("_UV1Scale1"));
			material.SetFloat("_UV1Scale2", mat.originalMat.GetFloat("_UV1Scale2"));
			material.SetColor("_RimColor", mat.originalMat.GetColor("_RimColor"));
			material.SetFloat("_FurRimStrength", mat.originalMat.GetFloat("_FurRimStrength"));
			material.SetFloat("_PowerUpIntensity", mat.originalMat.GetFloat("_PowerUpIntensity"));
			m.SetVector("_FurDirection", mat.originalMat.GetVector("_FurDirection"));
		}
		lodModule.Module_InstancedFurData(material);
		coatingModule.Module_InstancedFurData(material);
		physicsModule.Module_InstancedFurData(material);
		fxModule.Module_InstancedFurData(material);
	}

	public void GetPropertyBlock(ref MaterialPropertyBlock block, int index)
	{
		if (block != null && index >= 0 && (bool)rend && sharedMats.Length > index)
		{
			sharedMats = rend.sharedMaterials;
			Material material = sharedMats[0];
			sharedMats[0] = sharedMats[index];
			rend.sharedMaterials = sharedMats;
			rend.GetPropertyBlock(block);
			sharedMats[0] = material;
			rend.sharedMaterials = sharedMats;
		}
	}

	public void SetPropertyBlock(MaterialPropertyBlock block, int index)
	{
		if (block == null || index < 0 || !rend || sharedMats.Length <= index)
		{
			return;
		}
		if (materialProfiles[index].furmatShadowsMode == 0)
		{
			rend.SetPropertyBlock(block);
			return;
		}
		rend.SetPropertyBlock(block);
		for (int i = 0; i < materialProfiles[index].subRenders.Length; i++)
		{
			if (materialProfiles[index].subRenders[i] != null)
			{
				block.SetFloat("_ShadowLayerIndex", i);
				block.SetFloat("_FurStep", materialProfiles[index].fullShadowLayers);
				materialProfiles[index].subRenders[i].SetPropertyBlock(block);
			}
		}
	}

	public void GenerateSubrenders(XFur_MaterialProperties mat)
	{
		if (!database)
		{
			return;
		}
		Renderer[] subRenders = mat.subRenders;
		foreach (Renderer renderer in subRenders)
		{
			if (renderer != null)
			{
				Object.DestroyImmediate(renderer.gameObject);
			}
		}
		GameObject gameObject = Object.Instantiate(base.gameObject);
		Component[] components = gameObject.GetComponents(typeof(Component));
		foreach (Component component in components)
		{
			if (component.GetType() != typeof(Transform) && component.GetType() != typeof(MeshRenderer) && component.GetType() != typeof(SkinnedMeshRenderer) && component.GetType() != typeof(MeshFilter))
			{
				Object.DestroyImmediate(component);
			}
		}
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>();
		for (int k = 0; k < componentsInChildren.Length; k++)
		{
			if (componentsInChildren[k] != gameObject.transform)
			{
				Object.DestroyImmediate(componentsInChildren[k].gameObject);
			}
		}
		gameObject.GetComponent<Renderer>().sharedMaterials = new Material[1];
		mat.subRenders = new Renderer[(int)mat.fullShadowLayers];
		for (int l = 0; l < mat.subRenders.Length; l++)
		{
			mat.subRenders[l] = Object.Instantiate(gameObject).GetComponent<Renderer>();
			mat.subRenders[l].name = "XFur_SubRender_Shells_" + mat.originalMat.name + "_" + l;
			mat.subRenders[l].transform.parent = base.transform.parent;
			if (mat.subRenders[l].GetType() == typeof(SkinnedMeshRenderer))
			{
				database.XFur_GetShadowMesh(originalMesh, mat.furmatIndex, new SkinnedMeshRenderer[1] { (SkinnedMeshRenderer)mat.subRenders[l] });
			}
			else
			{
				database.XFur_GetShadowMesh(originalMesh, mat.furmatIndex, new MeshFilter[1] { mat.subRenders[l].GetComponent<MeshFilter>() });
			}
		}
		Object.DestroyImmediate(gameObject.gameObject);
	}

	public void XFur_GenerateShadowMesh(XFur_MaterialProperties mat)
	{
		if (mat.subRenders.Length == 0 || mat.subRenders[0] == null)
		{
			GenerateSubrenders(mat);
		}
		if ((bool)GetComponent<SkinnedMeshRenderer>())
		{
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			Renderer[] subRenders = mat.subRenders;
			foreach (Renderer renderer in subRenders)
			{
				if (renderer != null)
				{
					list.Add(renderer.GetComponent<SkinnedMeshRenderer>());
				}
			}
			if (database.XFur_GetShadowMesh(originalMesh, mat.furmatIndex, list.ToArray()))
			{
				return;
			}
			Debug.Log("Generating Shadow Mesh");
		}
		else
		{
			List<MeshFilter> list2 = new List<MeshFilter>();
			Renderer[] subRenders2 = mat.subRenders;
			foreach (Renderer renderer2 in subRenders2)
			{
				if (renderer2 != null)
				{
					list2.Add(renderer2.GetComponent<MeshFilter>());
				}
			}
			if (database.XFur_GetShadowMesh(originalMesh, mat.furmatIndex, list2.ToArray()))
			{
				return;
			}
			Debug.Log("Generating Shadow Mesh");
		}
		sharedMats = rend.sharedMaterials;
		generateLayers = false;
		generateLayers = true;
	}

	public void XFur_GenerateLayers()
	{
		if (!generateLayers)
		{
			return;
		}
		if (layersSoFar == 1)
		{
			layersSoFar = 0;
			generateLayers = false;
			if ((bool)GetComponent<SkinnedMeshRenderer>())
			{
				List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
				Renderer[] subRenders = materialProfiles[materialProfileIndex].subRenders;
				foreach (Renderer renderer in subRenders)
				{
					if (renderer != null)
					{
						list.Add(renderer.GetComponent<SkinnedMeshRenderer>());
					}
				}
				database.XFur_GetShadowMesh(originalMesh, materialProfileIndex, list.ToArray());
				return;
			}
			List<MeshFilter> list2 = new List<MeshFilter>();
			Renderer[] subRenders2 = materialProfiles[materialProfileIndex].subRenders;
			foreach (Renderer renderer2 in subRenders2)
			{
				if (renderer2 != null)
				{
					list2.Add(renderer2.GetComponent<MeshFilter>());
				}
			}
			database.XFur_GetShadowMesh(originalMesh, materialProfileIndex, list2.ToArray());
		}
		else if (Mesh.GetSubmesh(materialProfileIndex).vertexCount < 15000)
		{
			GenerateShells(materialProfileIndex, 1);
			layersSoFar++;
		}
		else
		{
			layersSoFar = 0;
			generateLayers = false;
			Debug.LogError("Cannot use full advanced shadows with models with more than 15,000 vertices covered in fur");
			materialProfiles[materialProfileIndex].furmatShadowsMode = 0;
		}
	}

	private void GenerateShells(int group, int shells)
	{
		List<Vector2> list = new List<Vector2>();
		List<Vector4> list2 = new List<Vector4>();
		List<Vector4> list3 = new List<Vector4>();
		List<Vector4> list4 = new List<Vector4>();
		List<Vector4> list5 = new List<Vector4>();
		List<Color> list6 = new List<Color>();
		List<Vector3> list7 = new List<Vector3>();
		List<BoneWeight> list8 = new List<BoneWeight>();
		List<Vector3> list9 = new List<Vector3>();
		List<int> list10 = new List<int>();
		Mesh submesh = Mesh.GetSubmesh(group);
		submesh.bindposes = Mesh.bindposes;
		if (submesh.vertexCount == 0)
		{
			generateLayers = false;
			layersSoFar = 0;
			return;
		}
		for (int i = 0; i < shells; i++)
		{
			List<Vector4> list11 = new List<Vector4>();
			List<Vector4> list12 = new List<Vector4>();
			submesh.GetUVs(1, list11);
			if (list11.Count < submesh.vertexCount)
			{
				list11.Clear();
				list11.AddRange(new Vector4[submesh.vertexCount]);
			}
			submesh.GetUVs(2, list12);
			Vector4[] array = new Vector4[submesh.vertexCount];
			int[] triangles = submesh.triangles;
			List<Transform> list13 = new List<Transform>(physicsModule.bones);
			Transform[] array2 = (GetComponent<SkinnedMeshRenderer>() ? GetComponent<SkinnedMeshRenderer>().bones : new Transform[0]);
			for (int j = 0; j < submesh.vertexCount; j++)
			{
				list11[j] = new Vector2(list11[j].x, list11[j].y);
				list12[j] = new Vector4(submesh.vertices[j].x, submesh.vertices[j].y, submesh.vertices[j].z, list12[j].w);
				array[j] = submesh.normals[j];
				float num = 0f;
				int num2 = 0;
				if (submesh.boneWeights != null && submesh.boneWeights.Length > j)
				{
					if (submesh.boneWeights[j].weight0 > num)
					{
						num2 = submesh.boneWeights[j].boneIndex0;
						num = submesh.boneWeights[j].weight0;
					}
					if (submesh.boneWeights[j].weight1 > num)
					{
						num2 = submesh.boneWeights[j].boneIndex1;
						num = submesh.boneWeights[j].weight1;
					}
					if (submesh.boneWeights[j].weight2 > num)
					{
						num2 = submesh.boneWeights[j].boneIndex2;
						num = submesh.boneWeights[j].weight2;
					}
					if (submesh.boneWeights[j].weight3 > num)
					{
						num2 = submesh.boneWeights[j].boneIndex3;
						num = submesh.boneWeights[j].weight3;
					}
				}
				if (!physicsModule.autoDetectBones)
				{
					num2 = 0;
					foreach (Transform item in list13)
					{
						if (array2[num2].IsChildOf(item))
						{
							num2 = list13.IndexOf(item);
						}
					}
				}
				array[j].w = num2;
			}
			for (int k = 0; k < triangles.Length; k++)
			{
				triangles[k] += submesh.vertexCount * i;
			}
			list.AddRange(new List<Vector2>(submesh.uv));
			list2.AddRange(list11);
			list3.AddRange(list12);
			list4.AddRange(new List<Vector4>(array));
			list9.AddRange(new List<Vector3>(submesh.vertices));
			list7.AddRange(new List<Vector3>(submesh.normals));
			list5.AddRange(new List<Vector4>(submesh.tangents));
			list10.AddRange(new List<int>(triangles));
			list8.AddRange(new List<BoneWeight>(submesh.boneWeights));
			list6.AddRange(new List<Color>(submesh.colors));
		}
		submesh.SetVertices(list9);
		submesh.SetNormals(list7);
		submesh.SetColors(list6);
		submesh.triangles = list10.ToArray();
		submesh.SetTangents(list5);
		submesh.SetUVs(0, list);
		submesh.SetUVs(1, list2);
		submesh.SetUVs(2, list3);
		submesh.SetUVs(3, list4);
		submesh.boneWeights = list8.ToArray();
		submesh.bindposes = Mesh.bindposes;
		database.XFur_AddShadowMeshData(originalMesh, submesh, materialProfileIndex);
	}

	public void XFur_UpdateMeshData(bool forceUpdate = false)
	{
		if (!database)
		{
			return;
		}
		if ((bool)GetComponent<MeshFilter>())
		{
			if (!GetComponent<MeshFilter>().sharedMesh && (bool)originalMesh)
			{
				GetComponent<MeshFilter>().sharedMesh = originalMesh;
			}
			if (!originalMesh)
			{
				originalMesh = GetComponent<MeshFilter>().sharedMesh;
			}
			if ((database.XFur_ContainsMeshData(manualMeshIndex) == -1 && database.XFur_ContainsMeshData(originalMesh) == -1) || forceUpdate)
			{
				Mesh mesh = Object.Instantiate(GetComponent<MeshFilter>().sharedMesh);
				List<int> list = new List<int>();
				XFur_MaterialProperties[] array = materialProfiles;
				foreach (XFur_MaterialProperties xFur_MaterialProperties in array)
				{
					if (xFur_MaterialProperties.furmatType == 2 || materialProfiles.Length == 1)
					{
						list.AddRange(mesh.GetTriangles(xFur_MaterialProperties.furmatIndex));
					}
				}
				Vector4[] array2 = new Vector4[mesh.vertexCount];
				Vector4[] array3 = new Vector4[mesh.vertexCount];
				int num = 0;
				List<int> list2 = new List<int>();
				for (int j = 0; j < mesh.vertexCount; j++)
				{
					array2[j] = mesh.vertices[j];
					if (list.Contains(j))
					{
						array2[j].w = num;
						list2.Add(j);
						num++;
					}
					else
					{
						array2[j].w = -1f;
					}
					array3[j] = mesh.normals[j];
				}
				mesh.SetUVs(2, new List<Vector4>(array2));
				mesh.SetUVs(3, new List<Vector4>(array3));
				database.XFur_AddBaseMeshData(originalMesh, mesh, list2.ToArray(), internalVersion);
				GetComponent<MeshFilter>().sharedMesh = ((database.XFur_GetPatchedMesh(originalMesh) == null) ? originalMesh : database.XFur_GetPatchedMesh(originalMesh));
				for (int k = 0; k < materialProfiles.Length; k++)
				{
					if (materialProfiles[k].furmatType == 2 && materialProfiles[k].furmatShadowsMode == 1)
					{
						XFur_GenerateShadowMesh(materialProfiles[k]);
					}
				}
			}
			else if (manualMeshIndex == -1)
			{
				GetComponent<MeshFilter>().sharedMesh = ((database.XFur_GetPatchedMesh(originalMesh) == null) ? originalMesh : database.XFur_GetPatchedMesh(originalMesh));
			}
			else
			{
				GetComponent<MeshFilter>().sharedMesh = ((database.XFur_GetPatchedMesh(manualMeshIndex) == null) ? originalMesh : database.XFur_GetPatchedMesh(manualMeshIndex));
			}
		}
		else
		{
			if (!GetComponent<SkinnedMeshRenderer>())
			{
				return;
			}
			if (!GetComponent<SkinnedMeshRenderer>().sharedMesh && (bool)originalMesh)
			{
				GetComponent<SkinnedMeshRenderer>().sharedMesh = originalMesh;
			}
			Mesh mesh2 = Object.Instantiate(GetComponent<SkinnedMeshRenderer>().sharedMesh);
			if (!originalMesh)
			{
				originalMesh = GetComponent<SkinnedMeshRenderer>().sharedMesh;
			}
			List<int> list3 = new List<int>();
			XFur_MaterialProperties[] array4 = materialProfiles;
			foreach (XFur_MaterialProperties xFur_MaterialProperties2 in array4)
			{
				if (xFur_MaterialProperties2.furmatType == 2 || materialProfiles.Length == 1)
				{
					list3.AddRange(mesh2.GetTriangles(xFur_MaterialProperties2.furmatIndex));
				}
			}
			if (database.XFur_ContainsMeshData(originalMesh) == -1 || forceUpdate)
			{
				Vector4[] array5 = new Vector4[mesh2.vertexCount];
				Vector4[] array6 = new Vector4[mesh2.vertexCount];
				int num2 = 0;
				List<int> list4 = new List<int>();
				List<Transform> list5 = new List<Transform>(physicsModule.bones);
				Transform[] bones = GetComponent<SkinnedMeshRenderer>().bones;
				for (int m = 0; m < mesh2.vertexCount; m++)
				{
					array5[m] = mesh2.vertices[m];
					if (list3.Contains(m))
					{
						array5[m].w = num2;
						list4.Add(m);
						num2++;
					}
					else
					{
						array5[m].w = -1f;
					}
					array6[m] = mesh2.normals[m];
					float num3 = 0f;
					int num4 = 0;
					if (mesh2.boneWeights == null || mesh2.boneWeights.Length <= m)
					{
						continue;
					}
					if (mesh2.boneWeights[m].weight0 > num3)
					{
						num4 = mesh2.boneWeights[m].boneIndex0;
						num3 = mesh2.boneWeights[m].weight0;
					}
					if (mesh2.boneWeights[m].weight1 > num3)
					{
						num4 = mesh2.boneWeights[m].boneIndex1;
						num3 = mesh2.boneWeights[m].weight1;
					}
					if (mesh2.boneWeights[m].weight2 > num3)
					{
						num4 = mesh2.boneWeights[m].boneIndex2;
						num3 = mesh2.boneWeights[m].weight2;
					}
					if (mesh2.boneWeights[m].weight3 > num3)
					{
						num4 = mesh2.boneWeights[m].boneIndex3;
						num3 = mesh2.boneWeights[m].weight3;
					}
					if (!physicsModule.autoDetectBones)
					{
						num4 = 0;
						foreach (Transform item in list5)
						{
							if (bones[num4].IsChildOf(item))
							{
								num4 = list5.IndexOf(item);
							}
						}
					}
					array6[m].w = num4;
				}
				mesh2.SetUVs(2, new List<Vector4>(array5));
				mesh2.SetUVs(3, new List<Vector4>(array6));
				Debug.Log("Mesh " + mesh2.name + " has been patched to use with XFur. UV3 and UV4 channels have been generated");
				database.XFur_AddBaseMeshData(originalMesh, mesh2, list4.ToArray(), internalVersion);
				GetComponent<SkinnedMeshRenderer>().sharedMesh = ((database.XFur_GetPatchedMesh(originalMesh) == null) ? originalMesh : database.XFur_GetPatchedMesh(originalMesh));
			}
			else
			{
				GetComponent<SkinnedMeshRenderer>().sharedMesh = ((database.XFur_GetPatchedMesh(originalMesh) == null) ? originalMesh : database.XFur_GetPatchedMesh(originalMesh));
			}
		}
	}

	public Texture2D XFur_CreateVertexData(string dataType)
	{
		string text = dataType.ToUpper();
		if (text == "FUR_VERTICES")
		{
			int num = 0;
			num = ((manualMeshIndex >= 0) ? database.XFur_ContainsMeshData(manualMeshIndex) : database.XFur_ContainsMeshData(originalMesh));
			if ((bool)GetComponent<MeshFilter>())
			{
				int[] furVertices = database.meshData[num].furVertices;
				int num2 = Mathf.NextPowerOfTwo((int)Mathf.Sqrt(furVertices.Length));
				return new Texture2D(num2, num2, TextureFormat.ARGB32, mipChain: false, linear: true);
			}
			if ((bool)GetComponent<SkinnedMeshRenderer>())
			{
				int[] furVertices2 = database.meshData[num].furVertices;
				int num3 = Mathf.NextPowerOfTwo((int)Mathf.Sqrt(furVertices2.Length));
				return new Texture2D(num3, num3, TextureFormat.ARGB32, mipChain: false, linear: true);
			}
			return null;
		}
		return null;
	}

	public void XFur_UpdateNormals()
	{
		int num = database.XFur_ContainsMeshData(originalMesh);
		if (!normalTexture)
		{
			if ((bool)GetComponent<MeshFilter>())
			{
				Mesh sharedMesh = GetComponent<MeshFilter>().sharedMesh;
				int num2 = Mathf.NextPowerOfTwo((int)Mathf.Sqrt(sharedMesh.vertexCount));
				Texture2D texture2D = new Texture2D(num2, num2, TextureFormat.ARGB32, mipChain: false);
				Color[] array = new Color[num2 * num2];
				for (int i = 0; i < sharedMesh.vertexCount; i++)
				{
					array[i] = new Color(sharedMesh.normals[i].x, sharedMesh.normals[i].y, sharedMesh.normals[i].z, 0f);
				}
				texture2D.SetPixels(array);
				texture2D.Apply();
				normalTexture = texture2D;
			}
			else if ((bool)GetComponent<SkinnedMeshRenderer>())
			{
				Mesh sharedMesh2 = GetComponent<SkinnedMeshRenderer>().sharedMesh;
				int num3 = Mathf.NextPowerOfTwo((int)Mathf.Sqrt(sharedMesh2.vertexCount));
				Texture2D texture2D2 = new Texture2D(num3, num3);
				Color[] array2 = new Color[num3 * num3];
				for (int j = 0; j < database.meshData[num].furVertices.Length; j++)
				{
					array2[j] = new Color(sharedMesh2.normals[database.meshData[num].furVertices[j]].x, sharedMesh2.normals[database.meshData[num].furVertices[j]].y, sharedMesh2.normals[database.meshData[num].furVertices[j]].z, 0f);
				}
				texture2D2.SetPixels(array2);
				texture2D2.Apply();
				normalTexture = texture2D2;
			}
		}
		else if ((bool)GetComponent<MeshFilter>())
		{
			Mesh sharedMesh3 = GetComponent<MeshFilter>().sharedMesh;
			Color[] array3 = new Color[normalTexture.width * normalTexture.height];
			Vector3[] normals = sharedMesh3.normals;
			int[] furVertices = database.meshData[num].furVertices;
			for (int k = 0; k < furVertices.Length; k++)
			{
				Vector3 vector = base.transform.rotation * normals[furVertices[k]];
				array3[k] = new Color(vector.x, vector.y, vector.z, 0f);
			}
			normalTexture.SetPixels(array3);
			normalTexture.Apply();
		}
		else if ((bool)GetComponent<SkinnedMeshRenderer>())
		{
			Mesh sharedMesh4 = GetComponent<SkinnedMeshRenderer>().sharedMesh;
			Color[] array4 = new Color[normalTexture.width * normalTexture.height];
			Vector3[] normals2 = sharedMesh4.normals;
			int[] furVertices2 = database.meshData[num].furVertices;
			for (int l = 0; l < furVertices2.Length; l++)
			{
				Vector3 vector2 = base.transform.rotation * normals2[furVertices2[l]];
				array4[l] = new Color(vector2.x, vector2.y, vector2.z, 0f);
			}
			normalTexture.SetPixels(array4);
			normalTexture.Apply();
		}
	}
}
