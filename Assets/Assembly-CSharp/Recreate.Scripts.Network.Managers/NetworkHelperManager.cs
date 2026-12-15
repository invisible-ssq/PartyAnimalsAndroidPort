using System.Collections.Generic;
using Recreate.Scripts.Network.Helpers;
using UnityEngine;

namespace Recreate.Scripts.Network.Managers;

public class NetworkHelperManager : AutoCreateSingleton<NetworkHelperManager>
{
	private Dictionary<string, GameObject> m_HelpersInSceneObject = new Dictionary<string, GameObject>();

	private HashSet<int> m_SceneObjectIds = new HashSet<int>();

	private Dictionary<string, int> m_NameInSceneCounter = new Dictionary<string, int>();

	private HashSet<GameObject> m_UniqueGameObjects = new HashSet<GameObject>();

	private HashSet<GameObject> m_NameCheckedHelperGos = new HashSet<GameObject>();

	private List<GameObject> m_NameUncheckedHelpers = new List<GameObject>();

	private Dictionary<GameObject, GameObject> m_HelperRootGoDic = new Dictionary<GameObject, GameObject>();

	public void Update()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			return;
		}
		for (int i = 0; i < m_NameUncheckedHelpers.Count; i++)
		{
			bool flag = false;
			GameObject gameObject = m_NameUncheckedHelpers[i];
			GameObject rootHelperGo = GetRootHelperGo(gameObject);
			string newName = string.Empty;
			if (rootHelperGo == null)
			{
				newName = GetNewNameInScene(gameObject);
				flag = true;
			}
			else if (m_NameCheckedHelperGos.Contains(rootHelperGo))
			{
				newName = rootHelperGo.name + "%" + gameObject.name;
				flag = true;
			}
			if (flag)
			{
				OnNewNameDone(gameObject, newName);
				m_NameUncheckedHelpers.RemoveAt(i);
				i--;
				m_NameCheckedHelperGos.Add(gameObject);
			}
		}
	}

	private static void OnNewNameDone(GameObject currentGo, string newName)
	{
		if (currentGo == null)
		{
			return;
		}
		BaseNetworkHelper[] components = currentGo.GetComponents<BaseNetworkHelper>();
		foreach (BaseNetworkHelper baseNetworkHelper in components)
		{
			if (baseNetworkHelper != null)
			{
				baseNetworkHelper.OnNewNameDone(newName);
			}
		}
	}

	public void RegisterNetworkHelper(GameObject go)
	{
		if (!m_HelpersInSceneObject.ContainsKey(go.name))
		{
			m_HelpersInSceneObject.Add(go.name, go);
			Debug.Log("[NetworkHelperManager] RegisterNetworkHelper go.name:" + go.name);
			m_SceneObjectIds.Add(go.GetInstanceID());
		}
	}

	public GameObject GetNetworkHelper(string name)
	{
		if (string.IsNullOrEmpty(name) || !m_HelpersInSceneObject.ContainsKey(name))
		{
			return null;
		}
		return m_HelpersInSceneObject[name];
	}

	public void UnregisterAll()
	{
		m_HelpersInSceneObject.Clear();
		m_SceneObjectIds.Clear();
		m_NameInSceneCounter.Clear();
		m_UniqueGameObjects.Clear();
		m_NameCheckedHelperGos.Clear();
		m_NameUncheckedHelpers.Clear();
		m_HelperRootGoDic.Clear();
	}

	public void AddNewHelper(GameObject go)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_NameUncheckedHelpers.Add(go);
		}
		GameObject rootHelperGo = GetRootHelperGo(go);
		if (rootHelperGo != null && !m_HelperRootGoDic.ContainsKey(go))
		{
			m_HelperRootGoDic.Add(go, rootHelperGo);
			Debug.Log("[NetworkHelperManager] AddNewHelper baseNetworkHelper:" + go.name + ", rootHelperGo:" + rootHelperGo.name);
		}
	}

	public static GameObject GetRootHelperGo(GameObject go)
	{
		GameObject result = null;
		Transform component = go.GetComponent<Transform>();
		if (component != null)
		{
			component = component.parent;
			while (component != null)
			{
				BaseNetworkHelper component2 = component.GetComponent<BaseNetworkHelper>();
				if (component2 != null)
				{
					result = component2.gameObject;
				}
				component = component.parent;
			}
		}
		return result;
	}

	private string GetNewNameInScene(GameObject go)
	{
		if (m_HelperRootGoDic.ContainsKey(go))
		{
			return go.name;
		}
		if (!m_NameInSceneCounter.ContainsKey(go.name))
		{
			m_NameInSceneCounter.Add(go.name, 0);
			m_UniqueGameObjects.Add(go);
			return go.name;
		}
		if (m_UniqueGameObjects.Contains(go))
		{
			return go.name;
		}
		m_NameInSceneCounter[go.name]++;
		m_UniqueGameObjects.Add(go);
		return go.name = $"{go.name}({m_NameInSceneCounter[go.name]})";
	}

	public bool IsNameDone(BaseNetworkHelper baseNetworkHelper)
	{
		return m_NameCheckedHelperGos.Contains(baseNetworkHelper.gameObject);
	}

	public string GetNameSync(GameObject go)
	{
		GameObject value;
		if (m_NameCheckedHelperGos.Contains(go))
		{
			return m_HelperRootGoDic.TryGetValue(go, out value) ? (value.name + "%" + go.name) : go.name;
		}
		return string.Empty;
	}

	public void RemoveHelper(GameObject go)
	{
		if (go != null)
		{
			m_NameCheckedHelperGos.Remove(go);
			m_NameUncheckedHelpers.Remove(go);
			m_HelperRootGoDic.Remove(go);
		}
	}
}
