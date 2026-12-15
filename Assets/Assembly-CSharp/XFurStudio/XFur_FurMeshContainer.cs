using System;
using UnityEngine;

namespace XFurStudio;

[Serializable]
public class XFur_FurMeshContainer
{
	public Mesh originalMesh;

	public Mesh[] furMeshes = new Mesh[1];

	public XFur_ShadowMeshData[] shadowMeshes = new XFur_ShadowMeshData[0];

	public int[] furVertices = new int[0];

	public string XFurVersion;
}
