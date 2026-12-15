using System.Collections.Generic;
using ConfigData;
using UnityEngine;

public class AccountPortraitLoadManager : AutoCreateSingleton<AccountPortraitLoadManager>
{
	public readonly List<PortraitData> allPortraitData = new List<PortraitData>();

	public void LoadAllPortraits()
	{
		if (allPortraitData.Count > 0)
		{
			return;
		}
		Dictionary<string, AccountPortrait> allAccountPortrait = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllAccountPortrait();
		foreach (KeyValuePair<string, AccountPortrait> item in allAccountPortrait)
		{
			PortraitData portraitData = new PortraitData();
			portraitData.shortCode = item.Key;
			portraitData.name = item.Value.name;
			portraitData.getWay = item.Value.getWay;
			portraitData.sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("accountportrait", item.Value.name);
			allPortraitData.Add(portraitData);
		}
	}

	public PortraitData GetPortraitDataByShortCode(string shortCode)
	{
		for (int i = 0; i < allPortraitData.Count; i++)
		{
			PortraitData portraitData = allPortraitData[i];
			if (portraitData.shortCode == shortCode)
			{
				return portraitData;
			}
		}
		return null;
	}
}
