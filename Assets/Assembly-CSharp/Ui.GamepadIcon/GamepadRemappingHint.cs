using UnityEngine;

namespace Ui.GamepadIcon;

public class GamepadRemappingHint : MonoBehaviour
{
	public GameObject hint;

	public void Display(bool show)
	{
		if (hint != null)
		{
			hint.SetActive(show);
		}
	}
}
