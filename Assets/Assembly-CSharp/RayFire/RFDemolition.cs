using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFDemolition
{
	[HideInInspector]
	public bool demolished;

	[HideInInspector]
	public float birthTime;

	[HideInInspector]
	public float bboxSize;

	[HideInInspector]
	public int currentDepth;

	[Space(2f)]
	[Header("Fragments")]
	[Range(2f, 400f)]
	public int amount;

	[Range(0f, 100f)]
	public int variation;

	[Range(0.01f, 1f)]
	public float depthFade;

	[Space(3f)]
	[Range(0f, 1f)]
	public float contactBias;

	[Range(1f, 50f)]
	public int seed;

	[Space(3f)]
	public bool decompose;

	public bool useShatter;

	public bool sliceByBlade;

	[Space(2f)]
	[Header("Limitations")]
	[Range(0f, 5f)]
	public float solidity;

	[Range(0f, 5f)]
	public int depth;

	[Range(0.05f, 10f)]
	public float time;

	[Range(0.01f, 5f)]
	public float size;

	[Space(2f)]
	[Header("Connected Cluster")]
	public ConnectivityType connectivity;

	[Range(1f, 100f)]
	public int contactRadius;

	[HideInInspector]
	public List<Vector3> slicePlanes;

	[HideInInspector]
	public bool available;

	[Header("Debug")]
	[HideInInspector]
	public int badMesh;

	[HideInInspector]
	public int shatterMode;

	public bool State
	{
		get
		{
			if (demolished)
			{
				return false;
			}
			if (badMesh > RayfireMan.inst.advancedDemolitionProperties.badMeshTry)
			{
				return false;
			}
			if (!RayfireMan.MaxAmountCheck())
			{
				return false;
			}
			if (depth > 0 && currentDepth >= depth)
			{
				return false;
			}
			if (bboxSize < size)
			{
				return false;
			}
			if (birthTime > 0f && Time.time - birthTime < time)
			{
				return false;
			}
			return true;
		}
	}

	public RFDemolition()
	{
		amount = 15;
		variation = 50;
		depthFade = 0.5f;
		seed = 1;
		contactBias = 0.75f;
		decompose = false;
		currentDepth = 0;
		solidity = 0.1f;
		depth = 1;
		size = 0.1f;
		time = 1f;
		connectivity = ConnectivityType.ByBoundingBox;
		contactRadius = 15;
		useShatter = false;
		badMesh = 0;
		shatterMode = 1;
		sliceByBlade = false;
		slicePlanes = new List<Vector3>();
		available = true;
		connectivity = ConnectivityType.ByBoundingBox;
		contactRadius = 15;
		slicePlanes = new List<Vector3>();
		available = true;
	}

	public void CopyFrom(RFDemolition demolition)
	{
		solidity = demolition.solidity;
		amount = demolition.amount;
		variation = demolition.variation;
		depthFade = demolition.depthFade;
		seed = demolition.seed;
		contactBias = demolition.contactBias;
		decompose = false;
		depth = demolition.depth;
		size = demolition.size;
		time = demolition.time + UnityEngine.Random.Range(0f, 2f);
		useShatter = false;
		badMesh = 0;
		shatterMode = demolition.shatterMode;
		sliceByBlade = demolition.sliceByBlade;
		slicePlanes = new List<Vector3>();
		available = true;
		connectivity = demolition.connectivity;
		contactRadius = demolition.contactRadius;
	}
}
