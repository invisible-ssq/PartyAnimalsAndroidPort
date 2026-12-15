using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class CheckGameSessionPlacementResult
{
	public enum CheckGameSessionPlacementCode
	{
		Error,
		Success,
		Overtime
	}

	public CheckGameSessionPlacementCode code { get; private set; }

	public JObject response { get; private set; }

	public CheckGameSessionPlacementResult(CheckGameSessionPlacementCode code, JObject response)
	{
		this.code = code;
		this.response = response;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
