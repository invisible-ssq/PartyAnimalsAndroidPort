using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.Account;

public class AccountRegisterResult : AuthResult
{
	public enum AccountRegisterResultCode
	{
		Success,
		NoResponse,
		Error,
		InvalidVersion,
		UsernameTaken,
		InQueue,
		ContinueQueue
	}

	public AccountRegisterResultCode code;

	public string reason;

	public void SetServerConfig(JObject serverConfig)
	{
		if (serverConfig != null)
		{
			isServerAvailable = bool.Parse((string)serverConfig["Enable"]);
			serverNotice = (string)serverConfig["Notice"];
		}
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
