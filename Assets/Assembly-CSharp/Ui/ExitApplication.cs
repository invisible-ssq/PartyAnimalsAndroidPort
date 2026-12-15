using UnityEngine;

namespace Ui;

public class ExitApplication : SbBehaviour
{
	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		Application.Quit();
	}
}
