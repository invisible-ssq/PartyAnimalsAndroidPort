using Network.Account;
using UnityEngine;

namespace Ui;

public class FriendMenuBase : SbBehaviour
{
	private FriendInfo m_FriendInfo;

	public FriendInfo friendInfo
	{
		get
		{
			return m_FriendInfo;
		}
		set
		{
			if (m_FriendInfo != value)
			{
				m_FriendInfo = value;
				OnFriendInfoSet();
			}
		}
	}

	public GameObject friendMenuGo { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		Object.Destroy(friendMenuGo);
	}

	protected virtual void OnFriendInfoSet()
	{
	}
}
