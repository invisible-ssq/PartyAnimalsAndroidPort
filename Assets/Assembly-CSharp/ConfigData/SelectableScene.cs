using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class SelectableScene
{
	[Key(0)]
	public string sceneName { get; set; }

	[Key(1)]
	public string disPlayName { get; set; }

	[Key(2)]
	public bool isTeamMode { get; set; }

	[Key(3)]
	public string gameModeType { get; set; }

	[Key(4)]
	public bool isFormalMap { get; set; }

	[Key(5)]
	public string gameMode { get; set; }
}
