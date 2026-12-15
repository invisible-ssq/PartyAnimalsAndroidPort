using System.Collections.Generic;
using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class ConfigDataDict
{
	[Key(0)]
	public Dictionary<string, AccountPortrait> accountPortrait { get; set; }

	[Key(1)]
	public Dictionary<string, AdditiveScene> additiveScene { get; set; }

	[Key(2)]
	public Dictionary<int, AiDeathMatchDispositionConfig> aiDeathMatchDispositionConfig { get; set; }

	[Key(3)]
	public Dictionary<int, AiSceneAotLoadData> aiSceneAotLoadData { get; set; }

	[Key(4)]
	public Dictionary<string, GameConfig> gameConfig { get; set; }

	[Key(5)]
	public Dictionary<int, LevelExperience> levelExperience { get; set; }

	[Key(6)]
	public Dictionary<string, RoomListForDebug> roomListForDebug { get; set; }

	[Key(7)]
	public Dictionary<int, SelectableScene> selectableScene { get; set; }

	[Key(8)]
	public Dictionary<string, Skin> skin { get; set; }

	[Key(9)]
	public Dictionary<string, SkinParameter> skinParameter { get; set; }

	[Key(10)]
	public Dictionary<int, SoundConfig> soundConfig { get; set; }

	[Key(11)]
	public Dictionary<string, Weapon> weapon { get; set; }
}
