using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFSurface
{
	[HideInInspector]
	public bool needNewMat;

	public Material innerMaterial;

	public float mappingScale;

	public RFSurface()
	{
		innerMaterial = null;
		mappingScale = 0.1f;
		needNewMat = false;
	}

	public void CopyFrom(RFSurface interior)
	{
		innerMaterial = interior.innerMaterial;
		mappingScale = interior.mappingScale;
		needNewMat = interior.needNewMat;
	}

	public static void SetMaterial(MeshRenderer rendSrc, RFSurface surfSrc, MeshRenderer rendTarg, MeshFilter mfTarg, RFSurface surfTarg = null)
	{
		if (!surfSrc.needNewMat && surfSrc.innerMaterial != null)
		{
			Material[] sharedMaterials = rendSrc.sharedMaterials;
			if (mfTarg.sharedMesh.subMeshCount == sharedMaterials.Length)
			{
				rendTarg.sharedMaterials = sharedMaterials;
				return;
			}
			if (surfTarg != null)
			{
				surfTarg.needNewMat = true;
			}
			int num = sharedMaterials.Length + 1;
			sharedMaterials = new Material[num];
			for (int i = 0; i < rendSrc.sharedMaterials.Length; i++)
			{
				sharedMaterials[i] = rendSrc.sharedMaterials[i];
			}
			sharedMaterials[sharedMaterials.Length - 1] = surfSrc.innerMaterial;
			rendTarg.sharedMaterials = sharedMaterials;
		}
		else
		{
			rendTarg.sharedMaterials = rendSrc.sharedMaterials;
		}
	}

	public static void MultiMaterial(RFSurface surface, RayfireShatter shatter, List<MeshRenderer> fragRends, List<MeshFilter> fragMeshes)
	{
		if (shatter.meshRenderer.materials.Length <= 1)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < shatter.meshRenderer.materials.Length; i++)
		{
			if (shatter.meshRenderer.materials[i] == surface.innerMaterial)
			{
				num = i;
			}
		}
		if (num < 0)
		{
			num = shatter.meshFilter.sharedMesh.subMeshCount + 1;
		}
		for (int j = 0; j < fragMeshes.Count; j++)
		{
			if (fragMeshes[j].sharedMesh.subMeshCount < fragRends[j].materials.Length)
			{
			}
		}
	}
}
