using UnityEngine.EventSystems;

namespace Ui.JoystickEvents;

public static class JoystickEventFunction
{
	private static readonly ExecuteEvents.EventFunction<IGamerMenuHandler> s_GamerMenuHandler = Execute;

	public static ExecuteEvents.EventFunction<IGamerMenuHandler> gamerMenuHandler => s_GamerMenuHandler;

	private static void Execute(IGamerMenuHandler handler, BaseEventData eventData)
	{
		if (handler.OnGamerMenu())
		{
			eventData.Use();
		}
	}
}
