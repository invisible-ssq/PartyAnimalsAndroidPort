using Network.Account;

namespace Ui;

public class LanMode : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		EnterLanMode();
	}

	public void EnterLanMode()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = false;
		string text = SingletonMonoBehaviour<ConfigDataManager>.singleton.LoadValueFromGameConfig("DebugName", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			AccountInfo.fakeAccount.displayName = text;
		}
		AccountManager.singleton.FakeLogin();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.ShowHallScene(StaticGameInfo.ShowHallSceneMode.Default);
	}
}
