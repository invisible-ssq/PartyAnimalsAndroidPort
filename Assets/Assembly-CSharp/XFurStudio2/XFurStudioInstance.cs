using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using XFurStudio;

namespace XFurStudio2;

[ExecuteAlways]
[DefaultExecutionOrder(99000)]
public class XFurStudioInstance : MonoBehaviour
{
	public enum XFurRenderingMode
	{
		XFShells,
		BasicShells
	}

	public XFurRenderingMode RenderingMode = XFurRenderingMode.XFShells;

	public bool BetaMode = false;

	public bool FullForwardMode = false;

	private string AssetVersion = "v2.1.1";

	private float timedUpdate;

	public bool AutoUpdateMaterials = true;

	public bool AutoAdjustForScale = false;

	public float UpdateFrequency = 0.1f;

	[SerializeField]
	protected XFurStudioDatabase furDatabase;

	[SerializeField]
	protected XFurTemplate[] furDataProfiles = new XFurTemplate[0];

	[SerializeField]
	protected XFurRendererData mainRenderer = default(XFurRendererData);

	[SerializeField]
	protected XFurStudio2_Random randomModule;

	[SerializeField]
	protected XFurStudio2_LOD lodModule;

	[SerializeField]
	protected XFurStudio2_Physics physicsModule;

	[SerializeField]
	protected XFurStudio2_VFX vfxModule;

	[SerializeField]
	protected XFurStudio2_Decals decalsModule;

	private Mesh fMesh;

	[SerializeField]
	private MaterialPropertyBlock mBlock;

	private MaterialPropertyBlock[] furBlocks = new MaterialPropertyBlock[0];

	[SerializeField]
	protected List<XFurStudioModule> customModules = new List<XFurStudioModule>();

	private static List<float> passes;

	private Vector3 tPos;

	private Vector3 tScale;

	private Quaternion tRot;

	private bool isSkinned;

	private Matrix4x4[] tMatrices;

	public XFurRendererData CurrentFurRenderer;

	[NonSerialized]
	public bool skipRenderFrame;

	[SerializeField]
	private XFurRenderingMode currentRenderingMode;

	public static XFurStudio2_WindZone WindZone;

	public string Version => AssetVersion;

	public XFurStudioDatabase FurDatabase => furDatabase;

	public XFurTemplate[] FurDataProfiles => furDataProfiles;

	public XFurStudio2_Random RandomizationModule => randomModule;

	public XFurStudio2_LOD LODModule => lodModule;

	public XFurStudio2_Physics PhysicsModule => physicsModule;

	public XFurStudio2_VFX VFXModule => vfxModule;

	public XFurStudio2_Decals DecalsModule => decalsModule;

	public Mesh CurrentMesh => fMesh ? fMesh : CurrentFurRenderer.originalMesh;

	public XFurRendererData MainRenderer => mainRenderer;

	private void OnEnable()
	{
		InitialSetup();
		if (!WindZone)
		{
			WindZone = UnityEngine.Object.FindObjectOfType<XFurStudio2_WindZone>();
		}
		if (!Application.isPlaying)
		{
			if ((bool)randomModule)
			{
				randomModule.Unload();
			}
			if ((bool)lodModule)
			{
				lodModule.Unload();
			}
			if ((bool)vfxModule)
			{
				vfxModule.Unload();
			}
			if ((bool)physicsModule)
			{
				physicsModule.Unload();
			}
		}
	}

	private IEnumerator Start()
	{
		if (Application.isPlaying)
		{
			if ((bool)randomModule && randomModule.enabled)
			{
				randomModule.Load();
			}
			if ((bool)lodModule && lodModule.enabled)
			{
				lodModule.Load();
			}
			if ((bool)vfxModule && vfxModule.enabled)
			{
				vfxModule.Load();
			}
			if ((bool)physicsModule && physicsModule.enabled)
			{
				physicsModule.Load();
			}
			if (!AutoUpdateMaterials)
			{
				AutoUpdateMaterials = true;
				RenderFur();
				AutoUpdateMaterials = false;
			}
		}
		yield return new WaitForSeconds(0.5f);
		if (!AutoUpdateMaterials)
		{
			AutoUpdateMaterials = true;
			RenderFur();
			AutoUpdateMaterials = false;
		}
	}

