using Newtonsoft.Json;

namespace Recreate.Scripts.Network.Account;

public class ServerInfoResult
{
	public enum ServerInfoResultCode
	{
		Success,
		Error
	}

	public ServerInfoResultCode code;

	public bool isServerAvailable;

	public string serverNotice;

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
