using I2.Loc;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using Ui;
using UnityEngine;

public class FriendMessageListener : SingletonMonoBehaviour<FriendMessageListener>, PlayerFriendsManager.IMessageCallback
{
	private void Start()
	{
		PlayerFriendsManager.singleton.AddMessageCallback(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		PlayerFriendsManager.singleton.RemoveMessageCallback(this);
	}

	private static void AcceptJoinRoom(HeoGameProperty heoGameProperty, int indexInRoom, string inviterAccountInfoId, string invitationToken)
	{
		heoGameProperty.pwdHash = string.Empty;
		LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
		loginToken.indexInRoom = indexInRoom;
		loginToken.inviterAccountInfoId = inviterAccountInfoId;
		loginToken.invitationToken = invitationToken;
		AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectToHeoGameProperty(heoGameProperty, loginToken);
	}

	private static void AcceptJoinRoom(string roomId, int indexInRoom, string inviterAccountInfoId, string invitationToken)
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
		ConnectRoomHelper.TrackRoomProperty(roomId, delegate(ConnectRoomHelper.CheckRoomResult checkRoomResult)
		{
			switch (checkRoomResult.checkRoomResultType)
			{
			case ConnectRoomHelper.CheckRoomResultType.RoomNotExist:
			case ConnectRoomHelper.CheckRoomResultType.Error:
			{
				string lobby_is_full = ScriptLocalization.Tips.This_game_no_longer_exists;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(lobby_is_full);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				break;
			}
			case ConnectRoomHelper.CheckRoomResultType.RoomFull:
			{
				string lobby_is_full = ScriptLocalization.Tips.Lobby_is_full;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(lobby_is_full);
				SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
				break;
			}
			case ConnectRoomHelper.CheckRoomResultType.Success:
				AcceptJoinRoom(checkRoomResult.heoGameProperty, indexInRoom, inviterAccountInfoId, invitationToken);
				break;
			}
		});
	}

	void PlayerFriendsManager.IMessageCallback.OnMessage(FriendMessage message)
	{
		if (message.type == FriendMessage.Type.INVITATION)
		{
			Debug.LogFormat("[FriendMessageListener] Receive message:{0}", message);
			SingletonMonoBehaviour<NotificationManager>.singleton.SendFriendInvitation(new NotificationFriendInvitationData(message));
		}
		else if (message.type == FriendMessage.Type.REQUEST_JOIN_FRIEND_ROOM)
		{
			Debug.LogFormat("[REQUEST_JOIN_FRIEND_ROOM] Receive message:{0}", message);
			ClientAgent.singleton.ResponseJoinFriendRoom(message.friendInfo.id);
		}
		else if (message.type == FriendMessage.Type.RESPONSE_JOIN_FRIEND_ROOM)
		{
			Debug.Log($"[FriendMessageListener] OnMessage message:{message}");
			FriendInfo friendInfo = PlayerFriendsManager.singleton.GetFriendInfoById(message.friendInfo.id);
			Debug.Log($"[FriendMessageListener] OnMessage friendInfo:{friendInfo}");
			if (friendInfo != null)
			{
				if (!(SingletonMonoBehaviour<StaticGameInfo>.singleton != null))
				{
					return;
				}
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "HallScene")
				{
					AcceptJoinRoom(friendInfo.roomId, message.seatNumber, friendInfo.id, message.invitationToken);
					return;
				}
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "RoomScene")
				{
					if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isConnected)
					{
						AcceptJoinRoom(friendInfo.roomId, message.seatNumber, friendInfo.id, message.invitationToken);
						return;
					}
					SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.LocalGameToMainMenu(delegate
					{
						AcceptJoinRoom(friendInfo.roomId, message.seatNumber, friendInfo.id, message.invitationToken);
					});
					return;
				}
				ConnectRoomHelper.TrackRoomProperty(friendInfo.roomId, delegate(ConnectRoomHelper.CheckRoomResult checkRoomResult)
				{
					if (checkRoomResult.checkRoomResultType == ConnectRoomHelper.CheckRoomResultType.Success)
					{
						SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
						SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
						AcceptJoinRoom(checkRoomResult.heoGameProperty, message.seatNumber, friendInfo.id, message.invitationToken);
					}
				});
			}
			else
			{
				Debug.LogErrorFormat("OnMessage.RESPONSE_JOIN_FRIEND_ROOM: invalid friendInfo = {0}", friendInfo);
			}
		}
		else if (message.type == FriendMessage.Type.FRIEND_REQUEST)
		{
			Debug.LogFormat("[FRIEND_REQUEST] Receive message:{0}", message);
			FriendInfo friendInfo2 = message.friendInfo;
			if (friendInfo2 != null)
			{
				RequestMessage requestMessage = new RequestMessage
				{
					accountId = friendInfo2.id,
					accountName = friendInfo2.userName,
					displayName = friendInfo2.displayName,
					avatar = friendInfo2.avatar,
					specialId = friendInfo2.specialId,
					requestDate = new SerializableDateTime(friendInfo2.requestDate)
				};
				SingletonMonoBehaviour<NotificationManager>.singleton.SendFriendRequest(new NotificationFriendRequestData(requestMessage));
			}
		}
	}
}
