using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Bolt;
using UnityEngine;

public class SceneObjectSpawnController : GlobalEventListener
{
	[Serializable]
	public struct AssetNames
	{
		public string assetBundleName;

		public string gameObjectName;
	}

	public enum RangeShape
	{
		None,
		Sphere,
		Box
	}

	[Tooltip("The prefabs that can be spwawned")]
	public List<GameObject> Prefabs;

	[SerializeField]
	private List<AssetNames> m_AssetNames = new List<AssetNames>();

	[Range(-1f, 1000f)]
	[Tooltip("-1 is unlimited")]
	public int SpawnLimit = 1;

	[Tooltip("Unit is seconds")]
	public float SpawnInterval = 10f;

	[Tooltip("If there is already a spawned object in the sphere, do not spawn again")]
	public float Radius = 1f;

	[Tooltip("If there is already a spawned object in the Box, do not spawn again")]
	public Vector3 HalfLenthOfBox;

	public RangeShape rangeShape;

	private int spawnedTimes;

	private System.Random random;

	private LayerMask layerMask;

	private Collider[] results = new Collider[1];

	private bool isOverlaped;

	public ReadOnlyCollection<AssetNames> assetNames => m_AssetNames.AsReadOnly();

	private void Start()
	{
		random = new System.Random(DateTime.UtcNow.Millisecond + (int)base.transform.position.x + (int)base.transform.position.y + (int)base.transform.position.z);
		int num = 0;
		for (int i = 0; i < Prefabs.Count; i++)
		{
			GameObject gameObject = Prefabs[i];
			num |= 1 << gameObject.layer;
		}
		layerMask = num;
		if (!BoltNetwork.isClient)
		{
			SpawnIfNeeded();
		}
	}

	private void FixedUpdate()
	{
		switch (rangeShape)
		{
		case RangeShape.Box:
			isOverlaped = Physics.OverlapBoxNonAlloc(base.transform.position, HalfLenthOfBox, results, base.transform.rotation, layerMask.value, QueryTriggerInteraction.Ignore) > 0;
			break;
		case RangeShape.Sphere:
			isOverlaped = Physics.OverlapSphereNonAlloc(base.transform.position, Radius, results, layerMask.value, QueryTriggerInteraction.Ignore) > 0;
			break;
		default:
			isOverlaped = false;
			break;
		}
	}

	private void SpawnIfNeeded()
	{
		if (isOverlaped)
		{
			StartCoroutine(SpawnLater());
		}
		else if (SpawnLimit == -1 || spawnedTimes++ < SpawnLimit)
		{
			Spawn();
			StartCoroutine(SpawnLater());
		}
	}

	private IEnumerator SpawnLater()
	{
		yield return new WaitForSeconds(SpawnInterval);
		SpawnIfNeeded();
	}

	public GameObject Spawn()
	{
		int index = random.Next(m_AssetNames.Count);
		AssetNames assetNames = m_AssetNames[index];
		return SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform(assetNames.assetBundleName, assetNames.gameObjectName, base.transform.position, base.transform.rotation);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		switch (rangeShape)
		{
		case RangeShape.Box:
		{
			List<Vector3> allVerticesOfBox = GetAllVerticesOfBox();
			float num = 2f * Math.Max(Math.Max(HalfLenthOfBox.x, HalfLenthOfBox.y), HalfLenthOfBox.z);
			for (int i = 0; i < allVerticesOfBox.Count; i++)
			{
				for (int j = i + 1; j < allVerticesOfBox.Count; j++)
				{
					if (Vector3.Distance(allVerticesOfBox[i], allVerticesOfBox[j]) <= num)
					{
						Gizmos.DrawLine(allVerticesOfBox[i], allVerticesOfBox[j]);
					}
				}
			}
			break;
		}
		case RangeShape.Sphere:
			Gizmos.DrawWireSphere(base.transform.position, Radius);
			break;
		}
	}

	private List<Vector3> GetAllVerticesOfBox()
	{
		return new List<Vector3>(8)
		{
			base.transform.TransformPoint(new Vector3(HalfLenthOfBox.x, HalfLenthOfBox.y, HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(HalfLenthOfBox.x, HalfLenthOfBox.y, 0f - HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(HalfLenthOfBox.x, 0f - HalfLenthOfBox.y, HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(HalfLenthOfBox.x, 0f - HalfLenthOfBox.y, 0f - HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(0f - HalfLenthOfBox.x, HalfLenthOfBox.y, HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(0f - HalfLenthOfBox.x, HalfLenthOfBox.y, 0f - HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(0f - HalfLenthOfBox.x, 0f - HalfLenthOfBox.y, HalfLenthOfBox.z)),
			base.transform.TransformPoint(new Vector3(0f - HalfLenthOfBox.x, 0f - HalfLenthOfBox.y, 0f - HalfLenthOfBox.z))
		};
	}
}
