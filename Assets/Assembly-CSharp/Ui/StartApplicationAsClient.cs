using Network;

namespace Ui;

public class StartApplicationAsClient : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		ShowMenu();
	}

	public void ShowMenu()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Client;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("ClientMenu");
		ClientManager.singleton.AddBackToHallSceneCallback(SingletonMonoBehaviour<MenuUiRoot>.singleton);
	}
}
