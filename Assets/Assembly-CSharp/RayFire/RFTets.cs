using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFTets
{
	public Vector3Int density = new Vector3Int(3, 3, 3);

	[Range(0f, 100f)]
	public int noise = 100;
}
