using I2.Loc;
using Network.Account;
using UnityEngine;

namespace Ui;

public class FriendMenuItem : MonoBehaviour
{
	public enum FriendMenuItemType
	{
		Unknow,
		AccountInfo,
		JoinIn,
		DeleteFriend
	}

	public Localize textLocalize;

	private FriendMenuItemType m_FriendMenuItemType = FriendMenuItemType.Unknow;

	public FriendInfo friendInfo { get; set; }

	public GameObject friendMenuGo { get; set; }

	public FriendMenuItemType friendMenuItemType
	{
		get
		{
			return m_FriendMenuItemType;
		}
		set
		{
			if (m_FriendMenuItemType != value)
			{
				m_FriendMenuItemType = value;
				switch (m_FriendMenuItemType)
				{
				case FriendMenuItemType.AccountInfo:
					base.gameObject.AddComponent<FriendAccountInfo>();
					textLocalize.SetTerm("RightClickMenu/View Profile");
					break;
				case FriendMenuItemType.JoinIn:
					base.gameObject.AddComponent<JoinInFriendGame>();
					textLocalize.SetTerm("RightClickMenu/Join Game");
					break;
				case FriendMenuItemType.DeleteFriend:
					base.gameObject.AddComponent<DeleteFriend>();
					textLocalize.SetTerm("RightClickMenu/Unfriend");
					break;
				}
				FriendMenuBase component = base.gameObject.GetComponent<FriendMenuBase>();
				if (component != null)
				{
					component.friendInfo = friendInfo;
					component.friendMenuGo = friendMenuGo;
				}
			}
		}
	}
}
