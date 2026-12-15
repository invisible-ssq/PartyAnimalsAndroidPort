using System;
using UnityEngine;

namespace XFurStudio2;

[Serializable]
public struct XFurRendererData
{
	public Renderer renderer;

	public Material[] materials;

	public Mesh originalMesh;

	public bool brokenData;

	public bool[] isFurMaterial;

	public bool isLOD;

	public int[] furProfiles;

	public void AssignRenderer(Renderer rend)
	{
		isLOD = false;
		renderer = rend;
		if (!rend)
		{
			materials = new Material[0];
			originalMesh = null;
			return;
		}
		materials = rend.sharedMaterials;
		bool[] array = new bool[materials.Length];
		if (isFurMaterial != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (isFurMaterial.Length > i)
				{
					array[i] = isFurMaterial[i];
				}
			}
		}
		isFurMaterial = array;
		int[] array2 = new int[materials.Length];
		if (furProfiles != null)
		{
			for (int j = 0; j < array2.Length; j++)
			{
				if (furProfiles.Length > j)
				{
					array2[j] = furProfiles[j];
				}
			}
		}
		else
		{
			furProfiles = new int[rend.sharedMaterials.Length];
		}
		if (!isLOD)
		{
			for (int k = 0; k < furProfiles.Length; k++)
			{
				furProfiles[k] = -1;
			}
		}
		furProfiles = array2;
		if (rend.GetType() == typeof(SkinnedMeshRenderer))
		{
			originalMesh = ((SkinnedMeshRenderer)rend).sharedMesh;
		}
		else if (rend.GetType() == typeof(MeshRenderer))
		{
			originalMesh = rend.GetComponent<MeshFilter>().sharedMesh;
		}
	}
}
