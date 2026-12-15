using MessagePack;

namespace ConfigData;

[MessagePackObject(false)]
public class AiSceneAotLoadData
{
	[Key(0)]
	public string map { get; set; }

	[Key(1)]
	public string gameType { get; set; }

	[Key(2)]
	public string sceneCtrl { get; set; }

	[Key(3)]
	public string aiModule { get; set; }

	[Key(4)]
	public string assetBundle_NavMesh { get; set; }

	[Key(5)]
	public string assetBundle_HeightMap { get; set; }

	[Key(6)]
	public string aiCtrlType_HostedAi { get; set; }

	[Key(7)]
	public string aiCtrlType_Ai { get; set; }

	[Key(8)]
	public string aiCtrlType_HostedCtrl { get; set; }

	[Key(9)]
	public string aiCtrlType_Ctrl { get; set; }

	public bool Match(SelectableScene scene, GlobalVariables.GameModeType gameType)
	{
		string sceneName = scene.sceneName;
		string text = gameType.ToString();
		if (map.ToLower().Contains(sceneName.ToLower()) && this.gameType.ToLower().Contains(text.ToLower()))
		{
			return true;
		}
		return false;
	}
}
