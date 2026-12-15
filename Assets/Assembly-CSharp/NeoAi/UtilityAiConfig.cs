using System.Collections.Generic;
using ConfigData;

namespace NeoAi;

public static class UtilityAiConfig
{
	public static AiSceneAotLoadData GetAiAotLoadConfig(SelectableScene scene, GlobalVariables.GameModeType gameType)
	{
		AiSceneAotLoadData result = null;
		Dictionary<int, AiSceneAotLoadData> allAiSceneAotLoadData = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAiSceneAotLoadData();
		foreach (AiSceneAotLoadData value in allAiSceneAotLoadData.Values)
		{
			if (value.Match(scene, gameType))
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public static AiDeathMatchDispositionConfig GetAiDmdConfig(SelectableScene scene, GlobalVariables.GameModeType gameType, Disposition disposition)
	{
		AiDeathMatchDispositionConfig result = null;
		Dictionary<int, AiDeathMatchDispositionConfig> allAiDeathMatchDispositionConfig = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAiDeathMatchDispositionConfig();
		foreach (AiDeathMatchDispositionConfig value in allAiDeathMatchDispositionConfig.Values)
		{
			if (value.Match(scene, gameType, disposition))
			{
				result = value;
				break;
			}
		}
		return result;
	}
}
