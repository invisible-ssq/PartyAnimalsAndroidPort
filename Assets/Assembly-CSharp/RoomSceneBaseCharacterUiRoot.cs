using System.Collections.Generic;
using Network;
using Ui;
using UnityEngine;

public class RoomSceneBaseCharacterUiRoot : MonoBehaviour, WaitingCharacterManager.IWaitingCharacterCallbacks, WaitingCharacter.IRoomIndexChangedCallbacks
{
	public WaitingCharactersUiRoot waitingCharactersUiRoot;

	public Transform spectatorItemRootTrans;

	private HashSet<WaitingCharacter> m_RegisterCallbackWaitingCharacter = new HashSet<WaitingCharacter>();

	private List<WaitingCharacterItem> m_WaitingCharacterItemList = new List<WaitingCharacterItem>();

	protected virtual void Start()
	{
		for (int i = 0; i < 8; i++)
		{
			GameObject gameObject = ((!waitingCharactersUiRoot.waitingSceneUiRoot.isLocalGame) ? SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("roomsceneui3d", "WaitingCharacterItem3D_OnlineGame", "WaitingCharacterItem3D_OnlineGame", base.transform) : SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("roomsceneui3d", "WaitingCharacterItem3D_LocalGame", "WaitingCharacterItem3D_LocalGame", base.transform));
			WaitingCharacterItem component = gameObject.GetComponent<WaitingCharacterItem>();
			component.waitingCharactersUiRoot = waitingCharactersUiRoot;
			component.indexInRoom = i + 1;
			m_WaitingCharacterItemList.Add(component);
		}
		if (spectatorItemRootTrans != null && !waitingCharactersUiRoot.waitingSceneUiRoot.isLocalGame && spectatorItemRootTrans.childCount != 4)
		{
			for (int j = 0; j < 4; j++)
			{
				GameObject gameObject2 = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("roomsceneui3d", "WaitingSpectatorItem3D", "WaitingSpectatorItem3D", spectatorItemRootTrans);
				WaitingCharacterItem component2 = gameObject2.GetComponent<WaitingCharacterItem>();
				component2.waitingCharactersUiRoot = waitingCharactersUiRoot;
				component2.indexInRoom = 8 + j + 1;
				waitingCharactersUiRoot.spectatorItemList.Add(component2);
			}
		}
	}

	private void OnDestroy()
	{
		RemoveCallbacks();
	}

	public void Init()
	{
		for (int i = 0; i < m_WaitingCharacterItemList.Count; i++)
		{
			WaitingCharacterItem waitingCharacterItem = m_WaitingCharacterItemList[i];
			waitingCharacterItem.Init();
		}
		for (int j = 0; j < waitingCharactersUiRoot.spectatorItemList.Count; j++)
		{
			WaitingCharacterItem waitingCharacterItem2 = waitingCharactersUiRoot.spectatorItemList[j];
			waitingCharacterItem2.Init();
		}
	}

	public void ResetUi()
	{
		for (int i = 0; i < m_WaitingCharacterItemList.Count; i++)
		{
			WaitingCharacterItem waitingCharacterItem = m_WaitingCharacterItemList[i];
			waitingCharacterItem.ResetUi();
		}
		for (int j = 0; j < waitingCharactersUiRoot.spectatorItemList.Count; j++)
		{
			WaitingCharacterItem waitingCharacterItem2 = waitingCharactersUiRoot.spectatorItemList[j];
			waitingCharacterItem2.ResetUi();
		}
	}

	public void AddCallbacks()
	{
		SingletonMonoBehaviour<WaitingCharacterManager>.singleton.AddWaitingCharacterCallback(this);
		ApplyPosForAlreadyGeneratedCharacters();
		for (int i = 0; i < m_WaitingCharacterItemList.Count; i++)
		{
			WaitingCharacterItem waitingCharacterItem = m_WaitingCharacterItemList[i];
			waitingCharacterItem.waitingCharactersUiRoot = waitingCharactersUiRoot;
			waitingCharacterItem.AddCallbacks();
		}
		for (int j = 0; j < waitingCharactersUiRoot.spectatorItemList.Count; j++)
		{
			WaitingCharacterItem waitingCharacterItem2 = waitingCharactersUiRoot.spectatorItemList[j];
			waitingCharacterItem2.waitingCharactersUiRoot = waitingCharactersUiRoot;
			waitingCharacterItem2.AddCallbacks();
		}
	}

	public void RemoveCallbacks()
	{
		if (SingletonMonoBehaviour<WaitingCharacterManager>.singleton != null)
		{
			SingletonMonoBehaviour<WaitingCharacterManager>.singleton.RemoveWaitingCharacterCallback(this);
		}
		foreach (WaitingCharacter item in m_RegisterCallbackWaitingCharacter)
		{
			if (item != null)
			{
				item.RemoveRoomIndexChangeCallback(this);
			}
		}
		m_RegisterCallbackWaitingCharacter.Clear();
		for (int i = 0; i < m_WaitingCharacterItemList.Count; i++)
		{
			WaitingCharacterItem waitingCharacterItem = m_WaitingCharacterItemList[i];
			if (waitingCharacterItem != null)
			{
				waitingCharacterItem.RemoveCallbacks();
			}
		}
		for (int j = 0; j < waitingCharactersUiRoot.spectatorItemList.Count; j++)
		{
			WaitingCharacterItem waitingCharacterItem2 = waitingCharactersUiRoot.spectatorItemList[j];
			if (waitingCharacterItem2 != null)
			{
				waitingCharacterItem2.RemoveCallbacks();
			}
		}
	}

