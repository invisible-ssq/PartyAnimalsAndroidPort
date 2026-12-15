using System;
using System.IO;
using System.Text;
using Bolt;
using Recreate.Scripts.Utilities;
using UdpKit;
using UnityEngine;

namespace Network;

[BoltGlobalBehaviour(BoltNetworkModes.Client)]
public class ClientEventReceiver : GlobalEventListener
{
	public override void Connected(BoltConnection connection)
	{
		LoginToken loginToken = (LoginToken)connection.AcceptToken;
		Debug.LogFormat("[ClientEventReceiver] Connected loginToken:{0}", loginToken);
		base.Connected(connection);
	}

	public override void OnEvent(ServerToSingleClientEvent evnt)
	{
		base.OnEvent(evnt);
		ClientEventId clientEventId = (ClientEventId)Enum.ToObject(typeof(ClientEventId), evnt.eventId);
		Debug.LogFormat("[ClientEventReceiver] Client receive single event, clientEventId:{0}, clientId:{1}, message:{2}", clientEventId, evnt.clientId, evnt.message);
		string clientId = evnt.clientId;
		if (string.IsNullOrEmpty(clientId))
		{
			Debug.LogError("clientId is null or empty!!");
		}
		else if (SingletonMonoBehaviour<StaticGameInfo>.singleton.selfClientId == clientId)
		{
			AutoCreateSingleton<ClientEventHandler>.singleton.HandleEvent(clientEventId, evnt.message);
		}
	}

	public override void OnEvent(ServerToAllClientEvent evnt)
	{
		base.OnEvent(evnt);
		ClientEventId clientEventId = (ClientEventId)Enum.ToObject(typeof(ClientEventId), evnt.eventId);
		Debug.LogFormat("[ClientEventReceiver] Client receive all event, clientEventId:{0}, message:{1}", clientEventId, evnt.message);
		AutoCreateSingleton<ClientEventHandler>.singleton.HandleEvent(clientEventId, evnt.message);
	}

	public override void StreamDataReceived(BoltConnection connection, UdpStreamData data)
	{
		base.StreamDataReceived(connection, data);
		byte[] data2 = data.Data;
		string @string = Encoding.UTF8.GetString(data2);
		string extension = Path.GetExtension(SingletonMonoBehaviour<LogHelper>.singleton.logRealPathname);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(SingletonMonoBehaviour<LogHelper>.singleton.logRealPathname);
		string path = $"{fileNameWithoutExtension}-Server.{extension}";
		StreamWriter streamWriter = File.CreateText(path);
		streamWriter.Write(@string);
	}
}
