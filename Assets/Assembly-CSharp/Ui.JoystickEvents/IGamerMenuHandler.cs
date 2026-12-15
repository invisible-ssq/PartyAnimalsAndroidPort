using UnityEngine.EventSystems;

namespace Ui.JoystickEvents;

public interface IGamerMenuHandler : IEventSystemHandler
{
	bool OnGamerMenu();
}
