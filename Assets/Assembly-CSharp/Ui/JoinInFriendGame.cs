using I2.Loc;
using Network;
using Network.Account;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ui;

public class JoinInFriendGame : FriendMenuBase
{
	protected override void OnFriendInfoSet()
	{
		bool disabledImmediately = true;
		if (base.friendInfo.state == AccountInfo.State.InRoom && (!(SingletonMonoBehaviour<NetworkInfoManager>.singleton != null) || !(base.friendInfo.roomId == SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.id)))
		{
			disabledImmediately = false;
		}
		SetDisabledImmediately(disabledImmediately);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		if (SceneManager.GetActiveScene().name == "RoomScene")
		{
			string exit_current_lobby_ = ScriptLocalization.MessageBox.Exit_current_lobby_;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(exit_current_lobby_, delegate(bool isOk)
			{
				if (isOk)
				{
					JoinInRoom();
				}
			});
		}
		else
		{
			JoinInRoom();
		}
	}

	private void JoinInRoom()
	{
		Debug.Log("[JoinInFriendGame] JoinInFriendGame OnButtonClicked");
		AutoCreateSingleton<ConnectRoomHelper>.singleton.JoinRoom(base.friendInfo.roomId);
	}
}
