using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BaseSceneConfig", menuName = "SceneConfig/LoadingSceneConfig", order = 1)]
public class LoadingSceneConfig : ScriptableObject
{
	public string tipsCategoryName = "LoadingTips";

	[Header("Tips list")]
	public List<TipsInfo> tipsInfoList;

	public string GetRandomTipsTermName(string mapName)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < tipsInfoList.Count; i++)
		{
			TipsInfo tipsInfo = tipsInfoList[i];
			if (tipsInfo.mapName == "Generals" || tipsInfo.mapName == mapName)
			{
				list.AddRange(tipsInfo.termNameList);
			}
		}
		int index = Random.Range(0, list.Count);
		return tipsCategoryName + "/" + list[index];
	}
}
