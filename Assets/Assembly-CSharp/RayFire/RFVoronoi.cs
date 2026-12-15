using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFVoronoi
{
	public int amount = 30;

	[Range(0f, 1f)]
	public float centerBias = 0f;
}
