using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class OceanGeometry : MonoBehaviour
{
	private class Element
	{
		public Transform Transform;

		public MeshRenderer MeshRenderer;

		public Element(Transform transform, MeshRenderer meshRenderer)
		{
			Transform = transform;
			MeshRenderer = meshRenderer;
		}
	}

	[Flags]
	private enum Seams
	{
		None = 0,
		Left = 1,
		Right = 2,
		Top = 4,
		Bottom = 8,
		All = 0xF
	}

	[SerializeField]
	private WavesGenerator wavesGenerator;

	[SerializeField]
	private Transform viewer;

	[SerializeField]
	private Material oceanMaterial;

	[SerializeField]
	private bool updateMaterialProperties;

	[SerializeField]
	private bool showMaterialLods;

	[SerializeField]
	private float lengthScale = 10f;

	[SerializeField]
	[Range(1f, 40f)]
	private int vertexDensity = 30;

	[SerializeField]
	[Range(0f, 8f)]
	private int clipLevels = 8;

	[SerializeField]
	[Range(0f, 100f)]
	private float skirtSize = 50f;

	private List<Element> rings = new List<Element>();

	private List<Element> trims = new List<Element>();

	private Element center;

	private Element skirt;

	private Quaternion[] trimRotations;

	private int previousVertexDensity;

	private float previousSkirtSize;

	private Material[] materials;

	private void Start()
	{
		if (viewer == null)
		{
			viewer = Camera.main.transform;
		}
		oceanMaterial.SetTexture("_Displacement_c0", wavesGenerator.cascade0.Displacement);
		oceanMaterial.SetTexture("_Derivatives_c0", wavesGenerator.cascade0.Derivatives);
		oceanMaterial.SetTexture("_Turbulence_c0", wavesGenerator.cascade0.Turbulence);
		oceanMaterial.SetTexture("_Displacement_c1", wavesGenerator.cascade1.Displacement);
		oceanMaterial.SetTexture("_Derivatives_c1", wavesGenerator.cascade1.Derivatives);
		oceanMaterial.SetTexture("_Turbulence_c1", wavesGenerator.cascade1.Turbulence);
		oceanMaterial.SetTexture("_Displacement_c2", wavesGenerator.cascade2.Displacement);
		oceanMaterial.SetTexture("_Derivatives_c2", wavesGenerator.cascade2.Derivatives);
		oceanMaterial.SetTexture("_Turbulence_c2", wavesGenerator.cascade2.Turbulence);
		materials = new Material[3];
		materials[0] = new Material(oceanMaterial);
		materials[0].EnableKeyword("CLOSE");
		materials[1] = new Material(oceanMaterial);
		materials[1].EnableKeyword("MID");
		materials[1].DisableKeyword("CLOSE");
		materials[2] = new Material(oceanMaterial);
		materials[2].DisableKeyword("MID");
		materials[2].DisableKeyword("CLOSE");
		trimRotations = new Quaternion[4]
		{
			Quaternion.AngleAxis(180f, Vector3.up),
			Quaternion.AngleAxis(90f, Vector3.up),
			Quaternion.AngleAxis(270f, Vector3.up),
			Quaternion.identity
		};
		InstantiateMeshes();
	}

	private void Update()
	{
		if (rings.Count != clipLevels || trims.Count != clipLevels || previousVertexDensity != vertexDensity || !Mathf.Approximately(previousSkirtSize, skirtSize))
		{
			InstantiateMeshes();
			previousVertexDensity = vertexDensity;
			previousSkirtSize = skirtSize;
		}
		UpdatePositions();
		UpdateMaterials();
	}

	private void UpdateMaterials()
	{
		if (updateMaterialProperties && !showMaterialLods)
		{
			for (int i = 0; i < 3; i++)
			{
				materials[i].CopyPropertiesFromMaterial(oceanMaterial);
			}
			materials[0].EnableKeyword("CLOSE");
			materials[1].EnableKeyword("MID");
			materials[1].DisableKeyword("CLOSE");
			materials[2].DisableKeyword("MID");
			materials[2].DisableKeyword("CLOSE");
		}
		if (showMaterialLods)
		{
			materials[0].SetColor("_Color", Color.red * 0.6f);
			materials[1].SetColor("_Color", Color.green * 0.6f);
			materials[2].SetColor("_Color", Color.blue * 0.6f);
		}
		int num = ActiveLodlevels();
		center.MeshRenderer.material = GetMaterial(clipLevels - num - 1);
		for (int j = 0; j < rings.Count; j++)
		{
			rings[j].MeshRenderer.material = GetMaterial(clipLevels - num + j);
			trims[j].MeshRenderer.material = GetMaterial(clipLevels - num + j);
		}
	}

	private Material GetMaterial(int lodLevel)
	{
		if (lodLevel - 2 <= 0)
		{
			return materials[0];
		}
		if (lodLevel - 2 <= 2)
		{
			return materials[1];
		}
		return materials[2];
	}

	private void UpdatePositions()
	{
		int num = GridSize();
		int num2 = ActiveLodlevels();
		float num3 = ClipLevelScale(-1, num2);
		Vector3 vector = Snap(viewer.position, num3 * 2f);
		center.Transform.position = vector + OffsetFromCenter(-1, num2);
		center.Transform.localScale = new Vector3(num3, 1f, num3);
		for (int i = 0; i < clipLevels; i++)
		{
			rings[i].Transform.gameObject.SetActive(i < num2);
			trims[i].Transform.gameObject.SetActive(i < num2);
			if (i < num2)
			{
				num3 = ClipLevelScale(i, num2);
				Vector3 vector2 = OffsetFromCenter(i, num2);
				Vector3 vector3 = Snap(viewer.position, num3 * 2f);
				Vector3 position = vector2 + vector3 + num3 * (float)(num - 1) / 2f * new Vector3(1f, 0f, 1f);
				int num4 = ((vector.x - vector3.x < float.Epsilon) ? 1 : 0);
				int num5 = ((vector.z - vector3.z < float.Epsilon) ? 1 : 0);
				position += (float)(num4 * (num + 1)) * num3 * Vector3.right;
				position += (float)(num5 * (num + 1)) * num3 * Vector3.forward;
				trims[i].Transform.position = position;
				trims[i].Transform.rotation = trimRotations[num4 + 2 * num5];
				trims[i].Transform.localScale = new Vector3(num3, 1f, num3);
				rings[i].Transform.position = vector3 + vector2;
				rings[i].Transform.localScale = new Vector3(num3, 1f, num3);
				vector = vector3;
			}
		}
		num3 = lengthScale * 2f * Mathf.Pow(2f, clipLevels);
		skirt.Transform.position = new Vector3(-1f, 0f, -1f) * num3 * (skirtSize + 0.5f - 0.5f / (float)GridSize()) + vector;
		skirt.Transform.localScale = new Vector3(num3, 1f, num3);
	}

	private int ActiveLodlevels()
	{
		return clipLevels - Mathf.Clamp((int)Mathf.Log((1.7f * Mathf.Abs(viewer.position.y) + 1f) / lengthScale, 2f), 0, clipLevels);
	}

	private float ClipLevelScale(int level, int activeLevels)
	{
		return lengthScale / (float)GridSize() * Mathf.Pow(2f, clipLevels - activeLevels + level + 1);
	}

	private Vector3 OffsetFromCenter(int level, int activeLevels)
	{
		return (Mathf.Pow(2f, clipLevels) + GeometricProgressionSum(2f, 2f, clipLevels - activeLevels + level + 1, clipLevels - 1)) * lengthScale / (float)GridSize() * (float)(GridSize() - 1) / 2f * new Vector3(-1f, 0f, -1f);
	}

	private float GeometricProgressionSum(float b0, float q, int n1, int n2)
	{
		return b0 / (1f - q) * (Mathf.Pow(q, n2) - Mathf.Pow(q, n1));
	}

	private int GridSize()
	{
		return 4 * vertexDensity + 1;
	}

	private Vector3 Snap(Vector3 coords, float scale)
	{
		if (coords.x >= 0f)
		{
			coords.x = Mathf.Floor(coords.x / scale) * scale;
		}
		else
		{
			coords.x = Mathf.Ceil((coords.x - scale + 1f) / scale) * scale;
		}
		if (coords.z < 0f)
		{
			coords.z = Mathf.Floor(coords.z / scale) * scale;
		}
		else
		{
			coords.z = Mathf.Ceil((coords.z - scale + 1f) / scale) * scale;
		}
		coords.y = 0f;
		return coords;
	}

	private void InstantiateMeshes()
	{
		Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
		foreach (Transform transform in componentsInChildren)
		{
			if (transform != base.transform)
			{
				UnityEngine.Object.Destroy(transform.gameObject);
			}
		}
		rings.Clear();
		trims.Clear();
		int num = GridSize();
		center = InstantiateElement("Center", CreatePlaneMesh(2 * num, 2 * num, 1f, Seams.All), materials[materials.Length - 1]);
		Mesh mesh = CreateRingMesh(num, 1f);
		Mesh mesh2 = CreateTrimMesh(num, 1f);
		for (int j = 0; j < clipLevels; j++)
		{
			rings.Add(InstantiateElement("Ring " + j, mesh, materials[materials.Length - 1]));
			trims.Add(InstantiateElement("Trim " + j, mesh2, materials[materials.Length - 1]));
		}
		skirt = InstantiateElement("Skirt", CreateSkirtMesh(num, skirtSize), materials[materials.Length - 1]);
	}

	private Element InstantiateElement(string name, Mesh mesh, Material mat)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = name;
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.mesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = true;
		meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.Camera;
		meshRenderer.material = mat;
		meshRenderer.allowOcclusionWhenDynamic = false;
		return new Element(gameObject.transform, meshRenderer);
	}

	private Mesh CreateSkirtMesh(int k, float outerBorderScale)
	{
		Mesh mesh = new Mesh();
		mesh.name = "Clipmap skirt";
		CombineInstance[] array = new CombineInstance[8];
		Mesh mesh2 = CreatePlaneMesh(1, 1, 1f);
		Mesh mesh3 = CreatePlaneMesh(k, 1, 1f);
		Mesh mesh4 = CreatePlaneMesh(1, k, 1f);
		Vector3 s = new Vector3(outerBorderScale, 1f, outerBorderScale);
		Vector3 s2 = new Vector3(1f / (float)k, 1f, outerBorderScale);
		Vector3 s3 = new Vector3(outerBorderScale, 1f, 1f / (float)k);
		array[0].transform = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, s);
		array[0].mesh = mesh2;
		array[1].transform = Matrix4x4.TRS(Vector3.right * outerBorderScale, Quaternion.identity, s2);
		array[1].mesh = mesh3;
		array[2].transform = Matrix4x4.TRS(Vector3.right * (outerBorderScale + 1f), Quaternion.identity, s);
		array[2].mesh = mesh2;
		array[3].transform = Matrix4x4.TRS(Vector3.forward * outerBorderScale, Quaternion.identity, s3);
		array[3].mesh = mesh4;
		array[4].transform = Matrix4x4.TRS(Vector3.right * (outerBorderScale + 1f) + Vector3.forward * outerBorderScale, Quaternion.identity, s3);
		array[4].mesh = mesh4;
		array[5].transform = Matrix4x4.TRS(Vector3.forward * (outerBorderScale + 1f), Quaternion.identity, s);
		array[5].mesh = mesh2;
		array[6].transform = Matrix4x4.TRS(Vector3.right * outerBorderScale + Vector3.forward * (outerBorderScale + 1f), Quaternion.identity, s2);
		array[6].mesh = mesh3;
		array[7].transform = Matrix4x4.TRS(Vector3.right * (outerBorderScale + 1f) + Vector3.forward * (outerBorderScale + 1f), Quaternion.identity, s);
		array[7].mesh = mesh2;
		mesh.CombineMeshes(array, mergeSubMeshes: true);
		return mesh;
	}

	private Mesh CreateTrimMesh(int k, float lengthScale)
	{
		Mesh mesh = new Mesh();
		mesh.name = "Clipmap trim";
		CombineInstance[] array = new CombineInstance[2];
		array[0].mesh = CreatePlaneMesh(k + 1, 1, lengthScale, Seams.None, 1);
		array[0].transform = Matrix4x4.TRS(new Vector3(-k - 1, 0f, -1f) * lengthScale, Quaternion.identity, Vector3.one);
		array[1].mesh = CreatePlaneMesh(1, k, lengthScale, Seams.None, 1);
		array[1].transform = Matrix4x4.TRS(new Vector3(-1f, 0f, -k - 1) * lengthScale, Quaternion.identity, Vector3.one);
		mesh.CombineMeshes(array, mergeSubMeshes: true);
		return mesh;
	}

	private Mesh CreateRingMesh(int k, float lengthScale)
	{
		Mesh mesh = new Mesh();
		mesh.name = "Clipmap ring";
		if ((2 * k + 1) * (2 * k + 1) >= 65536)
		{
			mesh.indexFormat = IndexFormat.UInt32;
		}
		CombineInstance[] array = new CombineInstance[4];
		array[0].mesh = CreatePlaneMesh(2 * k, (k - 1) / 2, lengthScale, Seams.Left | Seams.Right | Seams.Bottom);
		array[0].transform = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one);
		array[1].mesh = CreatePlaneMesh(2 * k, (k - 1) / 2, lengthScale, Seams.Left | Seams.Right | Seams.Top);
		array[1].transform = Matrix4x4.TRS(new Vector3(0f, 0f, k + 1 + (k - 1) / 2) * lengthScale, Quaternion.identity, Vector3.one);
		array[2].mesh = CreatePlaneMesh((k - 1) / 2, k + 1, lengthScale, Seams.Left);
		array[2].transform = Matrix4x4.TRS(new Vector3(0f, 0f, (k - 1) / 2) * lengthScale, Quaternion.identity, Vector3.one);
		array[3].mesh = CreatePlaneMesh((k - 1) / 2, k + 1, lengthScale, Seams.Right);
		array[3].transform = Matrix4x4.TRS(new Vector3(k + 1 + (k - 1) / 2, 0f, (k - 1) / 2) * lengthScale, Quaternion.identity, Vector3.one);
		mesh.CombineMeshes(array, mergeSubMeshes: true);
		return mesh;
	}

	private Mesh CreatePlaneMesh(int width, int height, float lengthScale, Seams seams = Seams.None, int trianglesShift = 0)
	{
		Mesh mesh = new Mesh();
		mesh.name = "Clipmap plane";
		if ((width + 1) * (height + 1) >= 65536)
		{
			mesh.indexFormat = IndexFormat.UInt32;
		}
		Vector3[] array = new Vector3[(width + 1) * (height + 1)];
		int[] array2 = new int[width * height * 2 * 3];
		Vector3[] array3 = new Vector3[(width + 1) * (height + 1)];
		for (int i = 0; i < height + 1; i++)
		{
			for (int j = 0; j < width + 1; j++)
			{
				int num = j;
				int num2 = i;
				if ((i == 0 && seams.HasFlag(Seams.Bottom)) || (i == height && seams.HasFlag(Seams.Top)))
				{
					num = num / 2 * 2;
				}
				if ((j == 0 && seams.HasFlag(Seams.Left)) || (j == width && seams.HasFlag(Seams.Right)))
				{
					num2 = num2 / 2 * 2;
				}
				array[j + i * (width + 1)] = new Vector3(num, 0f, num2) * lengthScale;
				array3[j + i * (width + 1)] = Vector3.up;
			}
		}
		int num3 = 0;
		for (int k = 0; k < height; k++)
		{
			for (int l = 0; l < width; l++)
			{
				int num4 = l + k * (width + 1);
				if ((k + l + trianglesShift) % 2 == 0)
				{
					array2[num3++] = num4;
					array2[num3++] = num4 + width + 1;
					array2[num3++] = num4 + width + 2;
					array2[num3++] = num4;
					array2[num3++] = num4 + width + 2;
					array2[num3++] = num4 + 1;
				}
				else
				{
					array2[num3++] = num4;
					array2[num3++] = num4 + width + 1;
					array2[num3++] = num4 + 1;
					array2[num3++] = num4 + 1;
					array2[num3++] = num4 + width + 1;
					array2[num3++] = num4 + width + 2;
				}
			}
		}
		mesh.vertices = array;
		mesh.triangles = array2;
		mesh.normals = array3;
		return mesh;
	}
}
