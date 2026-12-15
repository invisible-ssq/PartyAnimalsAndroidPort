using I2.Loc;
using Network.Account;
using UnityEngine;

namespace Ui;

public class AddFriendInMenu : CharacterUiItemBase
{
	private string m_AccountId;

	protected override void Start()
	{
		base.Start();
		for (int i = 0; i < SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo.Count; i++)
		{
			GamerInfo gamerInfo = SingletonMonoBehaviour<GamerInfoManager>.singleton.allGamerInfo[i];
			if (gamerInfo.indexInRoom == base.indexInRoom)
			{
				m_AccountId = gamerInfo.accountId;
				break;
			}
		}
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		Debug.LogFormat("[AddFriendInMenu] OnButtonClicked accountId:\"{0}\"", m_AccountId);
		if (!string.IsNullOrEmpty(m_AccountId))
		{
			PlayerFriendsManager.singleton.RequestFriend(m_AccountId);
			string friend_request_is_sent = ScriptLocalization.Tips.Friend_request_is_sent;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(friend_request_is_sent);
		}
	}
}
