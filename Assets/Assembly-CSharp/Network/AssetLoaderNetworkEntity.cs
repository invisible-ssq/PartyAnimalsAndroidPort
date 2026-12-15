using Recreate.Scripts.Network.Helpers;
using UnityEngine;

namespace Network;

public class AssetLoaderNetworkEntity : MonoBehaviour
{
	private void Awake()
	{
		if (BoltNetwork.isServer)
		{
			SingletonMonoBehaviour<AssetLoader>.singleton.SetInstantiateGoDelegate(BoltInstantiateGo);
			SingletonMonoBehaviour<AssetLoader>.singleton.SetInstantiateGoWithTransformDelegate(BoltInstantiateGoWithTransform);
		}
	}

	private static GameObject BoltInstantiateGo(GameObject prefab, Transform parentTransform)
	{
		return BoltInstantiateGoWithTransform(prefab, prefab.transform.position, prefab.transform.rotation, parentTransform);
	}

	private static GameObject BoltInstantiateGoWithTransform(GameObject prefab, Vector3 position, Quaternion rotation, Transform parentTransform)
	{
		BoltEntity component = prefab.GetComponent<BoltEntity>();
		BaseNetworkHelper component2 = prefab.GetComponent<BaseNetworkHelper>();
		Debug.LogFormat("Spawn {0}, has boltEntity = {1}, has helper = {2}", prefab.name, component != null, component2 != null);
		if (component != null && component2 == null)
		{
			GameObject gameObject = BoltNetwork.Instantiate(prefab, position, rotation);
			BoltEntity component3 = gameObject.GetComponent<BoltEntity>();
			component3.SetScopeAll(inScope: true);
			return gameObject;
		}
		return Object.Instantiate(prefab, position, rotation, parentTransform);
	}
}
