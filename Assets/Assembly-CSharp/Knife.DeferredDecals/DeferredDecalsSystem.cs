using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Knife.DeferredDecals;

[ExecuteInEditMode]
public class DeferredDecalsSystem : MonoBehaviour
{
	public enum TerrainDecalsType
	{
		None,
		OneTerrain,
		MultiTerrain
	}

	public class FloatValue
	{
		public float Value;
	}

	private Dictionary<Camera, CommandBuffer> m_Cameras = new Dictionary<Camera, CommandBuffer>();

	private Dictionary<Camera, CommandBuffer> m_CamerasSceneview = new Dictionary<Camera, CommandBuffer>();

	private Dictionary<Decal, bool> currentDecalsVisibility = new Dictionary<Decal, bool>();

	private Dictionary<Camera, RenderTexture> m_ExclusionMasks = new Dictionary<Camera, RenderTexture>();

	private CommandBuffer customRenderBuffer;

	private Plane[] cameraPlanes = new Plane[6];

	public bool LockRebuild;

	public TerrainDecalsType TerrainDecals;

	public int TerrainHeightMapSize = 1024;

	public bool UseExclusionMask;

	public LayerMask ExclusionMask;

	public bool FrustumCulling = true;

	public bool DistanceCulling = true;

	public float StartFadeDistance = 50f;

	public float FadeLength = 2f;

	public static bool DrawDecalGizmos = true;

	[SerializeField]
	private Mesh cubeMesh;

	private Mesh cubeMeshCopy;

	public Texture2D[] terrainsTextures;

	private TerrainData[] terrainsData;

	private ComputeBuffer terrainsDataBuffer;

	private HeightmapsCollector heightmapsCollector;

	private CommandBuffer copyHeightmapsBuffer;

	private Dictionary<Decal, FloatValue> lastSelectedDecals = new Dictionary<Decal, FloatValue>();

	private const float selectionDuration = 1f;

	private readonly AnimationCurve selectionFadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	private List<Decal> decalsToRemove = new List<Decal>();

	private double lastRenderTime;

	[SerializeField]
	private Shader specularSmoothnessBlitterShader;

	private Material specularSmoothnessBlitterMaterial;

	private static Material defaultDecalMaterial;

	private MaterialPropertyBlock instancedBlock;

	private Dictionary<(Material material, int sortingOrder, bool instancing, bool cameraInside), List<Decal>> decalsGrouped = new Dictionary<(Material, int, bool, bool), List<Decal>>();

	private Matrix4x4[] matrices = new Matrix4x4[1023];

	private Vector4[] tintArray = new Vector4[1023];

	private Vector4[] uvArray = new Vector4[1023];

	private RenderTargetIdentifier[] mrt0 = new RenderTargetIdentifier[3];

	private RenderTargetIdentifier[] mrt1 = new RenderTargetIdentifier[2];

	private readonly string cmdCustomRenderBufferName = "[Decal Master] Custom Render Buffer";

	private Shader depthShader;

	private RenderTexture exclusionMaskRenderTarget;

	private Camera exclusionCamera;

	private int uiLayerMask = 32;

	public Mesh CubeMesh
	{
		get
		{
			if (cubeMeshCopy == null)
			{
				CreateCubeMeshCopy();
			}
			return cubeMeshCopy;
		}
	}

	public static Material DefaultDecalMaterial
	{
		get
		{
			if (defaultDecalMaterial == null)
			{
				defaultDecalMaterial = Resources.Load<Material>("Knife/Deferred Decals/DefaultDecalMaterial");
			}
			return defaultDecalMaterial;
		}
	}

	public CommandBuffer CustomRenderBuffer
	{
		get
		{
			if (customRenderBuffer == null)
			{
				customRenderBuffer = new CommandBuffer();
				customRenderBuffer.name = cmdCustomRenderBufferName;
			}
			return customRenderBuffer;
		}
		set
		{
			customRenderBuffer = value;
		}
	}

	private void Start()
	{
		DeferredDecalsSystem[] array = UnityEngine.Object.FindObjectsOfType<DeferredDecalsSystem>();
		if (array.Length > 1)
		{
			Debug.LogError("Must be only one deferred decals system");
			Disable();
		}
	}

