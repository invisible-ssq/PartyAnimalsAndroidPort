using Newtonsoft.Json;

namespace Assets.Recreate.Scripts.Network.Account;

public class LobbyMember
{
	public string id = "";

	public string steamName = "";

	public string displayName = "";

	public bool isOwner = false;

	public string avatar = "200";

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
