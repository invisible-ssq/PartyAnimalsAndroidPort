using System.Collections.Generic;
using ConfigData;
using UnityEngine;

namespace Ui;

public class CreateRoomMapsRoot : MonoBehaviour, CreateRoomMapTypeSetter.IGameModeTypeChangedCallbacks
{
	public interface ISelectedMapChangedCallbacks
	{
		void OnSelectedMapChanged();
	}

	public interface IRandomModeChangedCallbacks
	{
		void OnRandomModeChanged(bool randomMode);
	}

	private HashSet<ISelectedMapChangedCallbacks> m_SelectedMapChangedCallbackses = new HashSet<ISelectedMapChangedCallbacks>();

	private HashSet<IRandomModeChangedCallbacks> m_RandomModeChangedCallbackses = new HashSet<IRandomModeChangedCallbacks>();

	public CreateRoomMapTypeSetter createRoomMapTypeSetter;

	public List<CreateRoomMapItem> allSelectedMapItem = new List<CreateRoomMapItem>();

	private List<CreateRoomMapItem> m_AllCreateRoomMapItemList = new List<CreateRoomMapItem>();

	private bool m_IsRandomMode = false;

	public bool isRandomMode
	{
		get
		{
			return m_IsRandomMode;
		}
		set
		{
			if (m_IsRandomMode == value)
			{
				return;
			}
			m_IsRandomMode = value;
			Debug.LogFormat("[CreateRoomMapsRoot] new isRandomMode:{0}", m_IsRandomMode);
			foreach (IRandomModeChangedCallbacks randomModeChangedCallbackse in m_RandomModeChangedCallbackses)
			{
				randomModeChangedCallbackse.OnRandomModeChanged(m_IsRandomMode);
			}
			if (m_IsRandomMode)
			{
				ClearAllSelectedItem();
			}
		}
	}

	public void AddSelectedMapChangeCallback(ISelectedMapChangedCallbacks callbacks)
	{
		m_SelectedMapChangedCallbackses.Add(callbacks);
	}

	public void RemoveSelectedMapChangeCallback(ISelectedMapChangedCallbacks callbacks)
	{
		m_SelectedMapChangedCallbackses.Remove(callbacks);
	}

	public void AddRandomModeChangeCallback(IRandomModeChangedCallbacks callbacks)
	{
		m_RandomModeChangedCallbackses.Add(callbacks);
	}

	public void RemoveRandomModeChangeCallback(IRandomModeChangedCallbacks callbacks)
	{
		m_RandomModeChangedCallbackses.Remove(callbacks);
	}

	public void ClearAllSelectedItem()
	{
		while (allSelectedMapItem.Count > 0)
		{
			AddOrRemoveItem(allSelectedMapItem[0]);
		}
	}

	public void AddOrRemoveItem(CreateRoomMapItem createRoomMapItem)
	{
		Debug.LogFormat("[CreateRoomMapsRoot] AddOrRemoveItem:{0}", createRoomMapItem.mapName);
		if (allSelectedMapItem.Contains(createRoomMapItem))
		{
			allSelectedMapItem.Remove(createRoomMapItem);
		}
		else
		{
			isRandomMode = false;
			allSelectedMapItem.Add(createRoomMapItem);
		}
		foreach (ISelectedMapChangedCallbacks selectedMapChangedCallbackse in m_SelectedMapChangedCallbackses)
		{
			selectedMapChangedCallbackse.OnSelectedMapChanged();
		}
	}

	private void Start()
	{
		createRoomMapTypeSetter.AddGameModeTypeChangeCallback(this);
	}

	private void OnDestroy()
	{
		m_SelectedMapChangedCallbackses.Clear();
		m_RandomModeChangedCallbackses.Clear();
		if (createRoomMapTypeSetter != null)
		{
			createRoomMapTypeSetter.RemoveGameModeTypeChangeCallback(this);
		}
	}

	private void CreateItemUiByGameModeType(GlobalVariables.GameModeType gameModeType)
	{
		while (m_AllCreateRoomMapItemList.Count > 0)
		{
			Object.Destroy(m_AllCreateRoomMapItemList[0].gameObject);
			m_AllCreateRoomMapItemList.RemoveAt(0);
		}
		allSelectedMapItem.Clear();
		if (createRoomMapTypeSetter.gameModeType == GlobalVariables.GameModeType.Unknown)
		{
			return;
		}
		GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("createroom", "Map", "Random", base.transform);
		CreateRoomMapItem component = gameObject.GetComponent<CreateRoomMapItem>();
		component.mapName = "Random";
		component.createRoomMapsRoot = this;
		m_AllCreateRoomMapItemList.Add(component);
		Dictionary<int, SelectableScene> allSelectableScene = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSelectableScene();
		foreach (KeyValuePair<int, SelectableScene> item in allSelectableScene)
		{
			if (item.Value.gameModeType == gameModeType.ToString())
			{
				gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("createroom", "Map", item.Value.sceneName, base.transform);
				component = gameObject.GetComponent<CreateRoomMapItem>();
				component.mapIndex = item.Key;
				component.mapName = item.Value.sceneName;
				component.createRoomMapsRoot = this;
				m_AllCreateRoomMapItemList.Add(component);
			}
		}
	}

	void CreateRoomMapTypeSetter.IGameModeTypeChangedCallbacks.OnGameModeTypeChanged(GlobalVariables.GameModeType gameModeType)
	{
		CreateItemUiByGameModeType(gameModeType);
	}
}
