using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class PlayerInfo
{
	public string avatar;

	public string specialId = "";

	public string displayName;

	public PlayerInfo(JObject data)
	{
		avatar = string.Concat((object)data["AvatarId"]);
		displayName = (string)data["DisplayName"];
	}
}
