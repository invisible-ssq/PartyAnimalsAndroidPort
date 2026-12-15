using System.Collections.Generic;
using I2.Loc;
using Network;
using Network.Account;
using Network.OrchestratorAgent;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ui;

public class NotificationAcceptFriendInvitation : SbBehaviour
{
	public NotificationFriendInvitation notificationFriendInvitation { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		if (SceneManager.GetActiveScene().name == "RoomScene")
		{
			RootCanvas singleton = SingletonMonoBehaviour<RootCanvas>.singleton;
			Debug.LogFormat("[NotificationAcceptFriendInvitation] OnButtonClicked isShowingMessageBox: {0}", singleton.isShowingMessageBox);
			string exit_current_lobby_ = ScriptLocalization.MessageBox.Exit_current_lobby_;
			MessageBox messageBox = SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(exit_current_lobby_, delegate(bool isOk)
			{
				SingletonMonoBehaviour<NotificationManager>.singleton.ResumeNotification(isOk);
				if (isOk)
				{
					AcceptInvitation();
				}
			}, dontDestroyOnLoad: false, MessageBox.IconSpriteType.Default, SingletonMonoBehaviour<NotificationManager>.singleton.SuspendNotification());
			SingletonMonoBehaviour<RootCanvas>.singleton.DestroyUiType(new HashSet<UiBase.UiType> { UiBase.UiType.Popup }, new HashSet<GameObject> { messageBox.gameObject });
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.DestroyUiType(new HashSet<UiBase.UiType> { UiBase.UiType.Popup }, null);
			AcceptInvitation();
		}
	}

	private void AcceptInvitation()
	{
		SingletonMonoBehaviour<NotificationManager>.singleton.ClearAllNotifications();
		FriendMessage friendMessage = notificationFriendInvitation.friendMessage;
		if (!(notificationFriendInvitation != null) || friendMessage == null)
		{
			return;
		}
		FriendInfo friendInfoById = PlayerFriendsManager.singleton.GetFriendInfoById(friendMessage.friendInfo.id);
		if (friendInfoById == null || string.IsNullOrEmpty(friendInfoById.roomId) || !friendInfoById.isOnline)
		{
			return;
		}
		HeoGameProperty heoGameProperty = new HeoGameProperty
		{
			id = friendMessage.gameSessionId,
			ip = friendMessage.ip,
			port = friendMessage.port
		};
		SingletonMonoBehaviour<StaticGameInfo>.singleton.enterRoomType = StaticGameInfo.EnterRoomType.JOINING;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowEnterRoomTip();
		ConnectRoomHelper.TrackRoomProperty(heoGameProperty.id, delegate(ConnectRoomHelper.CheckRoomResult checkRoomResult)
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
			{
				heoGameProperty.pwdHash = string.Empty;
				LoginToken loginToken = LoginToken.DefaultLoginTokenForClient();
				loginToken.indexInRoom = notificationFriendInvitation.friendMessage.seatNumber;
				loginToken.inviterAccountInfoId = notificationFriendInvitation.friendMessage.friendInfo.id;
				loginToken.invitationToken = notificationFriendInvitation.friendMessage.invitationToken;
				AutoCreateSingleton<ConnectRoomHelper>.singleton.ConnectToHeoGameProperty(heoGameProperty, loginToken);
				break;
			}
			}
		});
	}
}
