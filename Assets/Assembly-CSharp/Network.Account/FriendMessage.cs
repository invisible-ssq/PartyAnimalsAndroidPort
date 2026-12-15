using Newtonsoft.Json;
using UnityEngine;

namespace Network.Account;

public class FriendMessage
{
	public enum Type
	{
		FRIEND_REQUEST,
		FRIEND_ACCEPTED,
		FRIEND_ONLINE,
		FRIEND_OFFLINE,
		FRIEND_DECLINED,
		INVITATION,
		FRIEND_STATE_CHANGED,
		REQUEST_JOIN_FRIEND_ROOM,
		RESPONSE_JOIN_FRIEND_ROOM,
		FRIEND_DELETED,
		FRIEND_DISPLAY_NAME_CHANGED,
		UNKNOWN
	}

	public Type type = Type.UNKNOWN;

	public string message = "";

	public FriendInfo friendInfo;

	public string ip = "";

	public int port = 0;

	public bool isLanMode = false;

	public string gameSessionId = "";

	public int seatNumber = 0;

	public string invitationToken = "";

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}

	public static bool IsFriendMessageType(string s)
	{
		switch (s)
		{
		case "FriendRequestMessage":
		case "FriendAcceptedMessage":
		case "FriendOnlineMessage":
		case "FriendOfflineMessage":
		case "FriendDeclinedMessage":
		case "InvitationMessage":
		case "FriendStateChangedMessage":
		case "RequestJoinFriendRoomMessage":
		case "ResponseJoinFriendRoomMessage":
		case "FriendDeletedMessage":
		case "FriendDisplayNameChangedMessage":
			return true;
		default:
			return false;
		}
	}

	public FriendMessage(Type messageType, string friendId, string friendDisplayName, string connectString)
	{
		type = messageType;
		friendInfo = new FriendInfo
		{
			id = friendId,
			steamName = friendDisplayName,
			specialId = string.Empty,
			displayName = friendDisplayName
		};
		invitationToken = GetInvitationTokenFromConnectString(connectString);
		seatNumber = int.Parse(GetSeatNumberFromConnectString(connectString));
		message = "Invitation Message";
	}

	private Type ConvertStringToType(string s)
	{
		switch (s)
		{
		case "FriendRequestMessage":
			return Type.FRIEND_REQUEST;
		case "FriendAcceptedMessage":
			return Type.FRIEND_ACCEPTED;
		case "FriendOnlineMessage":
			return Type.FRIEND_ONLINE;
		case "FriendOfflineMessage":
			return Type.FRIEND_OFFLINE;
		case "FriendDeclinedMessage":
			return Type.FRIEND_DECLINED;
		case "InvitationMessage":
			return Type.INVITATION;
		case "FriendStateChangedMessage":
			return Type.FRIEND_STATE_CHANGED;
		case "RequestJoinFriendRoomMessage":
			return Type.REQUEST_JOIN_FRIEND_ROOM;
		case "ResponseJoinFriendRoomMessage":
			return Type.RESPONSE_JOIN_FRIEND_ROOM;
		case "FriendDeletedMessage":
			return Type.FRIEND_DELETED;
		case "FriendDisplayNameChangedMessage":
			return Type.FRIEND_DISPLAY_NAME_CHANGED;
		default:
			Debug.LogErrorFormat("FriendMessage.convertStringToType: bad type string--{0}", s);
			return Type.UNKNOWN;
		}
	}

	private string GetInvitationTokenFromConnectString(string s)
	{
		string[] array = s.Split('-');
		return array[2];
	}

	private string GetSeatNumberFromConnectString(string s)
	{
		string[] array = s.Split('-');
		return array[3];
	}
}