	public void LoadLegacyXFurProfile(int index, XFur_CoatingProfile furTemplate)
	{
		furDataProfiles[index].FurColorMap = furTemplate.profile.furColorMap;
		furDataProfiles[index].FurData0 = furTemplate.profile.furDataMap;
		furDataProfiles[index].FurLength = furTemplate.profile.furLength * 0.5f;
		furDataProfiles[index].FurThickness = furTemplate.profile.furThickness;
		furDataProfiles[index].FurOcclusion = furTemplate.profile.furOcclusion * 0.5f;
		furDataProfiles[index].FurMainTint = furTemplate.profile.furColorA;
		furDataProfiles[index].FurRim = furTemplate.profile.furRimColor;
		furDataProfiles[index].FurRimPower = furTemplate.profile.furRimPower * 4.5f;
		furDataProfiles[index].FurSamples = Mathf.Clamp(furTemplate.profile.furmatSamples * 8, 4, 32);
		furDataProfiles[index].FurUVTiling = furTemplate.profile.furUVScale * 2f;
		furDataProfiles[index].SkinColor = furTemplate.profile.skinColor;
		furDataProfiles[index].SkinColorMap = furTemplate.profile.skinTexture;
		furDataProfiles[index].SkinNormalMap = furTemplate.profile.skinNormalmap;
	}

	public void SetMainRenderer(Renderer renderer)
	{
		mainRenderer.AssignRenderer(renderer);
	}

	public void GetFurData(int index, out XFurTemplate furTemplate)
	{
		if (index < furDataProfiles.Length)
		{
			furTemplate = furDataProfiles[index];
		}
		else
		{
			furTemplate = new XFurTemplate(withDefaults: true);
		}
	}

	public void SetFurDataFull(int index, XFurTemplate furTemplate)
	{
		if (index < furDataProfiles.Length)
		{
			furDataProfiles[index] = furTemplate;
			UpdateFurMaterials(forceUpdate: true);
		}
	}

	public void SetFurData(int index, XFurTemplate furTemplate, bool replaceColorMap = false, bool replaceDataMaps = false, bool replaceColorMix = false, bool replaceStrandsMap = false)
	{
		if (index < furDataProfiles.Length)
		{
			furDataProfiles[index].FurMainTint = furTemplate.FurMainTint;
			furDataProfiles[index].FurLength = furTemplate.FurLength;
			furDataProfiles[index].FurThickness = furTemplate.FurThickness;
			furDataProfiles[index].FurThicknessCurve = furTemplate.FurThicknessCurve;
			furDataProfiles[index].FurOcclusion = furTemplate.FurOcclusionCurve;
			furDataProfiles[index].FurShadowsTint = furTemplate.FurShadowsTint;
			if (replaceColorMap)
			{
				furDataProfiles[index].FurColorMap = furTemplate.FurColorMap;
			}
			if (replaceDataMaps)
			{
				furDataProfiles[index].FurData0 = furTemplate.FurData0;
				furDataProfiles[index].FurData1 = furTemplate.FurData1;
			}
			if (replaceColorMix)
			{
				furDataProfiles[index].FurColorVariation = furTemplate.FurColorVariation;
				furDataProfiles[index].FurColorA = furTemplate.FurColorA;
				furDataProfiles[index].FurColorB = furTemplate.FurColorB;
				furDataProfiles[index].FurColorC = furTemplate.FurColorC;
				furDataProfiles[index].FurColorD = furTemplate.FurColorD;
			}
			if (replaceStrandsMap)
			{
				furDataProfiles[index].FurStrandsAsset = furTemplate.FurStrandsAsset;
			}
		}
	}

