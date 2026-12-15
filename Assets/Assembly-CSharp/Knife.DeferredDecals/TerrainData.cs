using UnityEngine;

namespace Knife.DeferredDecals;

public struct TerrainData
{
	public int heightmapIndex;

	public Matrix4x4 world2Terrain;

	public Vector3 terrainSize;

	public static int Size
	{
		get
		{
			int num = 0;
			num += 4;
			num += 64;
			return num + 12;
		}
	}
}
