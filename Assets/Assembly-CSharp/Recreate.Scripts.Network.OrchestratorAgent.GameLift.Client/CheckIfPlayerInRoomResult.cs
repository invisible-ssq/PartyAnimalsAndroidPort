using Network.OrchestratorAgent;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class CheckIfPlayerInRoomResult
{
	public enum ResultCode
	{
		NotInRoom,
		AlreadyInRoom,
		Error
	}

	public ResultCode code { get; private set; }

	public HeoGameProperty property { get; private set; }

	public string playerSessionId { get; private set; }

	public CheckIfPlayerInRoomResult(ResultCode code, HeoGameProperty existRoom, string existPlayerSessionId)
	{
		this.code = code;
		property = existRoom;
		playerSessionId = existPlayerSessionId;
	}

	public override string ToString()
	{
		return code.ToString() + ";" + ((property == null) ? "null" : property.ToString()) + ";" + playerSessionId;
	}
}
