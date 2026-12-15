using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using Recreate.Scripts.Network.Helpers;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AssetLoader : SingletonMonoBehaviour<AssetLoader>
{
	public delegate GameObject InstantiateGoDelegate(GameObject prefab, Transform parentTransform);

	public delegate GameObject InstantiateGoWithTransformDelegate(GameObject prefab, Vector3 position, Quaternion rotation, Transform parentTransform);

	private InstantiateGoDelegate m_InstantiateGoDelegate;

	private InstantiateGoWithTransformDelegate m_InstantiateGoWithTransformDelegate;

	private Dictionary<string, string> m_SceneOfAssetbundle = new Dictionary<string, string>();

	protected override void OnDestroy()
	{
		base.OnDestroy();
		SceneManager.sceneLoaded -= OnSceneLoaded;
		SceneManager.sceneUnloaded -= OnSceneUnloaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private void OnSceneUnloaded(Scene current)
	{
		if (m_SceneOfAssetbundle.ContainsKey(current.name))
		{
			AssetBundleManager.UnloadAsset(m_SceneOfAssetbundle[current.name]);
		}
	}

	public void SetInstantiateGoDelegate(InstantiateGoDelegate instantiateGoDelegate)
	{
		m_InstantiateGoDelegate = instantiateGoDelegate;
	}

	public void SetInstantiateGoWithTransformDelegate(InstantiateGoWithTransformDelegate instantiateGoWithTransformDelegate)
	{
		m_InstantiateGoWithTransformDelegate = instantiateGoWithTransformDelegate;
	}

	public IEnumerator Initialize()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		SceneManager.sceneLoaded += OnSceneLoaded;
		SceneManager.sceneUnloaded += OnSceneUnloaded;
		AssetBundleLoadManifestOperation request = AssetBundleManager.Initialize();
		if (request != null)
		{
			yield return StartCoroutine(request);
		}
	}

	public GameObject InstantiateGameObjectWithTransform(string assetBundleName, string assetName, Vector3 worldPosition, Quaternion worldRotation)
	{
		assetBundleName = assetBundleName.ToLower();
		GameObject gameObject = AssetBundleManager.LoadAssetFromFile<GameObject>(assetBundleName, assetName);
		if (gameObject == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
			return null;
		}
		return InstantiateGameObject(gameObject, assetBundleName, string.Empty, null, setWorldTransform: true, worldPosition, worldRotation);
	}

	public GameObject InstantiateGameObject(string assetBundleName, string assetName, string gameObjectName, Transform parentTransform = null)
	{
		assetBundleName = assetBundleName.ToLower();
		GameObject gameObject = AssetBundleManager.LoadAssetFromFile<GameObject>(assetBundleName, assetName);
		if (gameObject == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
			return null;
		}
		return InstantiateGameObject(gameObject, assetBundleName, gameObjectName, parentTransform, setWorldTransform: false, Vector3.zero, Quaternion.identity);
	}

	private GameObject InstantiateGameObject(GameObject prefab, string assetBundleName, string gameObjectName, Transform parentTransform, bool setWorldTransform, Vector3 worldPosition, Quaternion worldRotation)
	{
		assetBundleName = assetBundleName.ToLower();
		GameObject gameObject = null;
		gameObject = ((setWorldTransform && m_InstantiateGoWithTransformDelegate != null) ? m_InstantiateGoWithTransformDelegate(prefab, worldPosition, worldRotation, parentTransform) : ((m_InstantiateGoDelegate != null) ? m_InstantiateGoDelegate(prefab, parentTransform) : ((!setWorldTransform) ? UnityEngine.Object.Instantiate(prefab, parentTransform) : UnityEngine.Object.Instantiate(prefab, worldPosition, worldRotation, parentTransform))));
		ReleaseAssetBundleOnDestroy releaseAssetBundleOnDestroy = gameObject.AddComponent<ReleaseAssetBundleOnDestroy>();
		releaseAssetBundleOnDestroy.Initialize(assetBundleName);
		if (!string.IsNullOrEmpty(gameObjectName))
		{
			gameObject.name = gameObjectName;
		}
		BaseNetworkHelper component = gameObject.GetComponent<BaseNetworkHelper>();
		if (component != null)
		{
			component.assetName = prefab.name;
			component.bundleName = assetBundleName;
		}
		return gameObject;
	}

	public IEnumerator InstantiateGameObjectWithTransformAsync(string assetBundleName, string assetName, string gameObjectName, Vector3 worldPosition, Quaternion worldRotation, Action<GameObject> gameObjectInstantiateDone = null)
	{
		assetBundleName = assetBundleName.ToLower();
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync(assetBundleName, assetName, typeof(GameObject));
		if (request == null)
		{
			yield break;
		}
		yield return request;
		GameObject prefab = request.GetAsset<GameObject>();
		if (prefab == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
			yield break;
		}
		GameObject go = InstantiateGameObject(prefab, assetBundleName, gameObjectName, null, setWorldTransform: true, worldPosition, worldRotation);
		if (go != null && gameObjectInstantiateDone != null)
		{
			gameObjectInstantiateDone(go);
		}
	}

	public IEnumerator InstantiateGameObjectAsync(string assetBundleName, string assetName, string gameObjectName, Transform parentTransform = null, Action<GameObject> gameObjectInstantiateDone = null)
	{
		assetBundleName = assetBundleName.ToLower();
		_ = Time.realtimeSinceStartup;
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync(assetBundleName, assetName, typeof(GameObject));
		if (request == null)
		{
			yield break;
		}
		yield return request;
		GameObject prefab = request.GetAsset<GameObject>();
		if (prefab == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
			yield break;
		}
		GameObject go = InstantiateGameObject(prefab, assetBundleName, gameObjectName, parentTransform, setWorldTransform: false, Vector3.zero, Quaternion.identity);
		if (go != null && gameObjectInstantiateDone != null)
		{
			gameObjectInstantiateDone(go);
		}
	}

	public IEnumerator LoadLevelAsync(string assetBundleName, string levelName, bool isAdditive)
	{
		assetBundleName = assetBundleName.ToLower();
		float startTime = Time.realtimeSinceStartup;
		if (!m_SceneOfAssetbundle.ContainsKey(levelName))
		{
			m_SceneOfAssetbundle.Add(levelName, assetBundleName);
		}
		if (m_SceneOfAssetbundle[levelName] != assetBundleName)
		{
			Debug.LogErrorFormat("Loading scene {0} of bundle {1} does not match exist bundle {2}", levelName, assetBundleName, m_SceneOfAssetbundle[levelName]);
		}
		AssetBundleLoadOperation request = AssetBundleManager.LoadLevelAsync(assetBundleName, levelName, isAdditive);
		if (request != null)
		{
			yield return StartCoroutine(request);
			float elapsedTime = Time.realtimeSinceStartup - startTime;
			Debug.LogFormat("[AssetLoader] Finished loading scene {0} in {1} seconds", levelName, elapsedTime);
		}
	}

	public void LoadLevel(string assetBundleName, string levelName, bool isAdditive)
	{
		assetBundleName = assetBundleName.ToLower();
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (!m_SceneOfAssetbundle.ContainsKey(levelName))
		{
			m_SceneOfAssetbundle.Add(levelName, assetBundleName);
		}
		if (m_SceneOfAssetbundle[levelName] != assetBundleName)
		{
			Debug.LogErrorFormat("Loading scene {0} of bundle {1} does not match exist bundle {2}", levelName, assetBundleName, m_SceneOfAssetbundle[levelName]);
		}
		AssetBundleManager.LoadLevel(assetBundleName, levelName, isAdditive);
		float num = Time.realtimeSinceStartup - realtimeSinceStartup;
		Debug.LogFormat("Finished loading scene {0} in {1} seconds", levelName, num);
	}

	public T LoadStaticSubAsset<T>(string assetBundleName, string assetName, string subAssetName, bool releaseAfterLoad = true) where T : UnityEngine.Object
	{
		assetBundleName = assetBundleName.ToLower();
		T val = AssetBundleManager.LoadSubAssets<T>(assetBundleName, assetName, subAssetName);
		if (val == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
		}
		if (releaseAfterLoad)
		{
			AssetBundleManager.UnloadAsset(assetBundleName);
		}
		return val;
	}

	public T LoadStaticAsset<T>(string assetBundleName, string assetName, bool releaseAfterLoad = true) where T : UnityEngine.Object
	{
		assetBundleName = assetBundleName.ToLower();
		T val = AssetBundleManager.LoadAssetFromFile<T>(assetBundleName, assetName);
		if (val == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
		}
		if (releaseAfterLoad)
		{
			AssetBundleManager.UnloadAsset(assetBundleName);
		}
		return val;
	}

	public IEnumerator LoadStaticAssetAsync<T>(string assetBundleName, string assetName, Action<T> loadCallback, bool releaseAfterLoad = true) where T : UnityEngine.Object
	{
		assetBundleName = assetBundleName.ToLower();
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		AssetBundleLoadAssetOperation request = AssetBundleManager.LoadAssetAsync(assetBundleName, assetName, typeof(T));
		if (request == null)
		{
			yield break;
		}
		yield return request;
		T asset = request.GetAsset<T>();
		if (asset == null)
		{
			Debug.LogErrorFormat("Asset {0} in bundle {1} is not loaded correctly", assetName, assetBundleName);
			yield break;
		}
		loadCallback?.Invoke(asset);
		if (releaseAfterLoad)
		{
			AssetBundleManager.UnloadAsset(assetBundleName);
		}
	}
}