	public void UpdateFurMaterials(bool forceUpdate = false)
	{
		if (passes == null || passes.Count < 128)
		{
			passes = new List<float>();
			for (int i = 0; i < 128; i++)
			{
				passes.Add(i);
			}
		}
		for (int j = 0; j < mainRenderer.materials.Length; j++)
		{
			if (!mainRenderer.isFurMaterial[j])
			{
				continue;
			}
			int num = 0;
			for (int num2 = FurDataProfiles[j].FurSamples - 1; num2 > 0; num2--)
			{
				passes[num2] = num;
				num++;
			}
			if (vfxModule.enabled && Application.isPlaying)
			{
				vfxModule.MainRenderLoop(furBlocks[j], j);
			}
			else
			{
				furBlocks[j].SetTexture("_XFurVFXMask", Texture2D.blackTexture);
			}
			if (physicsModule.enabled && Application.isPlaying)
			{
				physicsModule.MainRenderLoop(furBlocks[j], j);
			}
			else
			{
				furBlocks[j].SetTexture("_XFurPhysics", Texture2D.blackTexture);
			}
			furBlocks[j].SetFloat("_XFurTotalPasses", (RenderingMode != XFurRenderingMode.BasicShells) ? furDataProfiles[j].FurSamples : ((FurDataProfiles[j].FurSamples >= 8) ? 8 : 4));
			if (FurDatabase.RenderingMode == XFurStudioDatabase.XFurRenderingMode.HighDefinition)
			{
				furBlocks[j].SetMatrix("_XFurHDWorld2LocalMatrix", MainRenderer.renderer.transform.worldToLocalMatrix);
				furBlocks[j].SetMatrix("_XFurHDLocal2WorldMatrix", MainRenderer.renderer.transform.localToWorldMatrix);
			}
			if (!Application.isPlaying || forceUpdate || (AutoUpdateMaterials && Time.realtimeSinceStartup > timedUpdate))
			{
				timedUpdate = Time.realtimeSinceStartup + UpdateFrequency;
				if (RenderingMode == XFurRenderingMode.XFShells)
				{
					furBlocks[j].SetFloatArray("_XFurInstancedCurrentPass", passes);
				}
				else
				{
					furBlocks[j].SetColor("_XFurSkinColor", furDataProfiles[j].SkinColor);
					furBlocks[j].SetFloat("_XFurSkinSmoothness", furDataProfiles[j].SkinSmoothness);
					furBlocks[j].SetTexture("_XFurSkinMap", furDataProfiles[j].SkinColorMap ? furDataProfiles[j].SkinColorMap : Texture2D.whiteTexture);
					if ((bool)furDataProfiles[j].SkinNormalMap)
					{
						furBlocks[j].SetTexture("_XFurSkinNormal", furDataProfiles[j].SkinNormalMap);
					}
				}
				furBlocks[j].SetTexture("_XFurSelfStrandsPattern", furDataProfiles[j].FurStrandsAsset ? furDataProfiles[j].FurStrandsAsset.FurStrands : Texture2D.whiteTexture);
				if ((bool)furDataProfiles[j].FurData1)
				{
					furBlocks[j].SetFloat("_XFurHasGroomData", 1f);
					furBlocks[j].SetTexture("_XFurGroomData", furDataProfiles[j].FurData1);
				}
				else
				{
					furBlocks[j].SetFloat("_XFurHasGroomData", 0f);
					furBlocks[j].SetTexture("_XFurGroomData", Texture2D.blackTexture);
				}
				furBlocks[j].SetVector("_XFurSelfColor", furDataProfiles[j].FurMainTint);
				furBlocks[j].SetFloat("_XFurSelfRimPower", furDataProfiles[j].FurRimPower);
				furBlocks[j].SetColor("_XFurRimColor", furDataProfiles[j].FurRim);
				furBlocks[j].SetTexture("_XFurParamData", furDataProfiles[j].FurData0 ? furDataProfiles[j].FurData0 : Texture2D.whiteTexture);
				furBlocks[j].SetTexture("_XFurMainColorMap", furDataProfiles[j].FurColorMap ? furDataProfiles[j].FurColorMap : Texture2D.whiteTexture);
				furBlocks[j].SetFloat("_XFurSelfSmoothness", furDataProfiles[j].FurSmoothness);
				furBlocks[j].SetFloat("_XFurSelfLength", furDataProfiles[j].FurLength * (AutoAdjustForScale ? CurrentFurRenderer.renderer.transform.lossyScale.magnitude : 1f));
				furBlocks[j].SetFloat("_XFurSelfThickness", furDataProfiles[j].FurThickness);
				furBlocks[j].SetFloat("_XFurSelfThicknessCurve", furDataProfiles[j].FurThicknessCurve);
				furBlocks[j].SetColor("_XFurSelfShadowsTint", furDataProfiles[j].FurShadowsTint);
				furBlocks[j].SetFloat("_XFurSelfOcclusion", furDataProfiles[j].FurOcclusion);
				furBlocks[j].SetFloat("_XFurSelfOcclusionCurve", furDataProfiles[j].FurOcclusionCurve);
				furBlocks[j].SetTexture("_XFurSelfColorVariation", furDataProfiles[j].FurColorVariation ? furDataProfiles[j].FurColorVariation : Texture2D.blackTexture);
				furBlocks[j].SetFloat("_XFurSelfUnderColorMod", furDataProfiles[j].FurUnderColorMod);
				furBlocks[j].SetFloat("_XFurSelfOverColorMod", furDataProfiles[j].FurOverColorMod);
				furBlocks[j].SetFloat("_XFurSelfRimBoost", furDataProfiles[j].FurRimBoost);
				if (BetaMode)
				{
					furBlocks[j].SetFloat("_XFurSelfCurlAmountX", furDataProfiles[j].FurCurlAmountX);
					furBlocks[j].SetFloat("_XFurSelfCurlAmountY", furDataProfiles[j].FurCurlAmountY);
					furBlocks[j].SetFloat("_XFurSelfCurlSizeX", furDataProfiles[j].FurCurlSizeX);
					furBlocks[j].SetFloat("_XFurSelfCurlSizeY", furDataProfiles[j].FurCurlSizeY);
				}
				else
				{
					furBlocks[j].SetFloat("_XFurSelfCurlAmountX", 0f);
					furBlocks[j].SetFloat("_XFurSelfCurlAmountY", 0f);
					furBlocks[j].SetFloat("_XFurSelfCurlSizeX", 0f);
					furBlocks[j].SetFloat("_XFurSelfCurlSizeY", 0f);
				}
				if ((bool)furDataProfiles[j].FurColorVariation)
				{
					furBlocks[j].SetColor("_XFurSelfColorA", furDataProfiles[j].FurColorA);
					furBlocks[j].SetColor("_XFurSelfColorB", furDataProfiles[j].FurColorB);
					furBlocks[j].SetColor("_XFurSelfColorC", furDataProfiles[j].FurColorC);
					furBlocks[j].SetColor("_XFurSelfColorD", furDataProfiles[j].FurColorD);
				}
				else
				{
					furBlocks[j].SetColor("_XFurSelfColorA", Color.white);
				}
				furBlocks[j].SetFloat("_XFurSelfWindStrength", furDataProfiles[j].SelfWindStrength);
				furBlocks[j].SetFloat("_XFurUVTiling", furDataProfiles[j].FurUVTiling);
			}
			if ((bool)decalsModule && decalsModule.enabled)
			{
				decalsModule.MainRenderLoop(furBlocks[j], j);
			}
		}
	}

