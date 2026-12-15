using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFCluster : IComparable<RFCluster>
{
	public int id;

	public Transform tm;

	public Transform rootParent;

	public int depth;

	[NonSerialized]
	public Vector3 pos;

	[NonSerialized]
	public Bounds bound;

	[NonSerialized]
	public List<RFShard> shards = new List<RFShard>();

	[NonSerialized]
	public List<RFCluster> childClusters = new List<RFCluster>();

	[NonSerialized]
	public List<RFCluster> neibClusters;

	[NonSerialized]
	public List<float> neibArea;

	[NonSerialized]
	private List<float> neibPerc;

	public int CompareTo(RFCluster otherCluster)
	{
		float magnitude = bound.size.magnitude;
		float magnitude2 = otherCluster.bound.size.magnitude;
		if (magnitude > magnitude2)
		{
			return -1;
		}
		if (magnitude < magnitude2)
		{
			return 1;
		}
		return 0;
	}

	private List<RFShard> GetNestedShards(bool OwnShards = false)
	{
		List<RFShard> list = new List<RFShard>();
		List<RFCluster> list2 = new List<RFCluster>();
		list2.AddRange(childClusters);
		if (OwnShards)
		{
			list.AddRange(shards);
		}
		while (list2.Count > 0)
		{
			list.AddRange(list2[0].shards);
			list2.AddRange(list2[0].childClusters);
			list2.RemoveAt(0);
		}
		return list;
	}

	public List<RFCluster> GetNestedClusters()
	{
		List<RFCluster> list = new List<RFCluster>();
		list.AddRange(childClusters);
		List<RFCluster> list2 = new List<RFCluster>();
		list2.AddRange(childClusters);
		while (list2.Count > 0)
		{
			list.AddRange(list2[0].childClusters);
			list2.RemoveAt(0);
		}
		return list;
	}

	private bool TrisNeib(RFCluster otherCluster)
	{
		foreach (RFShard shard in shards)
		{
			for (int i = 0; i < shard.neibShards.Count; i++)
			{
				if (otherCluster.shards.Contains(shard.neibShards[i]))
				{
					return true;
				}
			}
		}
		List<RFShard> nestedShards = GetNestedShards();
		List<RFShard> nestedShards2 = otherCluster.GetNestedShards();
		foreach (RFShard item in nestedShards)
		{
			for (int j = 0; j < item.neibShards.Count; j++)
			{
				if (nestedShards2.Contains(item.neibShards[j]))
				{
					return true;
				}
			}
		}
		return false;
	}

	private float NeibArea(RFCluster otherCluster)
	{
		float num = 0f;
		foreach (RFShard shard in shards)
		{
			for (int i = 0; i < shard.neibShards.Count; i++)
			{
				if (otherCluster.shards.Contains(shard.neibShards[i]))
				{
					num += shard.neibArea[i];
				}
			}
		}
		List<RFShard> nestedShards = GetNestedShards();
		List<RFShard> nestedShards2 = otherCluster.GetNestedShards();
		foreach (RFShard item in nestedShards)
		{
			for (int j = 0; j < item.neibShards.Count; j++)
			{
				if (nestedShards2.Contains(item.neibShards[j]))
				{
					num += item.neibArea[j];
				}
			}
		}
		return num;
	}

	public int GetNeibIndArea(List<RFCluster> clusterList = null)
	{
		float num = 0f;
		int result = 0;
		for (int i = 0; i < neibClusters.Count; i++)
		{
			if ((clusterList == null || clusterList.Contains(neibClusters[i])) && neibArea[i] > num)
			{
				num = neibArea[i];
				result = i;
			}
		}
		if (num > 0f)
		{
			return result;
		}
		return -1;
	}

	public static void SetClusterNeib(List<RFCluster> clusters, bool connectivity)
	{
		foreach (RFCluster cluster in clusters)
		{
			cluster.neibClusters = new List<RFCluster>();
			cluster.neibArea = new List<float>();
			cluster.neibPerc = new List<float>();
		}
		for (int i = 0; i < clusters.Count; i++)
		{
			for (int j = 0; j < clusters.Count; j++)
			{
				if (j != i && !clusters[j].neibClusters.Contains(clusters[i]) && clusters[i].bound.Intersects(clusters[j].bound))
				{
					if (!connectivity)
					{
						float magnitude = clusters[i].bound.size.magnitude;
						clusters[i].neibClusters.Add(clusters[j]);
						clusters[i].neibArea.Add(magnitude);
						clusters[j].neibClusters.Add(clusters[i]);
						clusters[j].neibArea.Add(magnitude);
					}
					else if (clusters[i].TrisNeib(clusters[j]))
					{
						float item = clusters[i].NeibArea(clusters[j]);
						clusters[i].neibClusters.Add(clusters[j]);
						clusters[i].neibArea.Add(item);
						clusters[j].neibClusters.Add(clusters[i]);
						clusters[j].neibArea.Add(item);
					}
				}
			}
			float num = Mathf.Max(clusters[i].neibArea.ToArray());
			foreach (float item2 in clusters[i].neibArea)
			{
				if (num > 0f)
				{
					clusters[i].neibPerc.Add(item2 / num);
				}
				else
				{
					clusters[i].neibPerc.Add(0f);
				}
			}
		}
	}

	public static RFCluster GetNeibClusterArea(List<RFCluster> clusters, List<RFCluster> clusterList)
	{
		if (clusterList.Count == 0)
		{
			return null;
		}
		List<RFCluster> list = new List<RFCluster>();
		float num = 0f;
		RFCluster result = null;
		foreach (RFCluster cluster in clusters)
		{
			for (int i = 0; i < cluster.neibClusters.Count; i++)
			{
				if (!(cluster.neibPerc[i] < 0.5f) && !(num >= cluster.neibArea[i]) && !list.Contains(cluster.neibClusters[i]) && clusterList.Contains(cluster.neibClusters[i]))
				{
					list.Add(cluster.neibClusters[i]);
					num = cluster.neibArea[i];
					result = cluster.neibClusters[i];
				}
			}
		}
		return result;
	}

	public static List<RFCluster> ConnectivityCheck(List<RFShard> shards)
	{
		int count = shards.Count;
		List<RFCluster> list = new List<RFCluster>();
		while (shards.Count > 0)
		{
			List<RFShard> list2 = new List<RFShard>();
			List<RFShard> list3 = new List<RFShard>();
			list3.Add(shards[0]);
			list2.Add(shards[0]);
			while (list3.Count > 0)
			{
				foreach (RFShard neibShard in list3[0].neibShards)
				{
					if (shards.Contains(neibShard) && !list2.Contains(neibShard))
					{
						list3.Add(neibShard);
						list2.Add(neibShard);
					}
				}
				list3.RemoveAt(0);
			}
			if (count == list2.Count)
			{
				break;
			}
			RFCluster rFCluster = new RFCluster();
			rFCluster.shards = list2;
			list.Add(rFCluster);
			for (int num = shards.Count - 1; num >= 0; num--)
			{
				if (list2.Contains(shards[num]))
				{
					shards.RemoveAt(num);
				}
			}
		}
		return list;
	}

	public static RFCluster SetCluster(Transform transform, ConnectivityType connectivity)
	{
		RFCluster rFCluster = new RFCluster();
		rFCluster.tm = transform;
		rFCluster.rootParent = null;
		rFCluster.depth = 0;
		rFCluster.pos = transform.position;
		rFCluster.id = 0;
		rFCluster.shards = RFShard.GetShards(rFCluster.tm, connectivity);
		return rFCluster;
	}

	public static Bounds GetChildrenBound(Transform tm)
	{
		List<Renderer> list = tm.GetComponentsInChildren<Renderer>().ToList();
		List<Bounds> list2 = new List<Bounds>();
		foreach (Renderer item in list)
		{
			list2.Add(item.bounds);
		}
		return GetBoundsBound(list2);
	}

	public static Bounds GetBoundsBound(List<Bounds> bounds)
	{
		Bounds result = default(Bounds);
		if (bounds.Count == 0)
		{
			Debug.Log("GetBoundsBound error");
			return result;
		}
		float x = bounds[0].min.x;
		float y = bounds[0].min.y;
		float z = bounds[0].min.z;
		float x2 = bounds[0].max.x;
		float y2 = bounds[0].max.y;
		float z2 = bounds[0].max.z;
		if (bounds.Count > 1)
		{
			for (int i = 1; i < bounds.Count; i++)
			{
				if (bounds[i].min.x < x)
				{
					x = bounds[i].min.x;
				}
				if (bounds[i].min.y < y)
				{
					y = bounds[i].min.y;
				}
				if (bounds[i].min.z < z)
				{
					z = bounds[i].min.z;
				}
				if (bounds[i].max.x > x2)
				{
					x2 = bounds[i].max.x;
				}
				if (bounds[i].max.y > y2)
				{
					y2 = bounds[i].max.y;
				}
				if (bounds[i].max.z > z2)
				{
					z2 = bounds[i].max.z;
				}
			}
		}
		result.center = new Vector3((x2 - x) / 2f, (y2 - y) / 2f, (z2 - z) / 2f);
		result.min = new Vector3(x, y, z);
		result.max = new Vector3(x2, y2, z2);
		return result;
	}
}
