using Network;
using Recreate.Scripts.Network.Helpers;
using Recreate.Scripts.Network.Managers;
using UnityEngine;

namespace Recreate.Scripts.Network.Entities;

public abstract class DetachedBaseNetworkEntity : BaseNetworkEntity<IBaseDetachedState>
{
	protected Transform m_MateTransform;

	private GameObject m_Mate;

	private BaseNetworkHelper m_Helper;

	private string m_BundleName;

	private string m_AssetName;

	private string m_NameInScene;

	protected bool m_StopSync;

	public string bundleName
	{
		get
		{
			return m_BundleName;
		}
		set
		{
			if (m_BundleName != value)
			{
				m_BundleName = value;
				if (m_IsAttached && BoltNetwork.isServer)
				{
					base.state.bundleName = m_BundleName;
				}
			}
		}
	}

	public string assetName
	{
		get
		{
			return m_AssetName;
		}
		set
		{
			if (m_AssetName != value)
			{
				m_AssetName = value;
				if (m_IsAttached && BoltNetwork.isServer)
				{
					base.state.assetName = m_AssetName;
				}
			}
		}
	}

	public string nameInScene
	{
		get
		{
			return m_NameInScene;
		}
		set
		{
			if (m_NameInScene != value)
			{
				m_NameInScene = value;
				Debug.Log("[DetachedBaseNetworkEntity] nameInScene:" + m_NameInScene);
				if (m_IsAttached && BoltNetwork.isServer)
				{
					base.state.nameInScene = m_NameInScene;
				}
			}
		}
	}

	public GameObject mate
	{
		get
		{
			return m_Mate;
		}
		set
		{
			if (m_Mate != value)
			{
				m_Mate = value;
				if (m_Mate != null)
				{
					m_MateTransform = m_Mate.transform;
				}
			}
		}
	}

	public BaseNetworkHelper helper
	{
		get
		{
			if (m_Helper == null)
			{
				Debug.LogErrorFormat("[{0}] helper is null, sub-class should implement OnDummyFoundOnClient() and set helper there", GetType().Name);
			}
			return m_Helper;
		}
		set
		{
			m_Helper = value;
			m_Helper.HelperEntityFound(this);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		if (!BoltNetwork.isRunning)
		{
			Debug.LogErrorFormat("[DetachedBaseNetworkEntity] BoltNetwork is not running, destroy myself");
			Object.Destroy(base.gameObject);
		}
		else
		{
			AutoCreateSingleton<DetachedBaseNetworkEntityManager>.singleton.AddDetachedBaseNetworkEntity(this);
		}
	}

	public override void Attached()
	{
		base.Attached();
		if (BoltNetwork.isServer)
		{
			if (string.IsNullOrEmpty(base.state.assetName) && !string.IsNullOrEmpty(assetName))
			{
				base.state.assetName = assetName;
			}
			if (string.IsNullOrEmpty(base.state.bundleName) && !string.IsNullOrEmpty(bundleName))
			{
				base.state.bundleName = bundleName;
			}
			base.state.nameInScene = nameInScene;
		}
		if (BoltNetwork.isClient)
		{
			base.state.AddCallback("bundleName", OnBundleNameChangedOnClient);
			base.state.AddCallback("assetName", OnAssetNameChangedOnClient);
			base.state.AddCallback("nameInScene", OnNameInSceneChangedOnClient);
		}
	}

	public void StopSync()
	{
		m_StopSync = true;
	}

	public void StartSync()
	{
		m_StopSync = false;
	}

	public void UpdateClientLogic()
	{
		if (SingletonMonoBehaviour<HotkeyManager>.singleton != null && SingletonMonoBehaviour<HotkeyManager>.singleton.hotkeyEnabled && KMInput.GetKey(KeyCode.LeftControl) && (KMInput.GetKey(KeyCode.AltGr) || KMInput.GetKey(KeyCode.LeftAlt)) && KMInput.GetKeyDown(KeyCode.L))
		{
			Debug.LogFormat("[DetachedBaseNetworkEntity] {0} at {1}", base.name, base.transform.position);
		}
		if (!(mate == null) || string.IsNullOrEmpty(nameInScene))
		{
			return;
		}
		if (nameInScene.Contains("%"))
		{
			string[] array = nameInScene.Split('%');
			if (array != null && array.Length == 2)
			{
				string text = array[0];
				GameObject networkHelper = AutoCreateSingleton<NetworkHelperManager>.singleton.GetNetworkHelper(text);
				if (networkHelper != null)
				{
					Debug.Log("[DetachedBaseNetworkEntity] Update rootName:" + text);
					Transform child = HelperUtil.GetChild(networkHelper.transform, array[1]);
					if (child != null)
					{
						mate = child.gameObject;
						Debug.Log("[DetachedBaseNetworkEntity] Update child name:" + array[1]);
					}
				}
			}
		}
		else
		{
			mate = AutoCreateSingleton<NetworkHelperManager>.singleton.GetNetworkHelper(nameInScene);
		}
		if (mate != null)
		{
			base.name = mate.name + "_NetworkEntity";
			OnMateFoundOnClient();
		}
	}

	protected virtual void OnDestroy()
	{
		if (BoltNetwork.isClient && mate != null)
		{
			Object.Destroy(mate);
		}
		AutoCreateSingleton<DetachedBaseNetworkEntityManager>.singleton.RemoveDetachedBaseNetworkEntity(this);
	}

	protected abstract void OnMateFoundOnClient();

	private void OnBundleNameChangedOnClient()
	{
		SpawnTargetIfNeededOnClient();
	}

	private void OnAssetNameChangedOnClient()
	{
		SpawnTargetIfNeededOnClient();
	}

	private void OnNameInSceneChangedOnClient()
	{
		nameInScene = base.state.nameInScene;
		SpawnTargetIfNeededOnClient();
	}

	private void SpawnTargetIfNeededOnClient()
	{
		if (!string.IsNullOrEmpty(base.state.bundleName) && !string.IsNullOrEmpty(base.state.assetName) && !string.IsNullOrEmpty(base.state.nameInScene))
		{
			if (mate != null)
			{
				Debug.LogWarningFormat("[DetachedBaseNetworkEntity] dummy has Instantiated, but asset Name changed again,old bundleName = {0}, assetName = {1},\nnow bundleName = {2}, assetName = {3}", bundleName, assetName, base.state.bundleName, base.state.assetName);
				return;
			}
			Debug.LogFormat("[DetachedBaseNetworkEntity] {0}.{1} will be spawn on Client, now I am at ({2})", base.state.bundleName, base.state.assetName, base.transform.position);
			bundleName = base.state.bundleName;
			assetName = base.state.assetName;
			base.name = assetName + "_NetworkEntity";
			mate = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectWithTransform(bundleName, assetName, base.transform.position, base.transform.rotation);
			mate.name = base.state.nameInScene;
			OnMateFoundOnClient();
		}
	}
}
