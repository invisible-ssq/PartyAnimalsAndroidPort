using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AssetBundles;

public class AssetBundleManager : MonoBehaviour
{
	private static AssetBundleManifest s_AssetBundleManifest = null;

	private static Dictionary<string, LoadedAssetBundle> s_LoadedAssetBundles = new Dictionary<string, LoadedAssetBundle>();

	private static Dictionary<string, string> s_AsyncLoadingErrors = new Dictionary<string, string>();

	private static Dictionary<string, AssetBundleAsyncLoadOperation> s_AsyncLoadingOperations = new Dictionary<string, AssetBundleAsyncLoadOperation>();

	private static List<AssetBundleLoadOperation> s_InProgressOperations = new List<AssetBundleLoadOperation>();

	private static Dictionary<string, string[]> s_Dependencies = new Dictionary<string, string[]>();

	private static List<string> s_DeletingAssetBundles = new List<string>();

	private const float kDeleteDelay = 5f;

	private static string baseLocalPath { get; set; } = string.Empty;


	public static AssetBundleManifest assetBundleManifestObject
	{
		set
		{
			s_AssetBundleManifest = value;
		}
	}

	public static bool isInitialized => s_AssetBundleManifest != null;

	private static string GetStreamingAssetsPath()
	{
		return Application.streamingAssetsPath;
	}

	private static void SetSourceAssetBundleDirectory(string relativePath)
	{
		baseLocalPath = GetStreamingAssetsPath() + "/" + relativePath;
	}

	public static LoadedAssetBundle GetLoadedAssetBundle(string assetBundleName, out string error)
	{
		if (s_AsyncLoadingErrors.TryGetValue(assetBundleName, out error))
		{
			return null;
		}
		s_LoadedAssetBundles.TryGetValue(assetBundleName, out var value);
		if (value == null)
		{
			return null;
		}
		if (!s_Dependencies.TryGetValue(assetBundleName, out var value2))
		{
			return value;
		}
		string[] array = value2;
		foreach (string key in array)
		{
			if (s_AsyncLoadingErrors.TryGetValue(key, out error))
			{
				return null;
			}
			s_LoadedAssetBundles.TryGetValue(key, out var value3);
			if (value3 == null)
			{
				return null;
			}
		}
		return value;
	}

	public static AssetBundleLoadManifestOperation Initialize()
	{
		return Initialize(Utility.GetPlatformName());
	}

	private static AssetBundleLoadManifestOperation Initialize(string manifestAssetBundleName)
	{
		GameObject target = new GameObject("AssetBundleManager", typeof(AssetBundleManager));
		UnityEngine.Object.DontDestroyOnLoad(target);
		SetSourceAssetBundleDirectory("AssetBundles/" + Utility.GetPlatformName());
		LoadAssetBundle(manifestAssetBundleName, isLoadingAssetBundleManifest: true);
		AssetBundleLoadManifestOperation assetBundleLoadManifestOperation = new AssetBundleLoadManifestOperation(manifestAssetBundleName, "AssetBundleManifest", typeof(AssetBundleManifest));
		s_InProgressOperations.Add(assetBundleLoadManifestOperation);
		return assetBundleLoadManifestOperation;
	}

	private static void LoadAssetBundle(string assetBundleName)
	{
		LoadAssetBundle(assetBundleName, isLoadingAssetBundleManifest: false);
	}

	private static void LoadAssetBundle(string assetBundleName, bool isLoadingAssetBundleManifest)
	{
		if (!isLoadingAssetBundleManifest && s_AssetBundleManifest == null)
		{
			Debug.LogError("[AssetBundleManager] Please initialize AssetBundleManifest by calling AssetBundleManager.Initialize()");
		}
		else if (!LoadAssetBundleInternal(assetBundleName, isLoadingAssetBundleManifest) && !isLoadingAssetBundleManifest)
		{
			LoadDependencies(assetBundleName);
		}
	}

