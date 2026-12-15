using Network;
using Network.OrchestratorAgent;
using Newtonsoft.Json;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class StartQuickMatchResult
{
	public enum StartQuickMatchCode
	{
		Error,
		Success,
		InvalidVersion,
		Cancelled,
		GamerAlreadyInGame
	}

	public HeoGameProperty roomProperty;

	public LoginToken loginToken;

	public StartQuickMatchCode code { get; private set; }

	public StartQuickMatchResult(StartQuickMatchCode code)
	{
		this.code = code;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
