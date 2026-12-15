using System.Collections.Generic;
using Bolt;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Managers;
using UnityEngine;

namespace Recreate.Scripts.Network.Helpers;

public abstract class BaseNetworkHelper : MonoBehaviour
{
	public interface IHelperEntityFoundCallbacks
	{
		void OnHelperEntityFound(DetachedBaseNetworkEntity entity);
	}

	private HashSet<IHelperEntityFoundCallbacks> m_HelperEntityFoundCallbackses = new HashSet<IHelperEntityFoundCallbacks>();

	[HideInInspector]
	public string bundleName;

	[HideInInspector]
	public string assetName;

	public bool alwaysSync;

	private Transform m_SelfTransform;

	public DetachedBaseNetworkEntity entity { get; set; }

	protected abstract PrefabId prefabId { get; }

	public void AddHelperEntityFoundCallbacks(IHelperEntityFoundCallbacks callbacks)
	{
		m_HelperEntityFoundCallbackses.Add(callbacks);
	}

	public void RemoveHelperEntityFoundCallback(IHelperEntityFoundCallbacks callbacks)
	{
		m_HelperEntityFoundCallbackses.Remove(callbacks);
	}

	protected abstract void OnDetachedEntityInstantiate();

	protected virtual void Awake()
	{
		m_SelfTransform = GetComponent<Transform>();
		DestroyComponent<BoltEntity>();
		AutoCreateSingleton<NetworkHelperManager>.singleton.AddNewHelper(base.gameObject);
	}

	protected virtual void Start()
	{
		if (BoltNetwork.isServer)
		{
			GameObject gameObject = BoltNetwork.Instantiate(prefabId, base.transform.position, base.transform.rotation);
			entity = gameObject.GetComponent<DetachedBaseNetworkEntity>();
			entity.mate = base.gameObject;
			entity.helper = this;
			if (AutoCreateSingleton<NetworkHelperManager>.singleton.IsNameDone(this))
			{
				gameObject.name = base.gameObject.name + "_NetworkEntity";
				string nameSync = AutoCreateSingleton<NetworkHelperManager>.singleton.GetNameSync(base.gameObject);
				entity.nameInScene = nameSync;
			}
			entity.alwaysSync = alwaysSync;
			if (!string.IsNullOrEmpty(bundleName) && !string.IsNullOrEmpty(assetName))
			{
				entity.bundleName = bundleName;
				entity.assetName = assetName;
			}
			OnDetachedEntityInstantiate();
			BoltEntity component = gameObject.GetComponent<BoltEntity>();
			component.SetScopeAll(inScope: true);
		}
		if (BoltNetwork.isClient && NetworkHelperManager.GetRootHelperGo(base.gameObject) == null)
		{
			AutoCreateSingleton<NetworkHelperManager>.singleton.RegisterNetworkHelper(base.gameObject);
		}
	}

	protected virtual void OnDestroy()
	{
		if (BoltNetwork.isServer && entity != null)
		{
			BoltNetwork.Destroy(entity.gameObject);
			entity = null;
		}
		AutoCreateSingleton<NetworkHelperManager>.singleton.RemoveHelper(base.gameObject);
	}

	protected void DestroyComponent<T>() where T : Object
	{
		T component = GetComponent<T>();
		if (component != null)
		{
			Object.Destroy(component);
		}
	}

	public void HelperEntityFound(DetachedBaseNetworkEntity entity)
	{
		this.entity = entity;
		foreach (IHelperEntityFoundCallbacks helperEntityFoundCallbackse in m_HelperEntityFoundCallbackses)
		{
			helperEntityFoundCallbackse.OnHelperEntityFound(entity);
		}
	}

	public void OnNewNameDone(string newName)
	{
		Debug.Log("[BaseNetworkHelper] OnNewNameDone:" + newName);
		if (entity != null)
		{
			entity.gameObject.name = base.gameObject.name + "_NetworkEntity";
			entity.nameInScene = newName;
		}
	}
}
