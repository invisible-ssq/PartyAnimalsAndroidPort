using Network.OrchestratorAgent;
using Newtonsoft.Json;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class ConnectRoomResult
{
	public enum ConnectRoomResultCode
	{
		Connecting,
		Error,
		PwdWrong,
		RoomFull,
		GameExited,
		GamerAlreadyInGame,
		InvalidVersion
	}

	public ConnectRoomResultCode code { get; private set; }

	public HeoGameProperty existRoom { get; private set; }

	public string existPlayerSessionId { get; private set; }

	public ConnectRoomResult(ConnectRoomResultCode code, HeoGameProperty existRoom, string existPlayerSessionId)
	{
		this.code = code;
		this.existRoom = existRoom;
		this.existPlayerSessionId = existPlayerSessionId;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
