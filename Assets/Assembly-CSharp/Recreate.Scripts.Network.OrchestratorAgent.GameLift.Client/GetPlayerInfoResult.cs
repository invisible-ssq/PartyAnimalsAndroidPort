using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class GetPlayerInfoResult
{
	public enum GetPlayerInfoCode
	{
		Error,
		InvalidPlayerId,
		Success
	}

	public string id;

	public PlayerInfo info;

	public GetPlayerInfoCode code { get; private set; }

	public GetPlayerInfoResult(GetPlayerInfoCode code, JObject info)
	{
		this.code = code;
		this.info = new PlayerInfo(info);
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
