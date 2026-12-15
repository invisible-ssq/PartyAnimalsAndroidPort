using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RayFire;

[SelectionBase]
[AddComponentMenu("RayFire/Rayfire Cluster")]
[HelpURL("http://rayfirestudios.com/unity-online-help/unity-cluster-component/")]
public class RayfireCluster : MonoBehaviour
{
	public enum ClusterType
	{
		ByPointCloud,
		BySharedArea
	}

	[HideInInspector]
	public List<RFCluster> allClusters = new List<RFCluster>();

	[HideInInspector]
	public List<RFShard> allShards = new List<RFShard>();

	private int clusterId = 0;

	[Space(6f)]
	[Header("Properties")]
	public ClusterType type = ClusterType.ByPointCloud;

	[Range(1f, 7f)]
	public int depth = 1;

	[Range(0f, 100f)]
	public int seed = 1;

	[Range(0f, 4f)]
	public int smoothPass = 1;

	[Header("By Point Cloud")]
	[Range(2f, 100f)]
	public int baseAmount = 5;

	[Range(2f, 50f)]
	public int depthAmount = 2;

	public ConnectivityType connectivity = ConnectivityType.ByBoundingBox;

	[Header("By Shared Area")]
	[Range(2f, 8f)]
	public int minimumAmount = 2;

	[Range(2f, 8f)]
	public int maximumAmount = 5;

	[HideInInspector]
	public bool showGizmo = true;

	[HideInInspector]
	public bool colorPreview = false;

	[HideInInspector]
	public bool scalePreview = false;

	[HideInInspector]
	public Color wireColor = new Color(0.58f, 0.77f, 1f);

	[HideInInspector]
	public float previewScale = 0f;

	public void Extract()
	{
		previewScale = 0f;
		allShards.Clear();
		allClusters.Clear();
		List<Transform> list = GetComponentsInChildren<Transform>().ToList();
		for (int num = list.Count - 1; num >= 0; num--)
		{
			Component[] components = list[num].GetComponents(typeof(Component));
			if (components.Length == 1)
			{
				Object.DestroyImmediate(list[num].gameObject);
				list.RemoveAt(num);
			}
			else
			{
				list[num].parent = base.transform;
			}
		}
	}

	public void Clusterize()
	{
		Extract();
		allShards.Clear();
		allClusters.Clear();
		ClusterizeVoronoi();
		ClusterizeRange();
	}

	private void ClusterizeVoronoi()
	{
		if (type != 0)
		{
			return;
		}
		RFCluster rFCluster = SetupMainCluster(connectivity);
		if (baseAmount >= rFCluster.shards.Count)
		{
			return;
		}
		RFShard.SetShardNeibs(rFCluster.shards, connectivity);
		List<RFCluster> list = new List<RFCluster> { rFCluster };
		allClusters.Add(rFCluster);
		while (list.Count > 0)
		{
			RFCluster rFCluster2 = list[0];
			list.RemoveAt(0);
			if (rFCluster2.shards.Count >= 4)
			{
				int amount = baseAmount;
				if (rFCluster2.depth > 0)
				{
					amount = depthAmount;
				}
				rFCluster2.childClusters = ClusterizeClusterByAmount(rFCluster2, amount);
				allClusters.AddRange(rFCluster2.childClusters);
				if (rFCluster2.childClusters.Count > 0 && depth > rFCluster2.depth + 1)
				{
					list.AddRange(rFCluster2.childClusters);
				}
			}
		}
		SetClusterNames();
	}

