namespace Ui;

public class AccountPortraitSetLauncher : SbBehaviour
{
	public AccountInfoRoot accountInfoRoot;

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "ui";
		createUiItemTask.assetName = "AccountPortraitUiRoot";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		accountInfoRoot.DestroySelf();
	}
}
