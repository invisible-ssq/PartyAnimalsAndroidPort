namespace Ui;

public class TestMode : SbBehaviour
{
	protected override void Start()
	{
		base.Start();
		base.gameObject.SetActive(SingletonMonoBehaviour<StaticGameInfo>.singleton.isLanMode);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("LanMenu");
	}
}
