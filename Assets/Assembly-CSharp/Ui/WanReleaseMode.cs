using UnityEngine.UI;

namespace Ui;

public class WanReleaseMode : SbBehaviour
{
	public Dropdown regionsDropDown;

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Client;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.region = (StaticGameInfo.Region)regionsDropDown.value;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "AutoLogin";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
	}
}
