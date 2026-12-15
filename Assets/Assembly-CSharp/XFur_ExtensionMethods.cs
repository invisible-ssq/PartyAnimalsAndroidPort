using System.Collections.Generic;
using UnityEngine;

public static class XFur_ExtensionMethods
{
	private class Vertices
	{
		private List<Vector3> verts = null;

		private List<Vector4> tUV1 = new List<Vector4>();

		private List<Vector4> tUV2 = new List<Vector4>();

		private List<Vector4> tUV3 = new List<Vector4>();

		private List<Vector4> tUV4 = new List<Vector4>();

		private List<Vector4> uv1 = null;

		private List<Vector4> uv2 = null;

		private List<Vector4> uv3 = null;

		private List<Vector4> uv4 = null;

		private List<Vector3> normals = null;

		private List<Vector4> tangents = null;

		private List<Color32> colors = null;

		private List<BoneWeight> boneWeights = null;

		public Vertices()
		{
			verts = new List<Vector3>();
		}

		public Vertices(Mesh aMesh)
		{
			verts = CreateList(aMesh.vertices);
			aMesh.GetUVs(0, tUV1);
			aMesh.GetUVs(1, tUV2);
			aMesh.GetUVs(2, tUV3);
			aMesh.GetUVs(3, tUV4);
			uv1 = CreateList(tUV1.ToArray());
			uv2 = CreateList(tUV2.ToArray());
			uv3 = CreateList(tUV3.ToArray());
			uv4 = CreateList(tUV4.ToArray());
			normals = CreateList(aMesh.normals);
			tangents = CreateList(aMesh.tangents);
			colors = CreateList(aMesh.colors32);
			boneWeights = CreateList(aMesh.boneWeights);
		}

		private List<T> CreateList<T>(T[] aSource)
		{
			if (aSource == null || aSource.Length == 0)
			{
				return null;
			}
			return new List<T>(aSource);
		}

		private void Copy<T>(ref List<T> aDest, List<T> aSource, int aIndex)
		{
			if (aSource != null)
			{
				if (aDest == null)
				{
					aDest = new List<T>();
				}
				aDest.Add(aSource[aIndex]);
			}
		}

		public int Add(Vertices aOther, int aIndex)
		{
			int count = verts.Count;
			Copy(ref verts, aOther.verts, aIndex);
			Copy(ref uv1, aOther.uv1, aIndex);
			Copy(ref uv2, aOther.uv2, aIndex);
			Copy(ref uv3, aOther.uv3, aIndex);
			Copy(ref uv4, aOther.uv4, aIndex);
			Copy(ref normals, aOther.normals, aIndex);
			Copy(ref tangents, aOther.tangents, aIndex);
			Copy(ref colors, aOther.colors, aIndex);
			Copy(ref boneWeights, aOther.boneWeights, aIndex);
			return count;
		}

		public void AssignTo(Mesh aTarget)
		{
			aTarget.SetVertices(verts);
			if (uv1 != null)
			{
				aTarget.SetUVs(0, uv1);
			}
			if (uv2 != null)
			{
				aTarget.SetUVs(1, uv2);
			}
			if (uv3 != null)
			{
				aTarget.SetUVs(2, uv3);
			}
			if (uv4 != null)
			{
				aTarget.SetUVs(3, uv4);
			}
			if (normals != null)
			{
				aTarget.SetNormals(normals);
			}
			if (tangents != null)
			{
				aTarget.SetTangents(tangents);
			}
			if (colors != null)
			{
				aTarget.SetColors(colors);
			}
			if (boneWeights != null)
			{
				aTarget.boneWeights = boneWeights.ToArray();
			}
		}
	}

	public static Mesh GetSubmesh(this Mesh aMesh, int aSubMeshIndex)
	{
		if (aSubMeshIndex < 0 || aSubMeshIndex >= aMesh.subMeshCount)
		{
			return null;
		}
		int[] triangles = aMesh.GetTriangles(aSubMeshIndex);
		Vertices aOther = new Vertices(aMesh);
		Vertices vertices = new Vertices();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] array = new int[triangles.Length];
		for (int i = 0; i < triangles.Length; i++)
		{
			int num = triangles[i];
			if (!dictionary.TryGetValue(num, out var value))
			{
				value = vertices.Add(aOther, num);
				dictionary.Add(num, value);
			}
			array[i] = value;
		}
		Mesh mesh = new Mesh();
		vertices.AssignTo(mesh);
		mesh.triangles = array;
		return mesh;
	}
}