	private List<RFCluster> ClusterizeClusterByAmount(RFCluster parentCluster, int amount)
	{
		List<RFCluster> list = new List<RFCluster>();
		if (parentCluster.tm.childCount <= 2)
		{
			return list;
		}
		if (amount >= parentCluster.shards.Count)
		{
			return list;
		}
		Bounds childrenBound = RFCluster.GetChildrenBound(parentCluster.tm);
		List<Vector3> list2 = VoronoiPointCloud(childrenBound, amount);
		foreach (Vector3 item in list2)
		{
			RFCluster rFCluster = new RFCluster();
			rFCluster.pos = item;
			rFCluster.depth = parentCluster.depth + 1;
			clusterId++;
			rFCluster.id = clusterId;
			list.Add(rFCluster);
		}
		foreach (RFShard shard in parentCluster.shards)
		{
			float num = (shard.dist = Vector3.Distance(shard.tm.position, list[0].pos));
			shard.cluster = list[0];
			if (list.Count > 1)
			{
				for (int i = 1; i < list.Count; i++)
				{
					float num2 = Vector3.Distance(shard.tm.position, list[i].pos);
					if (num2 < num)
					{
						num = num2;
						shard.dist = num2;
						shard.cluster = list[i];
					}
				}
			}
			shard.cluster.shards.Add(shard);
			shard.cluster = null;
		}
		List<RFShard> list3 = new List<RFShard>();
		for (int num3 = list.Count - 1; num3 >= 0; num3--)
		{
			if (list[num3].shards.Count < 2)
			{
				list3.AddRange(list[num3].shards);
				list.RemoveAt(num3);
			}
		}
		SetSoloShardToCluster(list3, list);
		SetSoloShardToCluster(list3, list);
		if (smoothPass > 0 && connectivity == ConnectivityType.ByMesh)
		{
			for (int j = 0; j < smoothPass; j++)
			{
				RoughnessPassShards(list);
			}
		}
		if (connectivity == ConnectivityType.ByMesh)
		{
			ConnectivityCheck(list);
		}
		if (list.Count == 1)
		{
			list.Clear();
			return list;
		}
		foreach (RFCluster item2 in list)
		{
			CreateRoot(item2, parentCluster.tm);
		}
		return list;
	}

	private void ConnectivityCheck(List<RFCluster> childClusters)
	{
		List<RFShard> list = new List<RFShard>();
		List<RFCluster> list2 = new List<RFCluster>();
		foreach (RFCluster childCluster in childClusters)
		{
			for (int num = childCluster.shards.Count - 1; num >= 0; num--)
			{
				if (childCluster.shards[num].neibShards.Count == 0)
				{
					list.Add(childCluster.shards[num]);
				}
			}
			List<RFShard> list3 = new List<RFShard>();
			foreach (RFShard shard in childCluster.shards)
			{
				list3.Add(shard);
			}
			int count = list3.Count;
			List<RFCluster> list4 = new List<RFCluster>();
			while (list3.Count > 0)
			{
				List<RFShard> list5 = new List<RFShard>();
				List<RFShard> list6 = new List<RFShard>();
				list6.Add(list3[0]);
				list5.Add(list3[0]);
				while (list6.Count > 0)
				{
					foreach (RFShard neibShard in list6[0].neibShards)
					{
						if (list3.Contains(neibShard) && !list5.Contains(neibShard))
						{
							list6.Add(neibShard);
							list5.Add(neibShard);
						}
					}
					list6.RemoveAt(0);
				}
				if (count == list5.Count)
				{
					list3.Clear();
					continue;
				}
				RFCluster rFCluster = new RFCluster();
				rFCluster.pos = childCluster.pos;
				rFCluster.depth = childCluster.depth;
				rFCluster.shards = list5;
				clusterId++;
				rFCluster.id = clusterId;
				list4.Add(rFCluster);
				for (int num2 = list3.Count - 1; num2 >= 0; num2--)
				{
					if (list5.Contains(list3[num2]))
					{
						list3.RemoveAt(num2);
					}
				}
			}
			if (list4.Count > 0)
			{
				childCluster.shards.Clear();
				list2.AddRange(list4);
			}
		}
		for (int num3 = childClusters.Count - 1; num3 >= 0; num3--)
		{
			if (childClusters[num3].shards.Count == 0)
			{
				childClusters.RemoveAt(num3);
			}
		}
		childClusters.AddRange(list2);
		RFCluster.SetClusterNeib(childClusters, connectivity: true);
		SetSoloShardToCluster(list, childClusters);
		if (smoothPass > 0)
		{
			RoughnessPassShards(childClusters);
		}
	}

