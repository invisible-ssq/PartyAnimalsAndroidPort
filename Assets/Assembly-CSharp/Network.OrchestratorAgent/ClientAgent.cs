using System;
using System.Collections.Generic;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using UnityEngine;

namespace Network.OrchestratorAgent;

public abstract class ClientAgent
{
	public enum RoundType
	{
		ONLINE,
		LOCAL
	}

	private static ClientAgent s_Singleton;

	public static ClientAgent singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				Debug.LogErrorFormat("Please call ClientAgent.Init() in main thread first");
			}
			return s_Singleton;
		}
	}

	public static void Init()
	{
		if (s_Singleton == null)
		{
			try
			{
				s_Singleton = new GameLiftClientAgent();
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("Failed to Init ClientAgent, exception message is {0}, stack trace: {1} Hint: make sure to call Init() in MainThread.", ex.Message, ex.StackTrace);
			}
		}
	}

	public abstract void CreateRoom(HeoGameProperty roomProperty, Action<CreateRoomStatus> callback);

	public abstract void ListRooms(int size, Action<List<HeoGameProperty>> callback);

	public abstract void StartQuickMatch(Action<StartQuickMatchResult> callback);

	public abstract void CancelQuickMatch();

	public abstract void InviteFriend(string id, int seatNumber, string invitationToken);

	public abstract void ResponseJoinFriendRoom(string id);

	public abstract void ConnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback);

	public abstract void ConnectRoomAsFirstOne(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback);

	public abstract void GetRoomProperty(string roomId, Action<HeoGameProperty> callback);

	public abstract void TrackRoomProperty(string roomId, Action<HeoGameProperty> callback);

	public abstract void ReconnectRoom(HeoGameProperty room, LoginToken token, Action<ConnectRoomResult> callback);

	public abstract void CheckIfPlayerInRoom(Action<CheckIfPlayerInRoomResult> callback);

	public abstract void GetPlayerInfo(string id, Action<GetPlayerInfoResult> callback);

	public abstract void UpdateRoundCount(float count, RoundType type);

	public abstract void ClearPreviousGameConnectData();
}
