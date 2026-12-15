using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class FriendItemSearch : SbBehaviour
{
	public AutoStrText accountNameText;

	public Text accountIdText;

	public AddFriend addFriend;

	public Image accountPortraitImage;

	public GameObject friendState;

	public Text friendStateText;

	public FriendInfo friendInfo { get; set; }

	protected override void Start()
	{
		base.Start();
		if (addFriend != null)
		{
			AddButtonSubmittedAction(addFriend.OnButtonSubmit);
		}
	}

	public void SetFriendInfo(FriendInfo friendInfo)
	{
		bool flag = false;
		for (int i = 0; i < PlayerFriendsManager.singleton.friendsList.Count; i++)
		{
			FriendInfo friendInfo2 = PlayerFriendsManager.singleton.friendsList[i];
			if (friendInfo2.id == friendInfo.id)
			{
				flag = true;
				break;
			}
		}
		this.friendInfo = friendInfo;
		if (flag)
		{
			if (friendInfo.type == FriendInfo.Type.Steam)
			{
				accountNameText.text = $"{friendInfo.displayName}({friendInfo.steamName})";
			}
			else
			{
				accountNameText.text = friendInfo.displayName;
			}
			friendState.SetActive(value: true);
			friendStateText.text = "ADDED";
			addFriend.gameObject.SetActive(value: false);
		}
		else
		{
			accountNameText.text = friendInfo.displayName;
		}
		accountNameText.ForceRebuild();
		accountIdText.text = friendInfo.specialId;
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
}
