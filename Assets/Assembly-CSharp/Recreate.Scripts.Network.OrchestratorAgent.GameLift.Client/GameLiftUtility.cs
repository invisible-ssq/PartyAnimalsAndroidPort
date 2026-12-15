using Amazon;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class GameLiftUtility
{
	public static bool IsValidGameSessionId(string id)
	{
		string[] array = id.Split(':');
		return array.Length == 6;
	}

	public static int GetPingByGameSessionId(string id)
	{
		string[] array = id.Split(':');
		RegionEndpoint bySystemName = RegionEndpoint.GetBySystemName(array[3]);
		return GameLiftPingHelper.singleton.GetPing(bySystemName);
	}

	public static RegionEndpoint GetRegionEndpointFromGameSessionId(string id)
	{
		string[] array = id.Split(':');
		return RegionEndpoint.GetBySystemName(array[3]);
	}
}
