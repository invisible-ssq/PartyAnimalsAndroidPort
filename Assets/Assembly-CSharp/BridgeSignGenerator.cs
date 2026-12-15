using System.Collections.Generic;
using UnityEngine;

public class BridgeSignGenerator : MonoBehaviour
{
	private List<BridgeSign> m_TerrainSignList = new List<BridgeSign>();

	private int m_NextStartIndexForDisplay = 0;

	private int m_NextStartIndex = 0;

	public int signCountPerTerrain { get; set; }

	public float signIntervalPosX { get; set; }

	public int distanceOffset { get; set; }

	public int nextStartIndex
	{
		set
		{
			if ((!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null) || !SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient) && m_NextStartIndex != value)
			{
				m_NextStartIndex = value;
			}
		}
	}

	private void Start()
	{
		for (int i = 0; i < signCountPerTerrain; i++)
		{
			GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("BridgeSign", "BridgeSign", $"BridgeSign{i}", base.transform);
			Transform component = gameObject.GetComponent<Transform>();
			component.localPosition = new Vector3(-1f * signIntervalPosX * (float)i, 0f, 0f);
			BridgeSign component2 = gameObject.GetComponent<BridgeSign>();
			m_TerrainSignList.Add(component2);
		}
	}

	private void Update()
	{
		if (m_NextStartIndexForDisplay != m_NextStartIndex)
		{
			SetSignValue(m_NextStartIndex);
		}
	}

	private void SetSignValue(int startIndex)
	{
		Debug.Log($"[BridgeSignGenerator] SetSignValue startIndex:{startIndex}");
		for (int i = 0; i < m_TerrainSignList.Count; i++)
		{
			BridgeSign bridgeSign = m_TerrainSignList[i];
			bridgeSign.SetValue((startIndex - i) * distanceOffset);
		}
		m_NextStartIndexForDisplay = startIndex;
	}
}
