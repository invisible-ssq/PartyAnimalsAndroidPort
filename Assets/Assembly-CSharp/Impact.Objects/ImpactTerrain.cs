using System;
using System.Collections.Generic;
using Impact.Materials;
using Impact.Utility;
using UnityEngine;

namespace Impact.Objects;

[AddComponentMenu("Impact/Impact Terrain", 0)]
public class ImpactTerrain : ImpactObjectBase
{
	[SerializeField]
	private Terrain _terrain;

	[SerializeField]
	private List<ImpactMaterialBase> _terrainMaterials = new List<ImpactMaterialBase>();

	private float[,,] cachedAlphamaps;

	private ImpactMaterialComposition[] compositionBuffer;

	public Terrain Terrain
	{
		get
		{
			return _terrain;
		}
		set
		{
			_terrain = value;
		}
	}

	public TerrainData TerrainData
	{
		get
		{
			if (Terrain != null)
			{
				return Terrain.terrainData;
			}
			return null;
		}
	}

	public List<ImpactMaterialBase> TerrainMaterials => _terrainMaterials;

	protected override void Awake()
	{
		base.Awake();
		RefreshCachedAlphamaps();
	}

	public void RefreshCachedAlphamaps()
	{
		cachedAlphamaps = TerrainData.GetAlphamaps(0, 0, TerrainData.alphamapResolution, TerrainData.alphamapResolution);
		compositionBuffer = new ImpactMaterialComposition[TerrainData.terrainLayers.Length];
	}

	public void SyncTerrainLayersAndMaterialsList()
	{
		if (TerrainData == null)
		{
			return;
		}
		TerrainLayer[] terrainLayers = TerrainData.terrainLayers;
		int num = terrainLayers.Length;
		int count = TerrainMaterials.Count;
		int num2 = num - count;
		if (num2 > 0)
		{
			for (int i = 0; i < num2; i++)
			{
				TerrainMaterials.Add(null);
			}
		}
		else if (num2 < 0)
		{
			TerrainMaterials.RemoveRange(terrainLayers.Length, -num2);
		}
	}

	public override int GetMaterialCompositionNonAlloc(Vector3 point, ImpactMaterialComposition[] results)
	{
		Vector2Int alphamapIndicesAtPoint = getAlphamapIndicesAtPoint(point);
		int num = Mathf.Min(results.Length, compositionBuffer.Length);
		int num2 = 0;
		float num3 = 0f;
		for (int j = 0; j < compositionBuffer.Length; j++)
		{
			compositionBuffer[j].CompositionValue = 0f;
			compositionBuffer[j].Material = null;
		}
		for (int k = 0; k < compositionBuffer.Length; k++)
		{
			IImpactMaterial i = TerrainMaterials[k];
			float num4 = cachedAlphamaps[alphamapIndicesAtPoint.y, alphamapIndicesAtPoint.x, k];
			int num5 = compositionBuffer.IndexOf((ImpactMaterialComposition p) => p.Material == i);
			if (num5 > -1)
			{
				compositionBuffer[num5].CompositionValue += num4;
			}
			else
			{
				compositionBuffer[k].CompositionValue = num4;
				compositionBuffer[k].Material = i;
			}
			if (num2 < num)
			{
				num3 += num4;
				num2++;
			}
		}
		Array.Sort(compositionBuffer, (ImpactMaterialComposition a, ImpactMaterialComposition b) => b.CompositionValue.CompareTo(a.CompositionValue));
		for (int l = 0; l < num; l++)
		{
			compositionBuffer[l].CompositionValue = Mathf.Clamp01(compositionBuffer[l].CompositionValue / num3);
			results[l] = compositionBuffer[l];
		}
		return num;
	}

	public override IImpactMaterial GetPrimaryMaterial(Vector3 point)
	{
		Vector2Int alphamapIndicesAtPoint = getAlphamapIndicesAtPoint(point);
		float num = 0f;
		int index = -1;
		for (int i = 0; i < TerrainMaterials.Count; i++)
		{
			if (cachedAlphamaps[alphamapIndicesAtPoint.y, alphamapIndicesAtPoint.x, i] > num)
			{
				num = cachedAlphamaps[alphamapIndicesAtPoint.y, alphamapIndicesAtPoint.x, i];
				index = i;
			}
		}
		return TerrainMaterials[index];
	}

	public override IImpactMaterial GetPrimaryMaterial()
	{
		if (TerrainMaterials.Count > 0)
		{
			return TerrainMaterials[0];
		}
		return null;
	}

	private Vector2Int getAlphamapIndicesAtPoint(Vector3 point)
	{
		Vector3 position = _terrain.transform.position;
		Vector2Int result = default(Vector2Int);
		result.x = (int)((point.x - position.x) / TerrainData.size.x * (float)TerrainData.alphamapWidth);
		result.y = (int)((point.z - position.z) / TerrainData.size.z * (float)TerrainData.alphamapHeight);
		return result;
	}
}
