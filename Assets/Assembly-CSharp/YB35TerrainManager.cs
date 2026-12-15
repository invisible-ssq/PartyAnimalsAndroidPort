using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class YB35TerrainManager : MonoBehaviour
{
	public GameObject gridObj;

	public int gridCount = 4;

	private float gridLength = 10f;

	public float terrainMoveSpeed = 5f;

	private List<GameObject> terrains = new List<GameObject>();

	private List<float> xPos = new List<float>();

	private List<float> zPos = new List<float>();

	private void Start()
	{
		float num = 0f - ((float)gridCount * gridLength / 2f - 0.5f * gridLength);
		float num2 = 0f - ((float)gridCount * gridLength / 2f - 0.5f * gridLength);
		for (int i = 0; i < gridCount; i++)
		{
			xPos.Add(num + (float)i * gridLength);
			zPos.Add(num2 + (float)i * gridLength);
		}
		for (int j = 0; j < gridCount * gridCount; j++)
		{
			GameObject item = Object.Instantiate(gridObj, base.transform);
			terrains.Add(item);
		}
	}

	private void Update()
	{
		if (terrains.Count == 0)
		{
			return;
		}
		for (int i = 0; i < xPos.Count; i++)
		{
			xPos[i] -= Time.deltaTime * terrainMoveSpeed;
			if (xPos[i] <= 0f - ((float)gridCount * gridLength / 2f + 0.5f * gridLength))
			{
				xPos[i] = xPos.Max() + gridLength;
			}
			for (int j = 0; j < gridCount; j++)
			{
				terrains[i * gridCount + j].transform.localPosition = new Vector3(xPos[i], 0f, zPos[j]);
			}
		}
	}
}
