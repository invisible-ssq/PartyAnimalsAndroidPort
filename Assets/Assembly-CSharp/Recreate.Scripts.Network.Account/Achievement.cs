using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace Recreate.Scripts.Network.Account;

public class Achievement
{
	public int id;

	public string name;

	public string displayName;

	public string description;

	public List<string> awards;

	public bool achieved;

	public Achievement(JObject data)
	{
		id = (int)data["id"];
		name = (string)data["name"];
		displayName = (string)data["displayName"];
		description = (string)data["description"];
		awards = ((JArray)data["awards"]).ToObject<List<string>>();
		achieved = (bool)data["achieved"];
	}
}