	private static bool LoadAssetBundleInternal(string assetBundleName, bool isLoadingAssetBundleManifest)
	{
		s_LoadedAssetBundles.TryGetValue(assetBundleName, out var value);
		if (value != null)
		{
			value.IncreaseReferenceCount();
			if (s_DeletingAssetBundles.Contains(assetBundleName))
			{
				s_DeletingAssetBundles.Remove(assetBundleName);
			}
			return true;
		}
		if (s_AsyncLoadingOperations.ContainsKey(assetBundleName))
		{
			s_AsyncLoadingOperations[assetBundleName]?.IncreaseReferencedCount();
			return true;
		}
		string text = Path.Combine(baseLocalPath, assetBundleName);
		if (File.Exists(text))
		{
			AssetBundleCreateRequest assetBundleCreateRequest = null;
			FileStream fileStream = null;
			if (Debug.isDebugBuild)
			{
				assetBundleCreateRequest = AssetBundle.LoadFromFileAsync(text);
			}
			else
			{
				fileStream = new EncryptionStream(text, FileMode.Open, FileAccess.Read, assetBundleName);
				assetBundleCreateRequest = AssetBundle.LoadFromStreamAsync(fileStream);
			}
			AssetBundleLoadFromFileOperation assetBundleLoadFromFileOperation = new AssetBundleLoadFromFileOperation(assetBundleName, text, assetBundleCreateRequest, fileStream);
			s_InProgressOperations.Add(assetBundleLoadFromFileOperation);
			s_AsyncLoadingOperations.Add(assetBundleName, assetBundleLoadFromFileOperation);
		}
		return false;
	}

	private static void LoadDependencies(string assetBundleName, bool isFromFile = false)
	{
		if (s_AssetBundleManifest == null)
		{
			Debug.LogError("[AssetBundleManager] Please initialize AssetBundleManifest by calling AssetBundleManager.Initialize()");
			return;
		}
		string[] allDependencies = s_AssetBundleManifest.GetAllDependencies(assetBundleName);
		if (allDependencies.Length == 0)
		{
			return;
		}
		if (!s_Dependencies.ContainsKey(assetBundleName))
		{
			s_Dependencies.Add(assetBundleName, allDependencies);
		}
		for (int i = 0; i < allDependencies.Length; i++)
		{
			if (isFromFile)
			{
				LoadAssetBundleFromFile(allDependencies[i], isDependency: true);
			}
			else
			{
				LoadAssetBundleInternal(allDependencies[i], isLoadingAssetBundleManifest: false);
			}
		}
	}