	private void ClusterizeRange()
	{
		if (type != ClusterType.BySharedArea)
		{
			return;
		}
		Random.InitState(seed);
		RFCluster rFCluster = SetupMainCluster(ConnectivityType.ByMesh);
		allClusters.Add(rFCluster);
		RFShard.SetShardNeibs(rFCluster.shards, ConnectivityType.ByMesh);
		List<RFCluster> list = ClusterizeRangeShards(rFCluster);
		foreach (RFCluster item in list)
		{
			CreateRoot(item, base.transform);
		}
		allClusters.AddRange(list);
		if (depth > 1)
		{
			for (int i = 1; i < depth; i++)
			{
				RFCluster.SetClusterNeib(rFCluster.childClusters, connectivity: true);
				List<RFCluster> list2 = ClusterizeRangeClusters(rFCluster);
				if (list2.Count <= 1)
				{
					continue;
				}
				foreach (RFCluster item2 in list2)
				{
					CreateRoot(item2, rFCluster.tm);
					foreach (RFCluster childCluster in item2.childClusters)
					{
						childCluster.tm.parent = item2.tm;
					}
				}
				rFCluster.childClusters = list2;
				allClusters.AddRange(list2);
				foreach (RFCluster allCluster in allClusters)
				{
					if (allCluster.id != 0)
					{
						allCluster.depth++;
					}
				}
			}
		}
		SetClusterNames();
	}

	private List<RFCluster> ClusterizeRangeShards(RFCluster mainCluster)
	{
		List<RFShard> list = new List<RFShard>();
		List<RFCluster> list2 = new List<RFCluster>();
		mainCluster.shards.Sort();
		while (mainCluster.shards.Count > 0)
		{
			int num = Random.Range(minimumAmount, maximumAmount);
			RFShard item = mainCluster.shards[0];
			mainCluster.shards.RemoveAt(0);
			List<RFShard> list3 = new List<RFShard>();
			list3.Add(item);
			for (int i = 0; i < num - 1; i++)
			{
				RFShard biggestShard = RFShard.GetNeibShardArea(list3, mainCluster.shards);
				if (biggestShard == null)
				{
					break;
				}
				list3.Add(biggestShard);
				mainCluster.shards.RemoveAll((RFShard t) => t.id == biggestShard.id);
			}
			if (list3.Count == 1)
			{
				list.Add(item);
			}
			else if (list3.Count > 1)
			{
				RFCluster rFCluster = new RFCluster();
				rFCluster.shards.AddRange(list3);
				rFCluster.depth = 1;
				clusterId++;
				rFCluster.id = clusterId;
				list2.Add(rFCluster);
				mainCluster.childClusters.Add(rFCluster);
			}
		}
		SetSoloShardToCluster(list, list2);
		SetSoloShardToCluster(list, list2);
		if (smoothPass > 0)
		{
			for (int j = 0; j < smoothPass; j++)
			{
				RoughnessPassShards(list2);
			}
		}
		int num2 = 1;
		for (int k = 0; k < list2.Count; k++)
		{
			list2[k].id = num2 + k;
		}
		mainCluster.shards.Clear();
		mainCluster.shards.AddRange(list);
		return list2;
	}

	private List<RFCluster> ClusterizeRangeClusters(RFCluster parentCluster)
	{
		List<RFCluster> list = new List<RFCluster>();
		List<RFCluster> list2 = new List<RFCluster>();
		parentCluster.childClusters.Sort();
		while (parentCluster.childClusters.Count > 0)
		{
			int num = Random.Range(minimumAmount, maximumAmount);
			RFCluster item = parentCluster.childClusters[0];
			parentCluster.childClusters.RemoveAt(0);
			List<RFCluster> list3 = new List<RFCluster>();
			list3.Add(item);
			for (int i = 0; i < num - 1; i++)
			{
				RFCluster biggestCluster = RFCluster.GetNeibClusterArea(list3, parentCluster.childClusters);
				if (biggestCluster == null)
				{
					break;
				}
				list3.Add(biggestCluster);
				parentCluster.childClusters.RemoveAll((RFCluster t) => t.id == biggestCluster.id);
			}
			if (list3.Count == 1)
			{
				list.Add(item);
				continue;
			}
			RFCluster rFCluster = new RFCluster();
			rFCluster.childClusters.AddRange(list3);
			rFCluster.depth = 0;
			clusterId++;
			rFCluster.id = clusterId;
			list2.Add(rFCluster);
		}
		SetSoloClusterToCluster(list, list2);
		SetSoloClusterToCluster(list, list2);
		if (smoothPass > 0)
		{
			for (int j = 0; j < smoothPass; j++)
			{
				RoughnessPassClusters(list2);
			}
		}
		return list2;
	}