	private void RenderFur()
	{
		CurrentFurRenderer = mainRenderer;
		if (CurrentFurRenderer.materials == null || CurrentFurRenderer.materials.Length < 1 || !furDatabase || !CurrentFurRenderer.renderer)
		{
			return;
		}
		if (currentRenderingMode != RenderingMode)
		{
			CurrentFurRenderer.renderer.sharedMaterials = CurrentFurRenderer.materials;
			currentRenderingMode = RenderingMode;
		}
		if (furBlocks.Length != mainRenderer.materials.Length)
		{
			furBlocks = new MaterialPropertyBlock[mainRenderer.materials.Length];
			for (int i = 0; i < furBlocks.Length; i++)
			{
				furBlocks[i] = new MaterialPropertyBlock();
			}
		}
		if ((bool)lodModule && lodModule.enabled)
		{
			lodModule.MainLoop();
		}
		if (lodModule.IsFarLOD)
		{
			if (physicsModule.disableOnLOD)
			{
				physicsModule.Disable();
			}
			if (vfxModule.disableOnLOD)
			{
				vfxModule.Disable();
			}
		}
		else
		{
			if (physicsModule.disableOnLOD)
			{
				physicsModule.Enable();
			}
			if (vfxModule.disableOnLOD)
			{
				vfxModule.Enable();
			}
		}
		if ((bool)physicsModule && physicsModule.enabled)
		{
			physicsModule.MainLoop();
		}
		if (vfxModule.enabled)
		{
			vfxModule.MainLoop();
		}
		UpdateFurMaterials();
		if (RenderingMode == XFurRenderingMode.XFShells)
		{
			if (!fMesh)
			{
				fMesh = new Mesh();
			}
			if (isSkinned || CurrentFurRenderer.renderer.GetType() == typeof(SkinnedMeshRenderer))
			{
				isSkinned = true;
				((SkinnedMeshRenderer)CurrentFurRenderer.renderer).BakeMesh(fMesh);
			}
			else
			{
				fMesh = CurrentFurRenderer.renderer.GetComponent<MeshFilter>().sharedMesh;
			}
			CurrentFurRenderer.materials = CurrentFurRenderer.renderer.sharedMaterials;
			if (passes == null || passes.Count < 128)
			{
				passes = new List<float>();
				for (int j = 0; j < 128; j++)
				{
					passes.Add(j);
				}
			}
			if (tMatrices == null || tMatrices.Length != 128)
			{
				tMatrices = new Matrix4x4[128];
			}
			if (CurrentFurRenderer.renderer.transform.position != tPos || CurrentFurRenderer.renderer.transform.rotation != tRot || CurrentFurRenderer.renderer.transform.lossyScale != tScale)
			{
				tPos = CurrentFurRenderer.renderer.transform.position;
				tRot = CurrentFurRenderer.renderer.transform.rotation;
				tScale = CurrentFurRenderer.renderer.transform.localScale;
				for (int k = 0; k < 128; k++)
				{
					tMatrices[k] = Matrix4x4.TRS(tPos, tRot, tScale);
				}
			}
			if (furDataProfiles == null || furDataProfiles.Length != mainRenderer.materials.Length)
			{
				List<XFurTemplate> list = new List<XFurTemplate>();
				for (int l = list.Count; l < mainRenderer.materials.Length; l++)
				{
					if (furDataProfiles != null && furDataProfiles.Length > l)
					{
						list.Add(furDataProfiles[l]);
					}
					else
					{
						list.Add(new XFurTemplate(withDefaults: true));
					}
				}
				furDataProfiles = list.ToArray();
			}
			if (skipRenderFrame || !CurrentFurRenderer.renderer.isVisible || !CurrentFurRenderer.renderer.enabled)
			{
				skipRenderFrame = false;
				return;
			}
			for (int m = 0; m < CurrentFurRenderer.materials.Length; m++)
			{
				if (!mainRenderer.isFurMaterial[m] || !furDataProfiles[m].FurStrandsAsset)
				{
					continue;
				}
				furBlocks[m].SetFloat("_XFurForceNonInstanced", FullForwardMode ? 1 : 0);
				if (!FullForwardMode)
				{
					Graphics.DrawMeshInstanced(fMesh, m, furDataProfiles[m].DoubleSided ? furDatabase.XFShellDoubleI : furDatabase.XFShellI, tMatrices, furDataProfiles[m].FurSamples, furBlocks[m], furDataProfiles[m].CastShadows ? ShadowCastingMode.On : ShadowCastingMode.Off, furDataProfiles[m].ReceiveShadows, base.gameObject.layer, null, furDataProfiles[m].ProbeUse ? LightProbeUsage.BlendProbes : LightProbeUsage.Off);
					continue;
				}
				for (int n = 0; n < furDataProfiles[m].FurSamples; n++)
				{
					furBlocks[m].SetFloat("_XFurCurrentPass", n);
					Graphics.DrawMesh(fMesh, tMatrices[m], furDataProfiles[m].DoubleSided ? furDatabase.XFShellDoubleF : furDatabase.XFShellF, base.gameObject.layer, null, m, furBlocks[m], furDataProfiles[m].CastShadows, furDataProfiles[m].ReceiveShadows, furDataProfiles[m].ProbeUse);
				}
			}
		}
		else
		{
			if (!furDatabase.BasicReady)
			{
				return;
			}
			Material[] array = new Material[CurrentFurRenderer.materials.Length];
			for (int num = 0; num < array.Length; num++)
			{
				array[num] = CurrentFurRenderer.materials[num];
			}
			for (int num2 = 0; num2 < CurrentFurRenderer.materials.Length; num2++)
			{
				if (mainRenderer.isFurMaterial[num2])
				{
					array[num2] = ((furDataProfiles[num2].FurSamples == 4) ? furDatabase.BasicShellsFour : furDatabase.BasicShellsEight);
					CurrentFurRenderer.renderer.SetPropertyBlock(furBlocks[num2], num2);
				}
				else
				{
					array[num2] = (CurrentFurRenderer.materials[num2] = CurrentFurRenderer.renderer.sharedMaterials[num2]);
				}
			}
			CurrentFurRenderer.renderer.sharedMaterials = array;
		}
	}

