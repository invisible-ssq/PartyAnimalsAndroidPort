using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFSlice
{
	public PlaneType plane = PlaneType.XZ;

	public List<Transform> sliceList;

	public Vector3 Axis(Transform tm)
	{
		if (plane == PlaneType.YZ)
		{
			return tm.right;
		}
		if (plane == PlaneType.XZ)
		{
			return tm.up;
		}
		return tm.forward;
	}
}
