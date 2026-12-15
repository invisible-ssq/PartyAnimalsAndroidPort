using Ui;
using UnityEngine;

namespace Network;

public class AddGamerInRoomNetworkEntity : MonoBehaviour, GamerInfoManager.IIsSelfOwnerCallback
{
	private AddGamerInRoom m_AddGamerInRoom;

	private bool isLocalGame;

	private void Start()
	{
		m_AddGamerInRoom = base.gameObject.GetComponent<AddGamerInRoom>();
	}

	public void Init()
	{
		isLocalGame = false;
		if (BoltNetwork.isRunning)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType == StaticGameInfo.ApplicationType.Client && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
			{
				isLocalGame = true;
			}
		}
		else
		{
			isLocalGame = true;
		}
	}

	public void AddCallbacks()
	{
		if (isLocalGame)
		{
			return;
		}
		m_AddGamerInRoom.ClearButtonClickedAction();
		m_AddGamerInRoom.AddButtonClickedAction(OnButtonClicked);
		if (m_AddGamerInRoom.customEventEmitter != null)
		{
			m_AddGamerInRoom.AddButtonClickedAction(m_AddGamerInRoom.customEventEmitter.PlayPress);
		}
		if (BoltNetwork.isClient)
		{
			if (m_AddGamerInRoom.isAi)
			{
				m_AddGamerInRoom.isDisabled = !SingletonMonoBehaviour<GamerInfoManager>.singleton.isSelfOwner;
			}
			else
			{
				m_AddGamerInRoom.isDisabled = false;
			}
			SingletonMonoBehaviour<GamerInfoManager>.singleton.AddIsSelfOwnerChangeCallback(this);
		}
	}

	public void RemoveCallbacks()
	{
		if (!isLocalGame)
		{
			if (SingletonMonoBehaviour<GamerInfoManager>.singleton != null)
			{
				SingletonMonoBehaviour<GamerInfoManager>.singleton.RemoveIsSelfOwnerChangeCallback(this);
			}
			if (m_AddGamerInRoom != null)
			{
				m_AddGamerInRoom.RevertClickAction();
			}
		}
	}

	private void OnDestroy()
	{
		RemoveCallbacks();
	}

	private void OnButtonClicked(bool isSelected)
	{
		if (SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count >= SingletonMonoBehaviour<StaticGameInfo>.singleton.maxGamerNum)
		{
			return;
		}
		bool flag = true;
		if (HelperUtil.IsRandomOrTeamMode(SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.gameModeType) && m_AddGamerInRoom.isTeam2)
		{
			flag = false;
		}
		if (m_AddGamerInRoom.isAi)
		{
			if (flag)
			{
				EventSender.SendClientToServerEvent(ServerEventId.AddAi, 1.ToString());
			}
			else
			{
				EventSender.SendClientToServerEvent(ServerEventId.AddAi, 2.ToString());
			}
			return;
		}
		if (m_AddGamerInRoom.isObserver)
		{
			SingletonMonoBehaviour<RoomInfoManager>.singleton.currentSelectIndexInRoom = 9;
		}
		else if (flag)
		{
			SingletonMonoBehaviour<RoomInfoManager>.singleton.currentSelectIndexInRoom = 1;
		}
		else
		{
			SingletonMonoBehaviour<RoomInfoManager>.singleton.currentSelectIndexInRoom = 2;
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "AddPlayerUiRootInRoom";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
	}

	void GamerInfoManager.IIsSelfOwnerCallback.OnIsSelfOwnerChanged(bool isSelfOwner)
	{
		if (m_AddGamerInRoom.isAi)
		{
			m_AddGamerInRoom.isDisabled = !isSelfOwner;
		}
		else
		{
			m_AddGamerInRoom.isDisabled = false;
		}
	}
}