	private void LateUpdate()
	{
		RenderFur();
	}

	public void InitialSetup()
	{
		CleanupXFurData();
		if ((bool)mainRenderer.renderer && furDataProfiles.Length != mainRenderer.materials.Length)
		{
			furDataProfiles = new XFurTemplate[mainRenderer.materials.Length];
			for (int i = 0; i < furDataProfiles.Length; i++)
			{
				furDataProfiles[i] = new XFurTemplate(withDefaults: true);
			}
		}
		if (!randomModule)
		{
			randomModule = new XFurStudio2_Random();
			randomModule.Setup(this);
		}
		if (randomModule.Owner != this)
		{
			randomModule.Setup(this, update: true);
		}
		if (!lodModule)
		{
			lodModule = new XFurStudio2_LOD();
			lodModule.Setup(this);
		}
		if (lodModule.Owner != this)
		{
			lodModule.Setup(this, update: true);
		}
		if (!physicsModule)
		{
			physicsModule = new XFurStudio2_Physics();
			physicsModule.Setup(this);
		}
		if (physicsModule.Owner != this)
		{
			physicsModule.Setup(this, update: true);
		}
		if (!vfxModule)
		{
			vfxModule = new XFurStudio2_VFX();
			vfxModule.Setup(this);
		}
		if (vfxModule.Owner != this)
		{
			vfxModule.Setup(this, update: true);
		}
		if (!decalsModule)
		{
			decalsModule = new XFurStudio2_Decals();
			decalsModule.Setup(this);
		}
		if (decalsModule.Owner != this)
		{
			decalsModule.Setup(this, update: true);
		}
	}

