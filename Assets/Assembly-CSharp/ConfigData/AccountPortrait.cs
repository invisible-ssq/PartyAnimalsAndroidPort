using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class AccountPortrait
{
	[Key(0)]
	public string name { get; set; }

	[Key(1)]
	public int getWay { get; set; }
}
