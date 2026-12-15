using Newtonsoft.Json;

namespace Recreate.Scripts.Network.Account;

public class SelectAvatarResult
{
	public enum ResultCode
	{
		Error,
		NotOwn,
		Invalid,
		Success
	}

	public ResultCode code { get; private set; }

	public SelectAvatarResult(ResultCode code)
	{
		this.code = code;
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
