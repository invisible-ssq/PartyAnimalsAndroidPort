using UnityEngine;

namespace Network;

public static class EventSender
{
	public static void SendServerToSpecialClientEvent(ClientEventId eventId, string clientId)
	{
		SendServerToSpecialClientEvent(eventId, clientId, string.Empty);
	}

	public static void SendServerToSpecialClientEvent(ClientEventId eventId, string clientId, string message)
	{
		Debug.LogFormat("[EventSender] SendServerToSpecialClientEvent eventId:{0}, clientId:{1}, message:{2}", eventId, clientId, message);
		BoltConnection connection = ServerManager.singleton.GetConnection(clientId);
		if (connection != null)
		{
			ServerToSingleClientEvent serverToSingleClientEvent = ServerToSingleClientEvent.Create(connection);
			serverToSingleClientEvent.eventId = (int)eventId;
			serverToSingleClientEvent.clientId = clientId;
			serverToSingleClientEvent.message = message;
			serverToSingleClientEvent.Send();
		}
	}

	public static void SendServerToAllClientEvent(ClientEventId eventID)
	{
		SendServerToAllClientEvent(eventID, string.Empty);
	}

	public static void SendServerToAllClientEvent(ClientEventId eventId, string message)
	{
		Debug.LogFormat("[EventSender] SendServerToAllClientEvent eventId:{0}, message:{1}", eventId, message);
		ServerToAllClientEvent serverToAllClientEvent = ServerToAllClientEvent.Create();
		serverToAllClientEvent.eventId = (int)eventId;
		serverToAllClientEvent.message = message;
		serverToAllClientEvent.Send();
	}

	public static void SendClientToServerEvent(ServerEventId eventId)
	{
		SendClientToServerEvent(eventId, string.Empty);
	}

	public static void SendClientToServerEvent(ServerEventId eventId, string message)
	{
		Debug.LogFormat("[EventSender] SendClientToServerEvent eventId:{0}, message:{1}", eventId, message);
		if (BoltNetwork.isClient)
		{
			ClientToServerEvent clientToServerEvent = ClientToServerEvent.Create();
			clientToServerEvent.clientId = SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId;
			clientToServerEvent.eventId = (int)eventId;
			clientToServerEvent.message = message;
			clientToServerEvent.Send();
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isOfflineMode)
		{
			AutoCreateSingleton<ServerEventHandler>.singleton.HandleEvent(eventId, SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId, message, ServerEventHandler.DispatchType.Offline);
		}
	}
}
