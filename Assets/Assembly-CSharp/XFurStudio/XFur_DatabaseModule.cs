using System.Collections.Generic;
using UnityEngine;

namespace XFurStudio;

[CreateAssetMenu(menuName = "XFur Studio/XFur Modules/Database Asset")]
public class XFur_DatabaseModule : ScriptableObject
{
	public Shader[] highQualityShaders = new Shader[0];

	public Shader[] lowQualityShaders = new Shader[0];

	public Shader DynamicShellShader;

	public Shader DynamicShellSkin;

	public Texture2D[] furNoiseMaps = new Texture2D[0];

	public XFur_FurMeshContainer[] meshData = new XFur_FurMeshContainer[0];

	public string XFurVersion = "v1.25";

	public Texture2D bumpEmpty;

	public int XFur_ContainsMeshData(Mesh originalMesh)
	{
		int result = -1;
		for (int i = 0; i < meshData.Length; i++)
		{
			if (meshData[i].originalMesh == originalMesh)
			{
				return i;
			}
		}
		return result;
	}

	public int XFur_ContainsMeshData(int index)
	{
		int result = -1;
		if (index > 0 && index < meshData.Length)
		{
			result = index;
		}
		return result;
	}

	public void XFur_AddBaseMeshData(Mesh originalMesh, Mesh patchedMesh, int[] furVertices, string version)
	{
		int num = XFur_ContainsMeshData(originalMesh);
		List<XFur_FurMeshContainer> list = new List<XFur_FurMeshContainer>(meshData);
		if (num == -1)
		{
			XFur_FurMeshContainer xFur_FurMeshContainer = new XFur_FurMeshContainer();
			xFur_FurMeshContainer.originalMesh = originalMesh;
			xFur_FurMeshContainer.XFurVersion = version;
			xFur_FurMeshContainer.shadowMeshes = new XFur_ShadowMeshData[originalMesh.subMeshCount];
			List<Mesh> list2 = new List<Mesh>();
			list2.Add(patchedMesh);
			xFur_FurMeshContainer.furMeshes = list2.ToArray();
			list.Add(xFur_FurMeshContainer);
			meshData = list.ToArray();
			xFur_FurMeshContainer.furVertices = furVertices;
			patchedMesh.name = originalMesh.name + "_XFMSH_PATCHED";
		}
		else
		{
			meshData[num].originalMesh = originalMesh;
			if ((bool)meshData[num].furMeshes[0])
			{
				Object.DestroyImmediate(meshData[num].furMeshes[0], allowDestroyingAssets: true);
			}
			meshData[num].furMeshes[0] = patchedMesh;
			meshData[num].furVertices = furVertices;
			patchedMesh.name = originalMesh.name + "_XFMSH_PATCHED";
		}
	}

	public void XFur_AddShadowMeshData(Mesh originalMesh, Mesh shadowMesh, int materialIndex)
	{
		int num = XFur_ContainsMeshData(originalMesh);
		if (num != -1)
		{
			List<Mesh> list = new List<Mesh>(meshData[num].shadowMeshes[materialIndex].shadowMeshes);
			list.Add(shadowMesh);
			shadowMesh.name = originalMesh.name + "_XFMSH_SHELLS";
			meshData[num].shadowMeshes[materialIndex].shadowMeshes = list.ToArray();
		}
	}

	public Mesh XFur_GetPatchedMesh(Mesh originalMesh)
	{
		int num = XFur_ContainsMeshData(originalMesh);
		return (num == -1) ? null : meshData[num].furMeshes[0];
	}

	public Mesh XFur_GetPatchedMesh(int index)
	{
		return (index < 0 || index > meshData.Length - 1) ? null : meshData[index].furMeshes[0];
	}

	public void XFur_GetOriginalMesh(Mesh derivativeMesh, ref SkinnedMeshRenderer renderer)
	{
	}

	public bool XFur_GetShadowMesh(Mesh originalMesh, int materialIndex, SkinnedMeshRenderer[] renderers)
	{
		int num = XFur_ContainsMeshData(originalMesh);
		if (num != -1 && meshData[num].shadowMeshes[materialIndex].shadowMeshes.Length != 0)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].sharedMesh = meshData[num].shadowMeshes[materialIndex].shadowMeshes[i];
			}
			return true;
		}
		return false;
	}

	public bool XFur_GetShadowMesh(Mesh originalMesh, int materialIndex, MeshFilter[] renderers)
	{
		int num = XFur_ContainsMeshData(originalMesh);
		if (num != -1 && meshData[num].shadowMeshes[materialIndex].shadowMeshes.Length != 0)
		{
			for (int i = 0; i < renderers.Length; i++)
			{
				renderers[i].sharedMesh = meshData[num].shadowMeshes[materialIndex].shadowMeshes[0];
			}
			return true;
		}
		return false;
	}

	public void XFur_DeleteMeshData(int index)
	{
		List<XFur_FurMeshContainer> list = new List<XFur_FurMeshContainer>(meshData);
		for (int i = 0; i < meshData[index].furMeshes.Length; i++)
		{
			Object.DestroyImmediate(meshData[index].furMeshes[i], allowDestroyingAssets: true);
		}
		for (int j = 0; j < meshData[index].shadowMeshes.Length; j++)
		{
			if (meshData[index].shadowMeshes[j] != null)
			{
				for (int k = 0; k < meshData[index].shadowMeshes[j].shadowMeshes.Length; k++)
				{
					Object.DestroyImmediate(meshData[index].shadowMeshes[j].shadowMeshes[k], allowDestroyingAssets: true);
				}
			}
		}
		list.RemoveAt(index);
		meshData = list.ToArray();
	}
}
