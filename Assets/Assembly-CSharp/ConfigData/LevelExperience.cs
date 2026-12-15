using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class LevelExperience
{
	[Key(0)]
	public int experience { get; set; }

	[Key(1)]
	public string portarit { get; set; }

	[Key(2)]
	public string skin { get; set; }
}
