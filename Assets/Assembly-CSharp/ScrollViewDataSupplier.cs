using System.Collections.Generic;
using Ui;
using UnityEngine;
using UnityEngine.UI;

public abstract class ScrollViewDataSupplier : MonoBehaviour
{
	public GameObject itemPrefab;

	private ScrollViewTemplate m_ScrollViewTemplate;

	protected List<GameObject> m_ItemGoList = new List<GameObject>();

	public ScrollViewTemplate scrollViewTemplate
	{
		get
		{
			if (m_ScrollViewTemplate == null)
			{
				m_ScrollViewTemplate = GetComponent<ScrollViewTemplate>();
			}
			return m_ScrollViewTemplate;
		}
		set
		{
			m_ScrollViewTemplate = value;
		}
	}

	public virtual GameObject InstantiateItem()
	{
		GameObject gameObject;
		if (m_ItemGoList.Count > 0)
		{
			gameObject = m_ItemGoList[0];
			m_ItemGoList.Remove(gameObject);
		}
		else
		{
			gameObject = Object.Instantiate(itemPrefab, Vector3.zero, Quaternion.identity);
			Selectable[] componentsInChildren = gameObject.GetComponentsInChildren<Selectable>();
			Selectable[] array = componentsInChildren;
			foreach (Selectable selectable in array)
			{
				if (selectable.navigation.mode != 0)
				{
					selectable.gameObject.AddComponent<RecycleScrollViewSelectableChild>();
					break;
				}
			}
		}
		return gameObject;
	}

	public virtual void RecycleGo(GameObject go)
	{
		m_ItemGoList.Add(go);
	}

	protected virtual void OnDestroy()
	{
		for (int i = 0; i < m_ItemGoList.Count; i++)
		{
			Object.Destroy(m_ItemGoList[i]);
		}
		m_ItemGoList.Clear();
	}

	public abstract void FillDataToItem(GameObject go, int index, bool newAdded);

	public abstract int GetItemNum();
}
