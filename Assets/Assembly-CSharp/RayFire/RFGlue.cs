using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFGlue
{
	public bool enable;

	[Range(2f, 200f)]
	public int amount;

	[Range(0f, 100f)]
	public int seed;

	[Range(0f, 1f)]
	public float relax;

	public RFGlue()
	{
		enable = false;
		amount = 10;
		seed = 1;
		relax = 0.5f;
	}
}
