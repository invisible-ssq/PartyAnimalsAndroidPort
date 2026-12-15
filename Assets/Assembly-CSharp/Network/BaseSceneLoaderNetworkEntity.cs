using System;
using UnityEngine;

namespace Network;

public class BaseSceneLoaderNetworkEntity : BaseNetworkEntityWithoutState
{
	private BaseSceneLoader m_BaseSceneLoader;

	protected override void Awake()
	{
		base.Awake();
		m_BaseSceneLoader = GetComponent<BaseSceneLoader>();
		if (BoltNetwork.isServer)
		{
			m_BaseSceneLoader.isDisabled = true;
			m_BaseSceneLoader.slowMotioDisabled = true;
		}
		m_BaseSceneLoader.commonManagerGo.AddComponent<SubSceneLoaderNetworkEntity>();
	}

	protected virtual void Start()
	{
		m_BaseSceneLoader.commonManagerGo.AddComponent<CameraManagerNetworkEntity>();
		if (!BoltNetwork.isServer && BoltNetwork.isClient)
		{
			if (m_BaseSceneLoader.characterSpawner != null)
			{
				UnityEngine.Object.Destroy(m_BaseSceneLoader.characterSpawner.gameObject);
				m_BaseSceneLoader.characterSpawner = null;
			}
			CreateCameraTracker();
		}
		if (BoltNetwork.isServer)
		{
			BoltNetwork.Instantiate(BoltPrefabs.BaseGameControllerNetworkEntity);
		}
	}

	private void CreateCameraTracker()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("Should not call on server");
		}
		BoltEntity boltEntity = BoltNetwork.Instantiate(BoltPrefabs.CameraTrackerNetworkEntity);
		boltEntity.SetScope(ClientManager.currentConnection, inScope: true);
		CameraTrackerNetworkEntity component = boltEntity.GetComponent<CameraTrackerNetworkEntity>();
		if (component == null)
		{
			Debug.LogError("Camera Tracker script not found");
		}
		else if (SingletonMonoBehaviour<CameraManager>.singleton != null && SingletonMonoBehaviour<CameraManager>.singleton.allCameras.Count > 0)
		{
			component.SetTarget(SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].unityCamera.transform);
		}
	}
}
