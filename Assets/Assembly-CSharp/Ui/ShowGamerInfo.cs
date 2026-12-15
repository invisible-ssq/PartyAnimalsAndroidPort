using UnityEngine;

namespace Ui;

public class ShowGamerInfo : CharacterUiItemBase
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "FriendAccountAllInfo";
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		FriendAccountAllInfo component = gameObject.GetComponent<FriendAccountAllInfo>();
		component.indexInRoom = base.indexInRoom;
	}
}
