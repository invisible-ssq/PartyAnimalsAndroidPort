using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class Skin
{
	[Key(0)]
	public string name { get; set; }

	[Key(1)]
	public int getWay { get; set; }

	[Key(2)]
	public int soloNum { get; set; }

	[Key(3)]
	public int team1Num { get; set; }

	[Key(4)]
	public int team2Num { get; set; }
}
