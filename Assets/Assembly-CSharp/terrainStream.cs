using UnityEngine;

public class terrainStream : MonoBehaviour
{
	public void streamToTerrainTrees()
	{
		TerrainData terrainData = GetComponent<Terrain>().terrainData;
		TreeInstance[] treeInstances = terrainData.treeInstances;
		for (int i = 0; i < treeInstances.Length; i++)
		{
			TreeInstance treeInstance = treeInstances[i];
			instanceStream[] componentsInChildren = terrainData.treePrototypes[treeInstance.prototypeIndex].prefab.GetComponentsInChildren<instanceStream>();
			foreach (instanceStream instanceStream2 in componentsInChildren)
			{
				instanceStream2.rebuildForTerrain();
			}
		}
	}

	private void Start()
	{
		TerrainData terrainData = GetComponent<Terrain>().terrainData;
		TreeInstance[] treeInstances = terrainData.treeInstances;
		for (int i = 0; i < treeInstances.Length; i++)
		{
			TreeInstance treeInstance = treeInstances[i];
			instanceStream[] componentsInChildren = terrainData.treePrototypes[treeInstance.prototypeIndex].prefab.GetComponentsInChildren<instanceStream>();
			foreach (instanceStream instanceStream2 in componentsInChildren)
			{
				instanceStream2.rebuildForTerrain();
			}
		}
	}

	private void Update()
	{
	}
}
