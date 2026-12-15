using System.Collections.Generic;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

namespace Recreate.Scripts.Network.Account;

public class DestinationAscByPingComparer : IComparer<Destination>
{
	public int Compare(Destination x, Destination y)
	{
		int ping = GameLiftPingHelper.singleton.GetPing(x.region);
		int ping2 = GameLiftPingHelper.singleton.GetPing(y.region);
		return ping - ping2;
	}
}
