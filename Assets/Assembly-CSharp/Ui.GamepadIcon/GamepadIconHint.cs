using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui.GamepadIcon;

public class GamepadIconHint : MonoBehaviour
{
	public string actionName;

	public Text descriptionText;

	public Localize localize;

	public void Setup(GamepadIconDesc iconDesc)
	{
		actionName = iconDesc.actionName;
		if (localize != null)
		{
			localize.SetTerm(iconDesc.description);
		}
		else if (descriptionText != null)
		{
			descriptionText.text = iconDesc.description.ToUpper();
		}
		ChangeIcon();
	}

	protected virtual void ChangeIcon()
	{
	}
}
