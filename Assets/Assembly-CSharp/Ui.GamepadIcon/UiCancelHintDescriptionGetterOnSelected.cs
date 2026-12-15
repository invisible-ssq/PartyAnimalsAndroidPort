using UnityEngine;

namespace Ui.GamepadIcon;

public class UiCancelHintDescriptionGetterOnSelected : MonoBehaviour
{
	public string description;

	public virtual bool IsValid()
	{
		return true;
	}
}
