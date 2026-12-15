using Amazon;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent;

internal class AwsLambdaClientInfo
{
	public StaticGameInfo.Region region = StaticGameInfo.Region.Na;

	public JObject authRequest;

	public bool isInQueue = false;

	public string queueTicket = "";

	public void SetRegion(string s)
	{
		region = DataHelpers.GetRegionFromRegionEndpoint(s);
	}

	public bool IsSuitableForClientRegion()
	{
		return region == SingletonMonoBehaviour<StaticGameInfo>.singleton.region;
	}

	public bool IsSuitableForGameSessionId(string id)
	{
		RegionEndpoint regionEndpointFromGameSessionId = GameLiftUtility.GetRegionEndpointFromGameSessionId(id);
		return IsSuitableForRegionEndpoint(regionEndpointFromGameSessionId);
	}

	public bool IsSuitableForRegionEndpoint(RegionEndpoint regionEndpoint)
	{
		return (regionEndpoint == RegionEndpoint.CNNorth1 && region == StaticGameInfo.Region.Cn) || (regionEndpoint != RegionEndpoint.CNNorth1 && region == StaticGameInfo.Region.Na);
	}
}
