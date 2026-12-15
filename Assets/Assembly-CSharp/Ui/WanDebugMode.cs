using Network.Account;
using UnityEngine.UI;

namespace Ui;

public class WanDebugMode : SbBehaviour
{
	public InputField accountIdInputField;

	public Dropdown regionsDropDown;

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Client;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanDebugMode = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.accountId = accountIdInputField.text;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.region = (StaticGameInfo.Region)regionsDropDown.value;
		string text = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("DebugName", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			AccountInfo.fakeAccount.displayName = text;
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "menuui";
		createUiItemTask.assetName = "AutoLogin";
		AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
	}
}
