using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFRadial
{
	public AxisType centerAxis = AxisType.YGreen;

	[Range(0.01f, 30f)]
	public float radius = 1f;

	[Range(0f, 1f)]
	public float divergence = 1f;

	public bool restrictToPlane = true;

	[Header("Rings")]
	[Range(3f, 60f)]
	public int rings = 10;

	[Range(0f, 100f)]
	public int focus = 0;

	[Range(0f, 100f)]
	public int focusStr = 50;

	[Range(0f, 100f)]
	public int randomRings = 50;

	[Header("Rays")]
	[Range(3f, 60f)]
	public int rays = 10;

	[Range(0f, 100f)]
	public int randomRays = 0;

	[Range(-90f, 90f)]
	public int twist = 0;
}
