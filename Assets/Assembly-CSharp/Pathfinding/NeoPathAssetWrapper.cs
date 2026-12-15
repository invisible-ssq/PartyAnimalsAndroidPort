using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using ConfigData;
using UnityEngine;

namespace Pathfinding;

public class NeoPathAssetWrapper : MonoBehaviour, GameStateManager.IGamePhaseChangeCallBacks
{
	public static Action<string> onNavMeshAndHeightMapLoaded = null;

	private AstarPath m_AstarPath;

	private void Awake()
	{
		AstarPath component = GetComponent<AstarPath>();
		component.afterAStarPathPrepared = (Action<AstarPath>)Delegate.Combine(component.afterAStarPathPrepared, new Action<AstarPath>(AfterAStarPathPrepared));
	}

	private void Start()
	{
		AstarPath component = GetComponent<AstarPath>();
		component.enabled = true;
	}

	protected void AfterAStarPathPrepared(AstarPath path)
	{
		StartCoroutine(AfterAStarPathPreparedImpl(path));
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		}
	}

	protected IEnumerator AfterAStarPathPreparedImpl(AstarPath path)
	{
		int retryCount = 0;
		m_AstarPath = path;
		while (SingletonMonoBehaviour<StaticGameInfo>.singleton == null || SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene == null)
		{
			if (retryCount > 10)
			{
				yield break;
			}
			retryCount++;
			yield return new WaitForSeconds(1f);
		}
		string sceneName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentSelectableScene.sceneName;
		string typeName = SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType.ToString();
		AiSceneAotLoadData aotData = new AiSceneAotLoadData();
		Dictionary<int, AiSceneAotLoadData> aiAotTable = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAiSceneAotLoadData();
		foreach (AiSceneAotLoadData sceneData in aiAotTable.Values)
		{
			if (sceneData.map.ToLower().Contains(sceneName.ToLower()) && sceneData.gameType.ToLower().Contains(typeName.ToLower()))
			{
				aotData = sceneData;
				break;
			}
		}
		if (string.IsNullOrEmpty(aotData.map))
		{
			Debug.LogError("NeoPathAssetWrapper find scene " + sceneName + " aot data failed.");
			yield break;
		}
		TextAsset navmesh = AssetBundleManager.LoadAssetFromFile<TextAsset>("aimodule", aotData.assetBundle_NavMesh);
		byte[] bytes2 = navmesh.bytes;
		try
		{
			m_AstarPath.data.DeserializeGraphs(bytes2);
		}
		catch (Exception ex)
		{
			Exception e2 = ex;
			Debug.LogError("Failed to deserialize graphs");
			Debug.LogException(e2);
			m_AstarPath.data.SetData(null);
		}
		TextAsset heightmap = AssetBundleManager.LoadAssetFromFile<TextAsset>("aimodule", aotData.assetBundle_HeightMap);
		bytes2 = heightmap.bytes;
		try
		{
			int width = 1024;
			int height = 1024;
			float[] floatArray = new float[bytes2.Length / 4];
			Buffer.BlockCopy(bytes2, 0, floatArray, 0, bytes2.Length);
			if (floatArray.Length != width * height)
			{
				throw new Exception("DeserializeHeightMap error");
			}
			if (m_AstarPath.data == null)
			{
				throw new Exception("DeserializeHeightMap error");
			}
			if (m_AstarPath.data.recastGraph == null)
			{
				throw new Exception("DeserializeHeightMap error");
			}
			RecastGraph graph = m_AstarPath.data.recastGraph;
			Vector3 graphOriginMin = graph.CalculateTransform().Transform(Vector3.zero);
			Vector3 graphUp = graph.CalculateTransform().TransformVector(Vector3.up);
			Vector3 graphRight = graph.CalculateTransform().TransformVector(Vector3.right);
			Vector3 graphForward = graph.CalculateTransform().TransformVector(Vector3.forward);
			HeightField heightField = new HeightField(floatArray, width, height, graphOriginMin, graphForward, graphRight, graphUp, graph.forcedBoundsSize);
			graph.heightField = heightField;
		}
		catch (Exception ex)
		{
			Exception e = ex;
			Debug.LogError("Failed to deserialize graphs");
			Debug.LogException(e);
		}
		if (onNavMeshAndHeightMapLoaded != null)
		{
			onNavMeshAndHeightMapLoaded(aotData.map);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState == GameStateManager.GameState.Ending)
		{
			LoadScoreBoardSceneGraph();
		}
	}

	private void LoadScoreBoardSceneGraph()
	{
		TextAsset textAsset = AssetBundleManager.LoadAssetFromFile<TextAsset>("aimodule", "graph_scoreboard");
		byte[] bytes = textAsset.bytes;
		try
		{
			m_AstarPath.data.DeserializeGraphs(bytes);
		}
		catch (Exception exception)
		{
			Debug.LogError("Failed to deserialize graphs");
			Debug.LogException(exception);
			m_AstarPath.data.SetData(null);
		}
	}
}
