using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFTriangle
{
	public int id;

	public float area;

	public Vector3 normal;

	public Vector3 pos;

	public List<int> verts;

	public List<int> neibs;

	public RFTriangle(int Id, float Area, Vector3 Normal, Vector3 Pos, List<int> Verts)
	{
		id = Id;
		area = Area;
		normal = Normal;
		pos = Pos;
		verts = Verts;
		neibs = new List<int>();
	}

	public static List<RFTriangle> SetTriangles(Transform tm, MeshFilter mf)
	{
		Mesh sharedMesh = mf.sharedMesh;
		return GetTriangles(sharedMesh, tm);
	}

	public static List<RFTriangle> GetTriangles(Mesh mesh, Transform tm)
	{
		List<RFTriangle> list = new List<RFTriangle>();
		for (int i = 0; i < mesh.triangles.Length; i += 3)
		{
			int num = mesh.triangles[i];
			int num2 = mesh.triangles[i + 1];
			int num3 = mesh.triangles[i + 2];
			Vector3 vector = tm.TransformPoint(mesh.vertices[num]);
			Vector3 vector2 = tm.TransformPoint(mesh.vertices[num2]);
			Vector3 vector3 = tm.TransformPoint(mesh.vertices[num3]);
			float num4 = Vector3.Cross(vector - vector2, vector - vector3).magnitude * 0.5f;
			Vector3 vector4 = (vector + vector2 + vector3) / 3f;
			RFTriangle item = new RFTriangle(i / 3, num4, mesh.normals[num], vector4, new List<int> { num, num2, num3 });
			list.Add(item);
		}
		return list;
	}
}
