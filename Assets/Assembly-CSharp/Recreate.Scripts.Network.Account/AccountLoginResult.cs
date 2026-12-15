using Network.Account;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.Account;

public class AccountLoginResult : AuthResult
{
	public enum AccountLoginResultCode
	{
		Success,
		NoResponse,
		Error,
		InvalidVersion,
		Overtime,
		Unrecognised,
		InQueue,
		ContinueQueue
	}

	public AccountLoginResultCode code;

	public string reason;

	public LoginResultInfo info;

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