	private static void RoughnessPassShards(List<RFCluster> clusters)
	{
		RFCluster.SetClusterNeib(clusters, connectivity: true);
		for (int num = clusters.Count - 1; num >= 0; num--)
		{
			RFCluster rFCluster = clusters[num];
			if (rFCluster.shards.Count != 2 && rFCluster.neibClusters.Count != 0)
			{
				List<RFShard> list = new List<RFShard>();
				List<RFCluster> list2 = new List<RFCluster>();
				foreach (RFShard shard in rFCluster.shards)
				{
					float num2 = 0f;
					for (int i = 0; i < shard.neibShards.Count; i++)
					{
						if (rFCluster.shards.Contains(shard.neibShards[i]))
						{
							num2 += shard.neibArea[i];
						}
					}
					List<float> list3 = new List<float>();
					foreach (RFCluster neibCluster in rFCluster.neibClusters)
					{
						float num3 = 0f;
						for (int j = 0; j < shard.neibShards.Count; j++)
						{
							if (neibCluster.shards.Contains(shard.neibShards[j]))
							{
								num3 += shard.neibArea[j];
							}
						}
						list3.Add(num3);
					}
					float num4 = list3.Max();
					if (num2 >= num4)
					{
						continue;
					}
					for (int k = 0; k < list3.Count; k++)
					{
						if (num4 == list3[k])
						{
							list.Add(shard);
							list2.Add(rFCluster.neibClusters[k]);
						}
					}
				}
				if (list.Count > 0)
				{
					for (int l = 0; l < list.Count; l++)
					{
						for (int num5 = rFCluster.shards.Count - 1; num5 >= 0; num5--)
						{
							if (rFCluster.shards[num5] == list[l])
							{
								rFCluster.shards.RemoveAt(num5);
							}
						}
						list2[l].shards.Add(list[l]);
					}
				}
			}
		}
		for (int num6 = clusters.Count - 1; num6 >= 0; num6--)
		{
			if (clusters[num6].shards.Count == 1)
			{
				clusters[num6].shards.Clear();
			}
			if (clusters[num6].shards.Count == 0)
			{
				clusters.RemoveAt(num6);
			}
		}
	}

	private void RoughnessPassClusters(List<RFCluster> clusters)
	{
		RFCluster.SetClusterNeib(clusters, connectivity: true);
		foreach (RFCluster cluster in clusters)
		{
			if (cluster.childClusters.Count <= 2 || cluster.neibClusters.Count == 0)
			{
				continue;
			}
			List<RFCluster> list = new List<RFCluster>();
			List<RFCluster> list2 = new List<RFCluster>();
			foreach (RFCluster childCluster in cluster.childClusters)
			{
				float num = 0f;
				for (int i = 0; i < childCluster.neibClusters.Count; i++)
				{
					if (cluster.childClusters.Contains(childCluster.neibClusters[i]))
					{
						num += childCluster.neibArea[i];
					}
				}
				List<float> list3 = new List<float>();
				foreach (RFCluster neibCluster in cluster.neibClusters)
				{
					float num2 = 0f;
					for (int j = 0; j < childCluster.neibClusters.Count; j++)
					{
						if (neibCluster.childClusters.Contains(childCluster.neibClusters[j]))
						{
							num2 += childCluster.neibArea[j];
						}
					}
					list3.Add(num2);
				}
				float num3 = list3.Max();
				if (num >= num3)
				{
					continue;
				}
				for (int k = 0; k < list3.Count; k++)
				{
					if (num3 == list3[k])
					{
						list.Add(childCluster);
						list2.Add(cluster.neibClusters[k]);
					}
				}
			}
			if (list.Count + 1 >= cluster.childClusters.Count || list.Count <= 0)
			{
				continue;
			}
			for (int l = 0; l < list.Count; l++)
			{
				for (int num4 = cluster.shards.Count - 1; num4 >= 0; num4--)
				{
					if (cluster.childClusters[num4] == list[l])
					{
						cluster.childClusters.RemoveAt(num4);
					}
				}
				list2[l].childClusters.Add(list[l]);
			}
		}
	}

