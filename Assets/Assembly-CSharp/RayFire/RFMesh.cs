using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFMesh
{
	public int[] triangles;

	public Vector2[] uv;

	public Vector3[] vertices;

	public RFMesh(Mesh mesh)
	{
		triangles = mesh.triangles;
		vertices = mesh.vertices;
		uv = mesh.uv;
	}

	public Mesh GetMesh()
	{
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.uv = uv;
		mesh.RecalculateNormals();
		mesh.RecalculateBounds();
		return mesh;
	}
}
