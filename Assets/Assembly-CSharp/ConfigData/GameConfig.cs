using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class GameConfig
{
	[Key(0)]
	public string value { get; set; }
}
