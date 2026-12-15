using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui.JoystickEvents;

public class IgnoreUiEvents : Selectable, IUpdateSelectedHandler, IEventSystemHandler
{
	public virtual void OnUpdateSelected(BaseEventData eventData)
	{
		eventData.Use();
	}
}