	protected void ApplyPosForAlreadyGeneratedCharacters()
	{
		for (int i = 0; i < SingletonMonoBehaviour<WaitingCharacterManager>.singleton.allPlayersList.Count; i++)
		{
			WaitingCharacter waitingCharacter = SingletonMonoBehaviour<WaitingCharacterManager>.singleton.allPlayersList[i];
			if (waitingCharacter != null)
			{
				waitingCharacter.AddRoomIndexChangeCallback(this);
				m_RegisterCallbackWaitingCharacter.Add(waitingCharacter);
				ApplyPosForCharacter(waitingCharacter);
			}
		}
	}

	protected void ApplyPosForCharacter(WaitingCharacter waitingCharacter)
	{
		WaitingCharacterItem posByIndexInRoom = GetPosByIndexInRoom(waitingCharacter.indexInRoom);
		if (posByIndexInRoom != null)
		{
			posByIndexInRoom.gamerInfo = waitingCharacter.gamerInfo;
			posByIndexInRoom.waitingCharacter = waitingCharacter;
		}
	}

	protected WaitingCharacterItem ClearWaitingCharacterNetworkEntity(WaitingCharacter waitingCharacter)
	{
		WaitingCharacterItem waitingCharacterItem = ClearAllChild(base.transform, waitingCharacter);
		if (waitingCharacterItem == null)
		{
			waitingCharacterItem = ClearAllChild(spectatorItemRootTrans, waitingCharacter);
		}
		return waitingCharacterItem;
	}

	private WaitingCharacterItem ClearAllChild(Transform parentTransform, WaitingCharacter waitingCharacter)
	{
		if (parentTransform != null)
		{
			for (int i = 0; i < parentTransform.childCount; i++)
			{
				Transform child = parentTransform.GetChild(i);
				WaitingCharacterItem component = child.GetComponent<WaitingCharacterItem>();
				if (component.waitingCharacter == waitingCharacter)
				{
					component.gamerInfo = null;
					component.waitingCharacter = null;
					Debug.LogFormat("[RoomSceneBaseCharacterUiRoot] WaitingCharacterNetworkEntity {0} return position:{1}", waitingCharacter.characterName, i);
					return component;
				}
			}
		}
		return null;
	}

	protected void SetWaitingCharacterNetworkEntityPos(WaitingCharacter waitingCharacter)
	{
		if (waitingCharacter != null)
		{
			WaitingCharacterItem posByIndexInRoom = GetPosByIndexInRoom(waitingCharacter.indexInRoom);
			if (posByIndexInRoom != null)
			{
				posByIndexInRoom.gamerInfo = waitingCharacter.gamerInfo;
				posByIndexInRoom.waitingCharacter = waitingCharacter;
				Debug.LogFormat("[RoomSceneBaseCharacterUiRoot] WaitingCharacter {0} takes position:{1}", waitingCharacter.characterName, posByIndexInRoom.transform.GetSiblingIndex());
			}
		}
	}

	protected WaitingCharacterItem GetPosByIndexInRoom(int indexInRoom)
	{
		Transform transform = null;
		switch (GetCharacterTypeByRoomIndex(indexInRoom))
		{
		case WaitingCharacterType.Player:
			transform = base.transform.GetChild(indexInRoom - 1);
			break;
		case WaitingCharacterType.Spectator:
			transform = spectatorItemRootTrans.GetChild(indexInRoom - 8 - 1);
			break;
		}
		if (transform != null)
		{
			return transform.GetComponent<WaitingCharacterItem>();
		}
		return null;
	}

	private WaitingCharacterType GetCharacterTypeByRoomIndex(int roomIndex)
	{
		if (roomIndex > 0 && roomIndex <= 8)
		{
			return WaitingCharacterType.Player;
		}
		if (roomIndex > 8 && roomIndex <= 12)
		{
			return WaitingCharacterType.Spectator;
		}
		return WaitingCharacterType.Unknown;
	}

	void WaitingCharacterManager.IWaitingCharacterCallbacks.OnWaitingCharacterAdded(WaitingCharacter waitingCharacter)
	{
		waitingCharacter.AddRoomIndexChangeCallback(this);
		m_RegisterCallbackWaitingCharacter.Add(waitingCharacter);
	}

	void WaitingCharacterManager.IWaitingCharacterCallbacks.OnWaitingCharacterRemoved(WaitingCharacter waitingCharacter)
	{
		waitingCharacter.RemoveRoomIndexChangeCallback(this);
		m_RegisterCallbackWaitingCharacter.Remove(waitingCharacter);
		ClearWaitingCharacterNetworkEntity(waitingCharacter);
	}

	void WaitingCharacter.IRoomIndexChangedCallbacks.OnRoomIndexChanged(int newRoomIndex, WaitingCharacter waitingCharacter)
	{
		WaitingCharacterItem waitingCharacterItem = ClearWaitingCharacterNetworkEntity(waitingCharacter);
		if (waitingCharacterItem != null)
		{
			for (int i = 0; i < SingletonMonoBehaviour<WaitingCharacterManager>.singleton.allPlayersList.Count; i++)
			{
				WaitingCharacter waitingCharacter2 = SingletonMonoBehaviour<WaitingCharacterManager>.singleton.allPlayersList[i];
				if (waitingCharacter2.indexInRoom == waitingCharacterItem.indexInRoom)
				{
					waitingCharacterItem.gamerInfo = waitingCharacter2.gamerInfo;
					waitingCharacterItem.waitingCharacter = waitingCharacter2;
					Debug.LogFormat("[RoomSceneBaseCharacterUiRoot] WaitingCharacter {0} takes position:{1}", waitingCharacter, waitingCharacterItem.transform.GetSiblingIndex());
					break;
				}
			}
		}
		SetWaitingCharacterNetworkEntityPos(waitingCharacter);
	}
}
