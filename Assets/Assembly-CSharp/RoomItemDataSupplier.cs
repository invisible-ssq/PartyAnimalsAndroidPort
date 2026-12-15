using Ui;
using UnityEngine;

public class RoomItemDataSupplier : ScrollViewDataSupplier
{
	public OnlineMenu onlineMenu;

	public void Awake()
	{
		UpdateCellSize();
	}

	public override void FillDataToItem(GameObject go, int index, bool newAdded)
	{
		if (go != null && onlineMenu != null && onlineMenu.listedRooms != null && onlineMenu.listedRooms.Count > 0 && index >= 0 && index <= onlineMenu.listedRooms.Count - 1)
		{
			RoomUiItem roomUiItem = go.GetComponent<RoomItemScript>().roomUiItem;
			if (roomUiItem != null)
			{
				roomUiItem.SetJoinClickCallback(onlineMenu.OnJoinRoom);
				roomUiItem.SetObserveClickCallback(onlineMenu.OnObserveRoom);
				roomUiItem.SetRoomInfo(onlineMenu.listedRooms[index]);
			}
		}
	}

	public override int GetItemNum()
	{
		if (onlineMenu != null && onlineMenu.listedRooms != null)
		{
			return onlineMenu.listedRooms.Count;
		}
		return 0;
	}

	public void UpdateCellSize()
	{
		GetComponent<RoomItemScrollView>().m_ItemCellSize = (itemPrefab.transform as RectTransform).sizeDelta;
	}
}
