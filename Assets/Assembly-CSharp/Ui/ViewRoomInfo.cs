namespace Ui;

public class ViewRoomInfo : SbBehaviour
{
	public RoomUiItemMoreChoices roomUiItemMoreChoices { get; set; }

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "RoomDetailInfo";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
	}
}
