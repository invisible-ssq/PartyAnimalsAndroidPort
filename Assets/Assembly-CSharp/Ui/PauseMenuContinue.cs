namespace Ui;

public class PauseMenuContinue : SbBehaviour
{
	public PauseMenu3D pauseMenu3D;

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		pauseMenu3D.SlideOutAndDestroy();
	}
}
