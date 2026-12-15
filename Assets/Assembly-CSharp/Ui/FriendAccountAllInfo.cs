using System;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class FriendAccountAllInfo : WindowUiBase
{
	public SpriteButton okSpriteButton;

	public Image accountPortraitImage;

	public Text accountName;

	public Text accountId;

	private FriendInfo m_FriendInfo;

	private int m_IndexInRoom;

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
				if (m_FriendInfo != null)
				{
					FillAllData();
				}
			}
		}
	}

	public int indexInRoom
	{
		get
		{
			return m_IndexInRoom;
		}
		set
		{
			if (m_IndexInRoom != value)
			{
				m_IndexInRoom = value;
				FillAllData(m_IndexInRoom);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = okSpriteButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnButtonClicked));
	}

	private void OnButtonClicked(bool isSelected)
	{
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void FillAllData()
	{
		accountName.text = friendInfo.displayName;
		accountId.text = friendInfo.specialId;
		PortraitData portraitDataByShortCode = AutoCreateSingleton<AccountPortraitLoadManager>.singleton.GetPortraitDataByShortCode(friendInfo.avatar);
		if (portraitDataByShortCode == null)
		{
			Debug.LogErrorFormat("[FriendItemSearch] SetFriendInfo portrait code does not exist, code:{0}", friendInfo.avatar);
		}
		else
		{
			accountPortraitImage.sprite = portraitDataByShortCode.sprite;
		}
	}

	private void FillAllData(int indexInRoom)
	{
		GamerInfo gamerInfoByRoomIndex = SingletonMonoBehaviour<GamerInfoManager>.singleton.GetGamerInfoByRoomIndex(indexInRoom);
		OtherGamerInfoManager.OtherGamerInfo otherGamerInfo = SingletonMonoBehaviour<OtherGamerInfoManager>.singleton.GetOtherGamerInfo(gamerInfoByRoomIndex.accountId);
		accountName.text = otherGamerInfo.displayName;
		accountId.text = otherGamerInfo.specialId;
		PortraitData portraitData = otherGamerInfo.portraitData;
		if (portraitData == null)
		{
			Debug.LogErrorFormat("[FriendItemSearch] SetFriendInfo portrait code does not exist, code:{0}", friendInfo.avatar);
		}
		else
		{
			accountPortraitImage.sprite = portraitData.sprite;
		}
	}
}
