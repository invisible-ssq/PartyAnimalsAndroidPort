using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFFace
{
	public int id;

	public float area;

	public Vector3 pos;

	public Vector3 normal;

	public List<int> tris;

	public RFFace(int Id, float Area, Vector3 Normal)
	{
		id = Id;
		area = Area;
		normal = Normal;
		tris = new List<int>();
	}

	private List<RFFace> GetFaces(List<RFTriangle> Triangles)
	{
		List<int> list = new List<int>();
		List<RFFace> list2 = new List<RFFace>();
		int num = 0;
		foreach (RFTriangle Triangle in Triangles)
		{
			if (list.Contains(Triangle.id))
			{
				continue;
			}
			list.Add(Triangle.id);
			RFFace rFFace = new RFFace(num, Triangle.area, Triangle.normal);
			rFFace.pos = Triangle.pos;
			num++;
			rFFace.tris.Add(Triangle.id);
			List<RFTriangle> list3 = new List<RFTriangle>();
			list3.Add(Triangle);
			while (list3.Count > 0)
			{
				foreach (int neib in list3[0].neibs)
				{
					if (!list.Contains(neib))
					{
						RFTriangle rFTriangle = Triangles[neib];
						if (Triangle.normal == rFTriangle.normal)
						{
							rFFace.area += rFTriangle.area;
							rFFace.pos += rFTriangle.pos;
							rFFace.tris.Add(neib);
							list.Add(neib);
							list3.Add(rFTriangle);
						}
					}
				}
				list3.RemoveAt(0);
			}
			rFFace.pos /= (float)rFFace.tris.Count;
			list2.Add(rFFace);
		}
		return list2;
	}
}
