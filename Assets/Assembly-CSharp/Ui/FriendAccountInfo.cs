using UnityEngine;

namespace Ui;

public class FriendAccountInfo : FriendMenuBase
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "FriendAccountAllInfo";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		gameObject.GetComponent<FriendAccountAllInfo>().friendInfo = base.friendInfo;
	}
}
