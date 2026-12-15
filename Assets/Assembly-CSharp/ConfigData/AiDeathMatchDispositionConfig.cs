using MessagePack;
using NeoAi;

namespace ConfigData;

[MessagePackObject(false)]
public class AiDeathMatchDispositionConfig
{
	[Key(0)]
	public string map { get; set; }

	[Key(1)]
	public string gameType { get; set; }

	[Key(2)]
	public string disposition { get; set; }

	[Key(3)]
	public float attackPreferScale { get; set; }

	[Key(4)]
	public float fleePreferScale { get; set; }

	[Key(5)]
	public float deadZonePreferScale { get; set; }

	[Key(6)]
	public float throwPreferScale { get; set; }

	[Key(7)]
	public float grabWeaponPreferScale { get; set; }

	public bool Match(SelectableScene scene, GlobalVariables.GameModeType gameType, Disposition disposition)
	{
		string sceneName = scene.sceneName;
		string text = gameType.ToString();
		string text2 = disposition.ToString();
		if (map.ToLower().Contains(sceneName.ToLower()) && this.gameType.ToLower().Contains(text.ToLower()) && text2.ToLower().Contains(this.disposition.ToLower()))
		{
			return true;
		}
		return false;
	}
}