	private void OnEnable()
	{
		Enable();
	}

	private void OnDisable()
	{
		Disable();
	}

	public void Enable()
	{
		uiLayerMask = 1 << LayerMask.NameToLayer("UI");
		specularSmoothnessBlitterShader = Resources.Load<Shader>("Knife/Deferred Decals/SpecSmoothnessBlitter");
		specularSmoothnessBlitterMaterial = new Material(specularSmoothnessBlitterShader);
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(Render));
		instancedBlock = new MaterialPropertyBlock();
		depthShader = Resources.Load<Shader>("Knife/Deferred Decals/DepthToTarget");
		if (exclusionCamera != null)
		{
			UnityEngine.Object.DestroyImmediate(exclusionCamera.gameObject);
		}
		exclusionCamera = new GameObject("Exclusion camera", typeof(Camera)).GetComponent<Camera>();
		exclusionCamera.gameObject.hideFlags = HideFlags.HideAndDontSave;
		exclusionCamera.enabled = false;
		exclusionCamera.AddCommandBuffer(CameraEvent.AfterEverything, CustomRenderBuffer);
		CustomRendererManager.instance.SetRenderBuffer(CustomRenderBuffer, new Material(depthShader));
	}

	private void CreateCubeMeshCopy()
	{
		cubeMeshCopy = UnityEngine.Object.Instantiate(cubeMesh);
		Vector3[] vertices = cubeMeshCopy.vertices;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] += Vector3.up * -0.5f;
		}
		cubeMeshCopy.vertices = vertices;
		cubeMeshCopy.UploadMeshData(markNoLongerReadable: true);
	}

	public void Disable()
	{
		if (specularSmoothnessBlitterMaterial != null)
		{
			UnityEngine.Object.DestroyImmediate(specularSmoothnessBlitterMaterial, allowDestroyingAssets: true);
		}
		foreach (KeyValuePair<Camera, CommandBuffer> camera in m_Cameras)
		{
			if (!(camera.Key == null))
			{
				camera.Key.RemoveCommandBuffer(CameraEvent.BeforeReflections, camera.Value);
			}
		}
		foreach (KeyValuePair<Camera, CommandBuffer> item in m_CamerasSceneview)
		{
			if (!(item.Key == null))
			{
				item.Key.RemoveCommandBuffer(CameraEvent.AfterLighting, item.Value);
			}
		}
		foreach (KeyValuePair<Camera, RenderTexture> exclusionMask in m_ExclusionMasks)
		{
			UnityEngine.Object.DestroyImmediate(exclusionMask.Value, allowDestroyingAssets: true);
		}
		m_ExclusionMasks.Clear();
		m_CamerasSceneview.Clear();
		m_Cameras.Clear();
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(Render));
	}

	public void Render(Camera camera)
	{
		if (!camera || (camera.cameraType != CameraType.SceneView && (camera.cullingMask & uiLayerMask) != 0))
		{
			return;
		}
		CommandBuffer commandBuffer = null;
		if (m_Cameras.ContainsKey(camera))
		{
			commandBuffer = m_Cameras[camera];
			if (LockRebuild)
			{
				return;
			}
			commandBuffer.Clear();
		}
		else
		{
			commandBuffer = new CommandBuffer();
			commandBuffer.name = "Deferred decals";
			m_Cameras[camera] = commandBuffer;
			CommandBuffer[] commandBuffers = camera.GetCommandBuffers(CameraEvent.BeforeReflections);
			for (int i = 0; i < commandBuffers.Length; i++)
			{
				if (commandBuffers[i].name.Equals("Deferred decals"))
				{
					camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, commandBuffers[i]);
				}
			}
			camera.AddCommandBuffer(CameraEvent.BeforeReflections, commandBuffer);
		}
		if (UseExclusionMask)
		{
			if (!m_ExclusionMasks.TryGetValue(camera, out exclusionMaskRenderTarget))
			{
				exclusionMaskRenderTarget = new RenderTexture(camera.pixelWidth, camera.pixelHeight, 16, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
				exclusionMaskRenderTarget.filterMode = FilterMode.Point;
				exclusionMaskRenderTarget.Create();
				exclusionMaskRenderTarget.name = "Exclusion Mask for camera " + camera.name;
				m_ExclusionMasks.Add(camera, exclusionMaskRenderTarget);
			}
			if (exclusionMaskRenderTarget != null && (camera.pixelWidth != exclusionMaskRenderTarget.width || camera.pixelHeight != exclusionMaskRenderTarget.height))
			{
				m_ExclusionMasks.Remove(camera);
				UnityEngine.Object.DestroyImmediate(exclusionMaskRenderTarget, allowDestroyingAssets: true);
				exclusionMaskRenderTarget = new RenderTexture(camera.pixelWidth, camera.pixelHeight, 16, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear);
				exclusionMaskRenderTarget.filterMode = FilterMode.Point;
				exclusionMaskRenderTarget.Create();
				exclusionMaskRenderTarget.name = "Exclusion Mask for camera " + camera.name;
				m_ExclusionMasks.Add(camera, exclusionMaskRenderTarget);
			}
			exclusionCamera.CopyFrom(camera);
			exclusionCamera.depth = camera.depth - 0.01f;
			exclusionCamera.transform.position = camera.transform.position;
			exclusionCamera.transform.rotation = camera.transform.rotation;
			exclusionCamera.cullingMask = ExclusionMask;
			exclusionCamera.targetTexture = exclusionMaskRenderTarget;
			exclusionCamera.renderingPath = RenderingPath.Forward;
			exclusionCamera.clearFlags = CameraClearFlags.Color;
			exclusionCamera.backgroundColor = Color.clear;
			exclusionCamera.RenderWithShader(depthShader, "RenderType");
			commandBuffer.EnableShaderKeyword("EXCLUSIONMASK");
			commandBuffer.SetGlobalTexture("_ExclusionMask", exclusionMaskRenderTarget);
		}
		else
		{
			commandBuffer.DisableShaderKeyword("EXCLUSIONMASK");
		}
		bool flag = camera.cameraType == CameraType.SceneView;
		CommandBuffer commandBuffer2 = null;
		if (m_CamerasSceneview.ContainsKey(camera))
		{
			commandBuffer2 = m_CamerasSceneview[camera];
			commandBuffer2.Clear();
		}
		else if (flag)
		{
			commandBuffer2 = new CommandBuffer();
			commandBuffer2.name = "Deferred decals selection";
			m_CamerasSceneview[camera] = commandBuffer2;
			CommandBuffer[] commandBuffers2 = camera.GetCommandBuffers(CameraEvent.AfterLighting);
			for (int j = 0; j < commandBuffers2.Length; j++)
			{
				if (commandBuffers2[j].name.Equals("Deferred decals selection"))
				{
					camera.RemoveCommandBuffer(CameraEvent.AfterLighting, commandBuffers2[j]);
				}
			}
			camera.AddCommandBuffer(CameraEvent.AfterLighting, commandBuffer2);
		}
		GeometryUtility.CalculateFrustumPlanes(camera, cameraPlanes);
		currentDecalsVisibility.Clear();
		DeferredDecalsManager instance = DeferredDecalsManager.instance;
		if (FrustumCulling)
		{
			foreach (Decal decal in instance.m_Decals)
			{
				if (!(decal == null))
				{
					SetupBounds(decal);
					bool value = IsBoundsVisible(cameraPlanes, decal.Bounds);
					currentDecalsVisibility.Add(decal, value);
				}
			}
		}
		else
		{
			foreach (Decal decal2 in instance.m_Decals)
			{
				if (!(decal2 == null))
				{
					currentDecalsVisibility.Add(decal2, value: true);
				}
			}
		}
		BuiltinRenderTextureType builtinRenderTextureType = (camera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3);
		int num = Shader.PropertyToID("_NormalsCopy");
		commandBuffer.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		commandBuffer.Blit(BuiltinRenderTextureType.GBuffer2, num);
		int num2 = Shader.PropertyToID("_SpecularTarget");
		commandBuffer.GetTemporaryRT(num2, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		commandBuffer.Blit(BuiltinRenderTextureType.GBuffer1, num2);
		int num3 = Shader.PropertyToID("_SmoothnessTarget");
		commandBuffer.GetTemporaryRT(num3, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		commandBuffer.Blit(BuiltinRenderTextureType.GBuffer1, num3, specularSmoothnessBlitterMaterial, 0);
		int num4 = Shader.PropertyToID("_CameraTargetCopy");
		commandBuffer.GetTemporaryRT(num4, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		commandBuffer.Blit(builtinRenderTextureType, num4);
		instancedBlock.Clear();
		List<Decal> decals = instance.m_Decals;
		foreach (KeyValuePair<(Material, int, bool, bool), List<Decal>> item in decalsGrouped)
		{
			ListPool<Decal>.Release(item.Value);
		}
		decalsGrouped.Clear();
		Vector3 position = camera.transform.position;
		bool flag2 = false;
		Vector3 position2 = camera.transform.position;
		foreach (Decal item2 in decals)
		{
			if (!currentDecalsVisibility[item2])
			{
				continue;
			}
			if (DistanceCulling)
			{
				float num5 = Vector3.Distance(position, item2.transform.position);
				if (num5 >= StartFadeDistance + FadeLength)
				{
					continue;
				}
				float num6 = Mathf.InverseLerp(StartFadeDistance, StartFadeDistance + FadeLength, num5);
				item2.DistanceFade = 1f - num6;
			}
			else
			{
				item2.DistanceFade = 1f;
			}
			flag2 = IsPointInsideDecal(item2.transform, position2);
			(Material, int, bool, bool) key = (item2.DecalMaterial, item2.SortingOrder, item2.DecalMaterial.enableInstancing, flag2);
			if (!decalsGrouped.TryGetValue(key, out var value2))
			{
				value2 = ListPool<Decal>.Claim();
				decalsGrouped.Add(key, value2);
			}
			value2.Add(item2);
		}
		mrt0[0] = BuiltinRenderTextureType.GBuffer0;
		mrt0[1] = BuiltinRenderTextureType.GBuffer2;
		mrt0[2] = builtinRenderTextureType;
		commandBuffer.SetRenderTarget(mrt0, BuiltinRenderTextureType.CameraTarget);
		Vector4 value3 = new Vector4(1f, 1f, 0f, 0f);
		foreach (KeyValuePair<(Material, int, bool, bool), List<Decal>> item3 in decalsGrouped)
		{
			List<Decal> value4 = item3.Value;
			int shaderPass = (item3.Key.Item4 ? 3 : 0);
			if (item3.Key.Item3)
			{
				commandBuffer.SetGlobalColor("_NotInstancedColor", Color.white);
				commandBuffer.SetGlobalVector("_NotInstancedUV", value3);
				int num7 = 1 + Mathf.FloorToInt(value4.Count / 1024);
				for (int k = 0; k < num7; k++)
				{
					int num8 = Mathf.Min(1023, value4.Count);
					for (int l = 0; l < num8; l++)
					{
						tintArray[l] = value4[l].InstancedColor;
						tintArray[l].w *= value4[l].Fade * value4[l].DistanceFade;
						uvArray[l] = value4[l].UV;
						matrices[l] = value4[l].transform.localToWorldMatrix;
					}
					if (num8 > 0)
					{
						instancedBlock.SetVectorArray("_Tint", tintArray);
						instancedBlock.SetVectorArray("_UV", uvArray);
						commandBuffer.DrawMeshInstanced(CubeMesh, 0, item3.Key.Item1, shaderPass, matrices, num8, instancedBlock);
					}
				}
				continue;
			}
			foreach (Decal item4 in value4)
			{
				Color instancedColor = item4.InstancedColor;
				instancedColor.a *= item4.Fade * item4.DistanceFade;
				commandBuffer.SetGlobalColor("_NotInstancedColor", instancedColor);
				Vector4 uV = item4.UV;
				commandBuffer.SetGlobalVector("_NotInstancedUV", uV);
				commandBuffer.DrawMesh(CubeMesh, item4.transform.localToWorldMatrix, item4.DecalMaterial, 0, shaderPass);
			}
		}
		mrt1[0] = num2;
		mrt1[1] = num3;
		commandBuffer.SetRenderTarget(mrt1, BuiltinRenderTextureType.CameraTarget);
		foreach (KeyValuePair<(Material, int, bool, bool), List<Decal>> item5 in decalsGrouped)
		{
			List<Decal> value5 = item5.Value;
			int num9 = (item5.Key.Item4 ? 3 : 0);
			if (item5.Key.Item3)
			{
				commandBuffer.SetGlobalColor("_NotInstancedColor", Color.white);
				commandBuffer.SetGlobalVector("_NotInstancedUV", value3);
				int num10 = 1 + Mathf.FloorToInt(value5.Count / 1024);
				for (int m = 0; m < num10; m++)
				{
					int num11 = Mathf.Min(1023, value5.Count);
					for (int n = 0; n < num11; n++)
					{
						tintArray[n] = value5[n].InstancedColor;
						tintArray[n].w *= value5[n].Fade;
						uvArray[n] = value5[n].UV;
						matrices[n] = value5[n].transform.localToWorldMatrix;
					}
					if (num11 > 0)
					{
						instancedBlock.SetVectorArray("_Tint", tintArray);
						instancedBlock.SetVectorArray("_UV", uvArray);
						commandBuffer.DrawMeshInstanced(CubeMesh, 0, item5.Key.Item1, 2 + num9, matrices, num11, instancedBlock);
					}
				}
				continue;
			}
			foreach (Decal item6 in value5)
			{
				Color instancedColor = item6.InstancedColor;
				instancedColor.a *= item6.Fade;
				commandBuffer.SetGlobalColor("_NotInstancedColor", instancedColor);
				Vector4 uV = item6.UV;
				commandBuffer.SetGlobalVector("_NotInstancedUV", uV);
				commandBuffer.DrawMesh(CubeMesh, item6.transform.localToWorldMatrix, item6.DecalMaterial, 0, 2 + num9);
			}
		}
		commandBuffer.SetGlobalTexture("_Alpha", num3);
		commandBuffer.Blit(num2, BuiltinRenderTextureType.GBuffer1, specularSmoothnessBlitterMaterial, 1);
		if (TerrainDecals == TerrainDecalsType.MultiTerrain)
		{
			foreach (Decal decal3 in instance.m_Decals)
			{
				decal3.DecalMaterial.EnableKeyword("MULTI_TERRAIN_DECAL");
			}
		}
		else
		{
			foreach (Decal decal4 in instance.m_Decals)
			{
				decal4.DecalMaterial.DisableKeyword("MULTI_TERRAIN_DECAL");
			}
		}
		if (TerrainDecals == TerrainDecalsType.None || Terrain.activeTerrains == null || Terrain.activeTerrains.Length == 0)
		{
			foreach (Decal decal5 in instance.m_Decals)
			{
				decal5.DecalMaterial.EnableKeyword("NO_TERRAIN");
			}
		}
		else
		{
			foreach (Decal decal6 in instance.m_Decals)
			{
				decal6.DecalMaterial.DisableKeyword("NO_TERRAIN");
			}
		}
		if (TerrainDecals != 0)
		{
			if (TerrainDecals == TerrainDecalsType.OneTerrain)
			{
				Terrain activeTerrain = Terrain.activeTerrain;
				activeTerrain.drawHeightmap = true;
				Shader.SetGlobalMatrix("_World2Terrain", activeTerrain.transform.worldToLocalMatrix);
				Shader.SetGlobalTexture("_TerrainHeightMap", activeTerrain.terrainData.heightmapTexture);
				Shader.SetGlobalVector("_TerrainSize", activeTerrain.terrainData.size);
			}
			else if (TerrainDecals == TerrainDecalsType.MultiTerrain)
			{
				Terrain[] activeTerrains = Terrain.activeTerrains;
				if (copyHeightmapsBuffer == null)
				{
					CopyHeightmaps();
				}
				terrainsDataBuffer.SetData(terrainsData);
				SetupToShaders();
			}
		}
		commandBuffer.ReleaseTemporaryRT(num);
		commandBuffer.ReleaseTemporaryRT(num2);
		commandBuffer2?.ReleaseTemporaryRT(num);
	}

	[ContextMenu("Copy terrains heightmaps")]
	public void CopyHeightmaps()
	{
		Terrain[] activeTerrains = Terrain.activeTerrains;
		if (terrainsTextures != null)
		{
			DestroyTextures();
		}
		if (terrainsTextures == null)
		{
			terrainsTextures = new Texture2D[activeTerrains.Length];
		}
		for (int i = 0; i < activeTerrains.Length; i++)
		{
			activeTerrains[i].drawHeightmap = true;
			if (terrainsTextures[i] == null)
			{
				terrainsTextures[i] = new Texture2D(TerrainHeightMapSize, TerrainHeightMapSize, TextureFormat.RFloat, mipChain: false);
			}
		}
		if (terrainsData == null || terrainsData.Length != activeTerrains.Length)
		{
			terrainsData = new TerrainData[activeTerrains.Length];
		}
		if (terrainsDataBuffer != null && terrainsDataBuffer.count != activeTerrains.Length)
		{
			terrainsDataBuffer.Dispose();
			terrainsDataBuffer = null;
		}
		if (terrainsDataBuffer == null)
		{
			terrainsDataBuffer = new ComputeBuffer(activeTerrains.Length, TerrainData.Size);
		}
		if (heightmapsCollector != null && heightmapsCollector.RequiredSizeX != TerrainHeightMapSize)
		{
			heightmapsCollector.Resize(TerrainHeightMapSize, TerrainHeightMapSize);
		}
		else if (heightmapsCollector == null)
		{
			heightmapsCollector = new HeightmapsCollector(TerrainHeightMapSize, TerrainHeightMapSize);
		}
		if (copyHeightmapsBuffer == null)
		{
			copyHeightmapsBuffer = new CommandBuffer();
		}
		copyHeightmapsBuffer.Clear();
		heightmapsCollector.ClearTexturesList();
		for (int j = 0; j < activeTerrains.Length; j++)
		{
			CopyTerrainHeightToTexture(activeTerrains[j], terrainsTextures[j]);
			terrainsData[j].terrainSize = activeTerrains[j].terrainData.size;
			terrainsData[j].heightmapIndex = j;
			terrainsData[j].world2Terrain = activeTerrains[j].transform.worldToLocalMatrix;
			heightmapsCollector.AddTexture(terrainsTextures[j]);
		}
		Graphics.ExecuteCommandBuffer(copyHeightmapsBuffer);
		heightmapsCollector.Generate();
		terrainsDataBuffer.SetData(terrainsData);
		SetupToShaders();
	}

	private void CopyTerrainHeightToTexture(Terrain terrain, Texture2D targetTexture)
	{
		float num = terrain.terrainData.size.x / (float)targetTexture.width;
		float num2 = terrain.terrainData.size.z / (float)targetTexture.height;
		for (int i = 0; i < targetTexture.width; i++)
		{
			for (int j = 0; j < targetTexture.height; j++)
			{
				Vector3 position = new Vector3((float)i * num, 0f, (float)j * num2);
				position = terrain.transform.TransformPoint(position);
				float r = terrain.SampleHeight(position);
				targetTexture.SetPixel(i, j, new Color(r, 0f, 0f, 0f));
			}
		}
		targetTexture.Apply();
	}

	public void SetupToShaders()
	{
		Shader.SetGlobalBuffer("TerrainsDatas", terrainsDataBuffer);
		Shader.SetGlobalTexture("_TerrainsHeightMaps", heightmapsCollector.Texture);
		Shader.SetGlobalInt("TerrainsCount", terrainsDataBuffer.count);
	}

	private void DestroyTextures()
	{
		if (terrainsTextures != null)
		{
			for (int i = 0; i < terrainsTextures.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(terrainsTextures[i], allowDestroyingAssets: true);
			}
			terrainsTextures = null;
		}
	}

	public void SetupBounds(Decal decal)
	{
		if (!(decal == null))
		{
			decal.SetupBounds();
		}
	}

	public bool IsPointInsideDecal(Transform decalTransform, Vector3 point)
	{
		Vector3 vector = decalTransform.InverseTransformPoint(point);
		return vector.x > -0.5f && vector.x < 0.5f && vector.y > -1f && vector.y < 0f && vector.z > -0.5f && vector.z < 0.5f;
	}

	public bool IsBoundsVisible(Plane[] planes, Bounds bounds)
	{
		return GeometryUtility.TestPlanesAABB(planes, bounds);
	}
}
