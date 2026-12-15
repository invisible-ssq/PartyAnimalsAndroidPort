namespace Ui;

public class StartApplicationAsServer : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		ShowMenu();
	}

	public void ShowMenu()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.applicationType = StaticGameInfo.ApplicationType.Server;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("ServerMenu");
	}
}
