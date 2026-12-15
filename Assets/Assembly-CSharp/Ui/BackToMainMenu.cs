namespace Ui;

public class BackToMainMenu : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
	}
}