	private void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		int num = 0;
		while (num < s_InProgressOperations.Count)
		{
			AssetBundleLoadOperation assetBundleLoadOperation = s_InProgressOperations[num];
			if (assetBundleLoadOperation.Update())
			{
				num++;
				continue;
			}
			s_InProgressOperations.RemoveAt(num);
			ProcessFinishedOperation(assetBundleLoadOperation);
		}
		int num2 = 0;
		while (num2 < s_DeletingAssetBundles.Count)
		{
			if (string.IsNullOrEmpty(s_DeletingAssetBundles[num2]))
			{
				s_DeletingAssetBundles.RemoveAt(num2);
				continue;
			}
			s_LoadedAssetBundles.TryGetValue(s_DeletingAssetBundles[num2], out var value);
			if (value == null)
			{
				s_DeletingAssetBundles.RemoveAt(num2);
			}
			else if (realtimeSinceStartup - value.m_DeleteTime > 5f)
			{
				value.OnUnload();
				s_LoadedAssetBundles.Remove(s_DeletingAssetBundles[num2]);
				if (s_Dependencies.ContainsKey(s_DeletingAssetBundles[num2]))
				{
					string[] array = s_Dependencies[s_DeletingAssetBundles[num2]];
					string[] array2 = array;
					foreach (string assetBundleName in array2)
					{
						UnloadAsset(assetBundleName);
					}
					s_Dependencies.Remove(s_DeletingAssetBundles[num2]);
				}
				s_DeletingAssetBundles.RemoveAt(num2);
			}
			else
			{
				num2++;
			}
		}
	}

	private static void ProcessFinishedOperation(AssetBundleLoadOperation operation)
	{
		if (!(operation is AssetBundleAsyncLoadOperation assetBundleAsyncLoadOperation))
		{
			return;
		}
		if (string.IsNullOrEmpty(assetBundleAsyncLoadOperation.error))
		{
			s_LoadedAssetBundles.TryGetValue(assetBundleAsyncLoadOperation.assetBundleName, out var value);
			if (value == null)
			{
				s_LoadedAssetBundles.Add(assetBundleAsyncLoadOperation.assetBundleName, assetBundleAsyncLoadOperation.loadedAssetBundle);
			}
			else
			{
				for (int i = 0; i < assetBundleAsyncLoadOperation.GetReferencedCount(); i++)
				{
					value.IncreaseReferenceCount();
				}
			}
		}
		else
		{
			string value2 = "Failed downloading bundle " + assetBundleAsyncLoadOperation.assetBundleName + " from " + assetBundleAsyncLoadOperation.GetSourceURI() + ": " + assetBundleAsyncLoadOperation.error;
			s_AsyncLoadingErrors.Add(assetBundleAsyncLoadOperation.assetBundleName, value2);
		}
		s_AsyncLoadingOperations.Remove(assetBundleAsyncLoadOperation.assetBundleName);
	}

	public static T LoadAssetFromFile<T>(string assetBundleName, string assetName) where T : UnityEngine.Object
	{
		LoadedAssetBundle loadedAssetBundle = LoadAssetBundleFromFile(assetBundleName);
		if (loadedAssetBundle == null)
		{
			Debug.LogErrorFormat("[AssetBundleManager] Failed to load asset bundle {0}", assetBundleName);
			return null;
		}
		return loadedAssetBundle.m_AssetBundle.LoadAsset<T>(assetName);
	}

	public static IEnumerator LoadGameObjectAsync(string assetBundleName, string assetName, Action<GameObject> callback)
	{
		AssetBundleLoadAssetOperation request = LoadAssetAsync(assetBundleName, assetName, typeof(GameObject));
		if (request == null)
		{
			callback?.Invoke(null);
			yield break;
		}
		yield return request;
		callback?.Invoke(request.GetAsset<GameObject>());
	}

	public static T[] LoadAllAssetsFromFile<T>(string assetBundleName) where T : UnityEngine.Object
	{
		LoadedAssetBundle loadedAssetBundle = LoadAssetBundleFromFile(assetBundleName);
		if (loadedAssetBundle == null)
		{
			Debug.LogErrorFormat("[AssetBundleManager] Failed to load asset bundle {0}", assetBundleName);
			return null;
		}
		return loadedAssetBundle.m_AssetBundle.LoadAllAssets<T>();
	}

	public static T LoadSubAssets<T>(string assetBundleName, string assetName, string subAssetName) where T : UnityEngine.Object
	{
		T[] source = LoadSubAssets<T>(assetBundleName, assetName);
		return source.FirstOrDefault((T subAsset) => subAsset.name == subAssetName);
	}

	public static T[] LoadSubAssets<T>(string assetBundleName, string assetName) where T : UnityEngine.Object
	{
		LoadedAssetBundle loadedAssetBundle = LoadAssetBundleFromFile(assetBundleName);
		if (loadedAssetBundle == null)
		{
			Debug.LogErrorFormat("[AssetBundleManager] Failed to load asset bundle {0}", assetBundleName);
			return null;
		}
		return loadedAssetBundle.m_AssetBundle.LoadAssetWithSubAssets<T>(assetName);
	}

	private static LoadedAssetBundle LoadAssetBundleFromFile(string assetBundleName, bool isDependency = false)
	{
		string error;
		LoadedAssetBundle value = GetLoadedAssetBundle(assetBundleName, out error);
		if (value == null)
		{
			string text = baseLocalPath;
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			text += assetBundleName;
			if (s_Dependencies.ContainsKey(assetBundleName) && !isDependency)
			{
				string[] array = s_Dependencies[assetBundleName];
				foreach (string key in array)
				{
					if (s_LoadedAssetBundles.TryGetValue(key, out var value2))
					{
						value2.SetDecreaseDelay();
					}
				}
			}
			if (!isDependency)
			{
				LoadDependencies(assetBundleName, isFromFile: true);
			}
			if (s_LoadedAssetBundles.TryGetValue(assetBundleName, out value))
			{
				value.IncreaseReferenceCount();
				if (s_DeletingAssetBundles.Contains(assetBundleName))
				{
					s_DeletingAssetBundles.Remove(assetBundleName);
				}
			}
			else
			{
				AssetBundle assetBundle = null;
				if (s_AsyncLoadingOperations.ContainsKey(assetBundleName))
				{
					assetBundle = s_AsyncLoadingOperations[assetBundleName].SyncAccessAssetBundle();
				}
				FileStream fileStream = null;
				if (assetBundle == null)
				{
					if (Debug.isDebugBuild)
					{
						assetBundle = AssetBundle.LoadFromFile(text);
					}
					else
					{
						fileStream = new EncryptionStream(text, FileMode.Open, FileAccess.Read, assetBundleName);
						assetBundle = AssetBundle.LoadFromStream(fileStream);
					}
				}
				if (assetBundle == null)
				{
					return null;
				}
				value = new LoadedAssetBundle(assetBundle, fileStream);
				s_LoadedAssetBundles.Add(assetBundleName, value);
			}
		}
		else
		{
			value.IncreaseReferenceCount();
			if (s_DeletingAssetBundles.Contains(assetBundleName))
			{
				s_DeletingAssetBundles.Remove(assetBundleName);
			}
		}
		return value;
	}

	public static AssetBundleLoadAssetOperation LoadAssetAsync(string assetBundleName, string assetName, Type type)
	{
		AssetBundleLoadAssetOperation assetBundleLoadAssetOperation = null;
		LoadAssetBundle(assetBundleName);
		assetBundleLoadAssetOperation = new AssetBundleLoadAssetOperationFull(assetBundleName, assetName, type);
		s_InProgressOperations.Add(assetBundleLoadAssetOperation);
		return assetBundleLoadAssetOperation;
	}

	public static AssetBundleLoadOperation LoadLevelAsync(string assetBundleName, string levelName, bool isAdditive)
	{
		Debug.LogFormat("[AssetBundleManager] Loading {0} from {1} bundle", levelName, assetBundleName);
		AssetBundleLoadOperation assetBundleLoadOperation = null;
		LoadAssetBundle(assetBundleName);
		assetBundleLoadOperation = new AssetBundleLoadLevelOperation(assetBundleName, levelName, isAdditive);
		s_InProgressOperations.Add(assetBundleLoadOperation);
		return assetBundleLoadOperation;
	}

	public static void LoadLevel(string assetBundleName, string levelName, bool isAdditive)
	{
		Debug.LogFormat("[AssetBundleManager] Loading {0} from {1} bundle", levelName, assetBundleName);
		LoadAssetBundleFromFile(assetBundleName);
		SceneManager.LoadScene(levelName);
	}

	public static void UnloadAsset(string assetBundleName)
	{
		if (string.IsNullOrEmpty(assetBundleName))
		{
			Debug.Log("[AssetBundleManager] Unloading asset name is empty!");
			return;
		}
		s_LoadedAssetBundles.TryGetValue(assetBundleName, out var value);
		if (value == null)
		{
			return;
		}
		if (value.IsReadyToUnload())
		{
			Debug.LogErrorFormat("[AssetBundleManager] Unloading bundle {0} more than allowed times", assetBundleName);
		}
		value.DecreaseReferenceCount();
		if (value.IsReadyToUnload() && !s_AsyncLoadingOperations.ContainsKey(assetBundleName))
		{
			value.m_DeleteTime = Time.realtimeSinceStartup;
			if (!s_DeletingAssetBundles.Contains(assetBundleName))
			{
				s_DeletingAssetBundles.Add(assetBundleName);
			}
		}
	}
}
