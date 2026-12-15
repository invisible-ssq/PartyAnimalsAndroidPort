using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFManDemolition
{
	[Header("Post demolition")]
	public PostDemolitionType demolishedObject = PostDemolitionType.Destroy;

	[Range(1f, 60f)]
	public int destroyDelay = 1;

	[Header("Fragments")]
	public int maximumAmount = 1000;

	[HideInInspector]
	public int currentAmount = 0;

	[Range(1f, 10f)]
	public int badMeshTry = 3;

	[Header("Shadow Casting")]
	[Range(0f, 1f)]
	public float sizeThreshold = 0.05f;
}
