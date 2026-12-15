using Bolt;
using UnityEngine;

namespace Network;

public class RoomInfoManagerNetworkEntity : BaseNetworkEntity<IRoomInfoManagerState>
{
	private void Start()
	{
		if (BoltNetwork.isServer)
		{
			BoltEntity component = GetComponent<BoltEntity>();
			ServerManager.singleton.RegisterService(component);
		}
	}

	private void Update()
	{
		if (!m_IsAttached || !BoltNetwork.isServer)
		{
			return;
		}
		if (SingletonMonoBehaviour<RoomInfoManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<NetworkInfoManager>.singleton != null && SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty != null && !SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.hadMigrated)
			{
				SingletonMonoBehaviour<RoomInfoManager>.singleton.roomName = SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.roomName;
			}
			base.state.roomId = SingletonMonoBehaviour<RoomInfoManager>.singleton.roomId;
			base.state.roomName = SingletonMonoBehaviour<RoomInfoManager>.singleton.roomName;
		}
		for (int i = 0; i < base.state.closedSeatsMask.Length; i++)
		{
			base.state.closedSeatsMask[i] = (SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState[i] ? 1 : 0);
		}
	}

	public override void Attached()
	{
		base.Attached();
		Debug.LogFormat("[RoomInfoManagerNetworkEntity] Attached");
		if (BoltNetwork.isServer)
		{
			base.entity.TakeControl();
		}
		else if (BoltNetwork.isClient)
		{
			base.state.AddCallback("roomId", OnRoomIdChanged);
			base.state.AddCallback("roomName", OnRoomNameChanged);
			base.state.AddCallback("closedSeatsMask[]", OnClosedSeatsMaskChanged);
			RoomSeatsState roomSeatsState = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState;
			roomSeatsState.ResetSeats();
			SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = roomSeatsState;
			for (int i = 0; i < base.state.closedSeatsMask.Length; i++)
			{
				roomSeatsState[i] = base.state.closedSeatsMask[i] != 0;
			}
			SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = roomSeatsState;
		}
	}

	private void OnRoomIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRoomInfoManagerState roomInfoManagerState = (IRoomInfoManagerState)state;
		SingletonMonoBehaviour<RoomInfoManager>.singleton.roomId = roomInfoManagerState.roomId;
	}

	private void OnRoomNameChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRoomInfoManagerState roomInfoManagerState = (IRoomInfoManagerState)state;
		SingletonMonoBehaviour<RoomInfoManager>.singleton.roomName = roomInfoManagerState.roomName;
	}

	private void OnClosedSeatsMaskChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRoomInfoManagerState roomInfoManagerState = (IRoomInfoManagerState)state;
		RoomSeatsState roomSeatsState = SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState;
		for (int i = 0; i < arrayIndices.Length; i++)
		{
			roomSeatsState[arrayIndices[i]] = roomInfoManagerState.closedSeatsMask[arrayIndices[i]] != 0;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.roomSeatsState = roomSeatsState;
	}
}