	private void SetSoloShardToCluster(List<RFShard> soloShards, List<RFCluster> childClusters)
	{
		if (soloShards.Count == 0)
		{
			return;
		}
		for (int num = soloShards.Count - 1; num >= 0; num--)
		{
			int neibIndArea = soloShards[num].GetNeibIndArea();
			if (neibIndArea >= 0)
			{
				RFShard item = soloShards[num].neibShards[neibIndArea];
				for (int i = 0; i < childClusters.Count; i++)
				{
					if (childClusters[i].shards.Contains(item))
					{
						childClusters[i].shards.Add(soloShards[num]);
						soloShards.RemoveAt(num);
					}
				}
			}
		}
	}

	private void SetSoloClusterToCluster(List<RFCluster> soloClusters, List<RFCluster> childClusters)
	{
		if (soloClusters.Count == 0)
		{
			return;
		}
		for (int num = soloClusters.Count - 1; num >= 0; num--)
		{
			int neibIndArea = soloClusters[num].GetNeibIndArea();
			if (neibIndArea >= 0)
			{
				RFCluster item = soloClusters[num].neibClusters[neibIndArea];
				for (int i = 0; i < childClusters.Count; i++)
				{
					if (childClusters[i].childClusters.Contains(item))
					{
						childClusters[i].childClusters.Add(soloClusters[num]);
						soloClusters.RemoveAt(num);
					}
				}
			}
		}
	}

	private RFCluster SetupMainCluster(ConnectivityType connect)
	{
		RFCluster rFCluster = RFCluster.SetCluster(base.transform, connect);
		clusterId = 0;
		allShards.Clear();
		allShards.AddRange(rFCluster.shards);
		return rFCluster;
	}

	private void SetClusterNames()
	{
		foreach (RFCluster allCluster in allClusters)
		{
			if (allCluster.id > 0 && allCluster.tm != null)
			{
				allCluster.tm.name = base.gameObject.name + "_cls_" + allCluster.id;
			}
		}
	}

	private void CreateRoot(RFCluster childCluster, Transform parentTm)
	{
		Bounds bounds = (childCluster.bound = GetShardsBound(childCluster.shards, childCluster.childClusters));
		GameObject gameObject = new GameObject();
		childCluster.tm = gameObject.transform;
		childCluster.pos = bounds.center;
		childCluster.tm.position = bounds.center;
		childCluster.tm.parent = parentTm;
		childCluster.rootParent = parentTm;
		foreach (RFShard shard in childCluster.shards)
		{
			shard.tm.parent = childCluster.tm;
		}
	}

	private Bounds GetShardsBound(List<RFShard> shards, List<RFCluster> clusters = null)
	{
		List<Bounds> list = new List<Bounds>();
		foreach (RFShard shard in shards)
		{
			list.Add(shard.bound);
		}
		if (clusters != null)
		{
			foreach (RFCluster cluster in clusters)
			{
				list.Add(cluster.bound);
			}
		}
		return RFCluster.GetBoundsBound(list);
	}

	private List<Vector3> VoronoiPointCloud(Bounds bound, int am)
	{
		Random.InitState(seed + clusterId);
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < am; i++)
		{
			float x = Random.Range(bound.min.x, bound.max.x);
			float y = Random.Range(bound.min.y, bound.max.y);
			float z = Random.Range(bound.min.z, bound.max.z);
			Vector3 item = new Vector3(x, y, z);
			list.Add(item);
		}
		return list;
	}
}
