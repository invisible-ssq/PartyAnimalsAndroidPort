using System;
using Newtonsoft.Json.Linq;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent;

internal class AwsLambdaRequestMission
{
	public JObject request;

	public Action<JObject> callback;
}
