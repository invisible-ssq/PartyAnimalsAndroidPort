using System;
using System.Collections.Generic;
using UnityEngine;

namespace RayFire;

[Serializable]
public class RFShard : IComparable<RFShard>
{
	public int id;

	public Transform tm = null;

	[HideInInspector]
	public Bounds bound;

	[HideInInspector]
	public float dist = -1f;

	[NonSerialized]
	public RFCluster cluster;

	[NonSerialized]
	public List<RFShard> neibShards;

	[NonSerialized]
	private List<RFTriangle> tris;

	[HideInInspector]
	public List<float> neibArea;

	[HideInInspector]
	public List<float> neibPerc;

	public RFShard(Transform Tm, int Id)
	{
		tm = Tm;
		id = Id;
		Renderer component = Tm.GetComponent<Renderer>();
		if (component != null)
		{
			bound = component.bounds;
		}
	}

	public int CompareTo(RFShard otherShard)
	{
		float magnitude = bound.size.magnitude;
		float magnitude2 = otherShard.bound.size.magnitude;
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

	private bool TrisNeib(RFShard otherShard)
	{
		foreach (RFTriangle tri in tris)
		{
			foreach (RFTriangle tri2 in otherShard.tris)
			{
				float num = Mathf.Abs(tri.area - tri2.area);
				if (num < 0.001f)
				{
					float num2 = Vector3.Distance(tri.pos, tri2.pos);
					if (num2 < 0.02f)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private float NeibArea(RFShard otherShard)
	{
		float num = 0f;
		foreach (RFTriangle tri in tris)
		{
			foreach (RFTriangle tri2 in otherShard.tris)
			{
				float num2 = Mathf.Abs(tri.area - tri2.area);
				if (num2 < 0.001f)
				{
					float num3 = Vector3.Distance(tri.pos, tri2.pos);
					if (num3 < 0.02f)
					{
						num += tri.area;
					}
				}
			}
		}
		return num;
	}

	public int GetNeibIndArea(List<RFShard> shardList = null)
	{
		float num = 0f;
		int result = 0;
		for (int i = 0; i < neibShards.Count; i++)
		{
			if ((shardList == null || shardList.Contains(neibShards[i])) && neibArea[i] > num)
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

	public static List<RFShard> GetShards(Transform tm, ConnectivityType connectivity)
	{
		List<RFShard> list = new List<RFShard>();
		for (int i = 0; i < tm.childCount; i++)
		{
			MeshFilter component = tm.GetChild(i).GetComponent<MeshFilter>();
			if (!(component == null))
			{
				RFShard rFShard = new RFShard(tm.GetChild(i), i);
				if (connectivity == ConnectivityType.ByMesh)
				{
					rFShard.tris = RFTriangle.SetTriangles(rFShard.tm, component);
				}
				list.Add(rFShard);
			}
		}
		return list;
	}

	public static void SetShardNeibs(List<RFShard> shards, ConnectivityType connectivity)
	{
		foreach (RFShard shard in shards)
		{
			shard.neibShards = new List<RFShard>();
			shard.neibArea = new List<float>();
			shard.neibPerc = new List<float>();
		}
		for (int i = 0; i < shards.Count; i++)
		{
			for (int j = 0; j < shards.Count; j++)
			{
				if (j != i && !shards[j].neibShards.Contains(shards[i]) && shards[i].bound.Intersects(shards[j].bound))
				{
					if (connectivity == ConnectivityType.ByBoundingBox)
					{
						float magnitude = shards[i].bound.size.magnitude;
						shards[i].neibShards.Add(shards[j]);
						shards[i].neibArea.Add(magnitude);
						shards[j].neibShards.Add(shards[i]);
						shards[j].neibArea.Add(magnitude);
					}
					else if (shards[i].TrisNeib(shards[j]))
					{
						float item = shards[i].NeibArea(shards[j]);
						shards[i].neibShards.Add(shards[j]);
						shards[i].neibArea.Add(item);
						shards[j].neibShards.Add(shards[i]);
						shards[j].neibArea.Add(item);
					}
				}
			}
			float num = Mathf.Max(shards[i].neibArea.ToArray());
			foreach (float item2 in shards[i].neibArea)
			{
				if (num > 0f)
				{
					shards[i].neibPerc.Add(item2 / num);
				}
				else
				{
					shards[i].neibPerc.Add(0f);
				}
			}
		}
	}

	public static RFShard GetNeibShardArea(List<RFShard> shardGroup, List<RFShard> shardList)
	{
		if (shardList.Count == 0)
		{
			return null;
		}
		List<RFShard> list = new List<RFShard>();
		float num = 0f;
		RFShard result = null;
		foreach (RFShard item in shardGroup)
		{
			for (int i = 0; i < item.neibShards.Count; i++)
			{
				if (!(item.neibPerc[i] < 0.6f) && !(num >= item.neibArea[i]) && !list.Contains(item.neibShards[i]) && shardList.Contains(item.neibShards[i]))
				{
					list.Add(item.neibShards[i]);
					num = item.neibArea[i];
					result = item.neibShards[i];
				}
			}
		}
		list = null;
		return result;
	}
}
