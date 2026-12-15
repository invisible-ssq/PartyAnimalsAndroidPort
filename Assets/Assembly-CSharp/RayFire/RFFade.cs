using System;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFFade
{
	public FadeType fadeType;

	[Range(0f, 20f)]
	public float sizeFilter;

	[Range(1f, 180f)]
	public float lifeTime;

	[Range(0f, 20f)]
	public float lifeVariation;

	[Range(1f, 20f)]
	public float fadeTime;

	public RFFade()
	{
		fadeType = FadeType.None;
		sizeFilter = 0f;
		lifeTime = 10f;
		lifeVariation = 3f;
		fadeTime = 5f;
	}

	public void CopyFrom(RFFade fading)
	{
		fadeType = fading.fadeType;
		sizeFilter = fading.sizeFilter;
		lifeTime = fading.lifeTime;
		lifeVariation = fading.lifeVariation;
		fadeTime = fading.fadeTime;
	}
}
