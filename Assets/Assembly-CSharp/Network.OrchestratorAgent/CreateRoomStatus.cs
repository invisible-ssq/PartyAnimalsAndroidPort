using System.Text;

namespace Network.OrchestratorAgent;

public class CreateRoomStatus
{
	public enum Status
	{
		Error,
		Success
	}

	public enum ErrorReason
	{
		NetworkError,
		GamerAlreadyInGame,
		TooFrequently,
		Overtime,
		InvalidVersion
	}

	public Status status = Status.Error;

	public ErrorReason errorReason = ErrorReason.NetworkError;

	public HeoGameProperty roomProperty;

	public string playerSessionId = "";

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[status:{0}", status);
		if (roomProperty == null)
		{
			stringBuilder.Append(", roomProperty:null");
		}
		else
		{
			stringBuilder.AppendFormat(", roomProperty:{0}", roomProperty);
		}
		stringBuilder.AppendFormat(", playerSessionId:{0}", playerSessionId);
		stringBuilder.AppendFormat(", errorReason:{0}", errorReason);
		return stringBuilder.ToString();
	}
}
