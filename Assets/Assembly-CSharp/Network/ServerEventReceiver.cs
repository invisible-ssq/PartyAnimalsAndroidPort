using System;
using Bolt;
using UnityEngine;

namespace Network;

[BoltGlobalBehaviour(BoltNetworkModes.Host)]
public class ServerEventReceiver : GlobalEventListener
{
	public override void OnEvent(ClientToServerEvent evnt)
	{
		ServerEventId serverEventId = (ServerEventId)Enum.ToObject(typeof(ServerEventId), evnt.eventId);
		Debug.LogFormat("[ServerEventReceiver] Server receive event, serverEventId:{0}, clientId:{1}, message:{2}", serverEventId, evnt.clientId, evnt.message);
		base.OnEvent(evnt);
		AutoCreateSingleton<ServerEventHandler>.singleton.HandleEvent(serverEventId, evnt.clientId, evnt.message, ServerEventHandler.DispatchType.Server);
	}
}
