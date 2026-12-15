using UnityEngine;

namespace Ui.GamepadIcon;

public class UiSubmitHintValidatorOnSelected : MonoBehaviour
{
	public virtual bool IsValid()
	{
		return false;
	}
}