	private void OnDisable()
	{
		if (!Application.isPlaying)
		{
			CleanupXFurData();
		}
		if ((bool)randomModule)
		{
			randomModule.Unload();
		}
		if ((bool)lodModule)
		{
			lodModule.Unload();
		}
		if ((bool)vfxModule)
		{
			vfxModule.Unload();
		}
		if ((bool)physicsModule)
		{
			physicsModule.Unload();
		}
		if ((bool)decalsModule)
		{
			decalsModule.Unload();
		}
	}

	private void OnDestroy()
	{
		CleanupXFurData();
		if ((bool)randomModule)
		{
			randomModule.Unload();
		}
		if ((bool)lodModule)
		{
			lodModule.Unload();
		}
		if ((bool)vfxModule)
		{
			vfxModule.Unload();
		}
		if ((bool)physicsModule)
		{
			physicsModule.Unload();
		}
		if ((bool)decalsModule)
		{
			decalsModule.Unload();
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	private void UnloadStaticResources()
	{
		if ((bool)randomModule && randomModule.enabled)
		{
			randomModule.UnloadResources();
		}
		if ((bool)lodModule && lodModule.enabled)
		{
			lodModule.UnloadResources();
		}
		if ((bool)vfxModule && vfxModule.enabled)
		{
			vfxModule.UnloadResources();
		}
		if ((bool)physicsModule)
		{
			physicsModule.UnloadResources();
		}
		if ((bool)decalsModule)
		{
			decalsModule.UnloadResources();
		}
	}

	private void CleanupXFurData()
	{
		for (int i = 0; i < FurDataProfiles.Length; i++)
		{
			if (FurDataProfiles[i].FurColorMap is RenderTexture)
			{
				RenderTexture.ReleaseTemporary((RenderTexture)FurDataProfiles[i].FurColorMap);
			}
			if (FurDataProfiles[i].FurColorVariation is RenderTexture)
			{
				RenderTexture.ReleaseTemporary((RenderTexture)FurDataProfiles[i].FurColorVariation);
			}
			if (FurDataProfiles[i].FurData0 is RenderTexture)
			{
				RenderTexture.ReleaseTemporary((RenderTexture)FurDataProfiles[i].FurData0);
			}
			if (FurDataProfiles[i].FurData1 is RenderTexture)
			{
				RenderTexture.ReleaseTemporary((RenderTexture)FurDataProfiles[i].FurData1);
			}
		}
	}

	public void SetFurDatabase(XFurStudioDatabase targetFurDatabase)
	{
		furDatabase = targetFurDatabase;
	}
}
