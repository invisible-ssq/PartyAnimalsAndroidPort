using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ui;

public class CreateRoomMapTypeSetter : MonoBehaviour
{
	public interface IGameModeTypeChangedCallbacks
	{
		void OnGameModeTypeChanged(GlobalVariables.GameModeType gameModeType);
	}

	private HashSet<IGameModeTypeChangedCallbacks> m_GameModeTypeChangedCallbackses = new HashSet<IGameModeTypeChangedCallbacks>();

	private GlobalVariables.GameModeType m_GameModeType = GlobalVariables.GameModeType.Unknown;

	private List<CreateRoomMapTypeItem> m_AllCreateRoomMapTypeItemList = new List<CreateRoomMapTypeItem>();

	public GlobalVariables.GameModeType gameModeType
	{
		get
		{
			return m_GameModeType;
		}
		set
		{
			if (m_GameModeType == value)
			{
				return;
			}
			m_GameModeType = value;
			Debug.LogFormat("[RoomInfoManager] set new gameModeType:{0}", m_GameModeType);
			foreach (IGameModeTypeChangedCallbacks gameModeTypeChangedCallbackse in m_GameModeTypeChangedCallbackses)
			{
				gameModeTypeChangedCallbackse.OnGameModeTypeChanged(m_GameModeType);
			}
			for (int i = 0; i < m_AllCreateRoomMapTypeItemList.Count; i++)
			{
				CreateRoomMapTypeItem createRoomMapTypeItem = m_AllCreateRoomMapTypeItemList[i];
				createRoomMapTypeItem.SetSelected(createRoomMapTypeItem.gameModeType == m_GameModeType);
			}
		}
	}

	public void AddGameModeTypeChangeCallback(IGameModeTypeChangedCallbacks callbacks)
	{
		m_GameModeTypeChangedCallbackses.Add(callbacks);
	}

	public void RemoveGameModeTypeChangeCallback(IGameModeTypeChangedCallbacks callbacks)
	{
		m_GameModeTypeChangedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		foreach (GlobalVariables.GameModeType value in Enum.GetValues(typeof(GlobalVariables.GameModeType)))
		{
			if (value != 0)
			{
				GameObject gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("createroom", "RoomSettingItem1", value.ToString(), base.transform);
				CreateRoomMapTypeItem component = gameObject.GetComponent<CreateRoomMapTypeItem>();
				component.gameModeType = value;
				component.createRoomMapTypeSetter = this;
				m_AllCreateRoomMapTypeItemList.Add(component);
			}
		}
		gameModeType = GlobalVariables.GameModeType.DeathMatchSolo;
	}

	private void OnDestroy()
	{
		m_GameModeTypeChangedCallbackses.Clear();
	}
}
