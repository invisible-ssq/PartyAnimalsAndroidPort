using Amazon;
using Newtonsoft.Json;

namespace Recreate.Scripts.Network.Account;

public class Destination
{
	public string id;

	[JsonIgnore]
	public RegionEndpoint region;

	public Destination(string data)
	{
		id = data;
		region = RegionEndpoint.GetBySystemName(GetRegionFromFleetId(data));
	}

	private string GetRegionFromFleetId(string id)
	{
		string[] array = id.Split(':');
		return array[array.Length - 3];
	}

	public override string ToString()
	{
		return JsonConvert.SerializeObject(this);
	}
}
