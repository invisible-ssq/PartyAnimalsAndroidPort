using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using ConfigData;
using UnityEngine;

public class SkinLoadManager : AutoCreateSingleton<SkinLoadManager>
{
	public List<SkinData> allSkinData = new List<SkinData>();

	public Dictionary<SkinData, List<SkinColorData>> allSkinColorSoloPrefabs = new Dictionary<SkinData, List<SkinColorData>>();

	public Dictionary<SkinData, List<SkinColorData>> allSkinColorTeam1Prefabs = new Dictionary<SkinData, List<SkinColorData>>();

	public Dictionary<SkinData, List<SkinColorData>> allSkinColorTeam2Prefabs = new Dictionary<SkinData, List<SkinColorData>>();

	public Dictionary<string, SkinParameterData> allSkinParameterDataDic = new Dictionary<string, SkinParameterData>();

	private bool m_IsLoaded;

	public int totalSkinCount => allSkinData.Count;

	public void LoadAllSkins()
	{
		if (m_IsLoaded)
		{
			return;
		}
		m_IsLoaded = true;
		Dictionary<string, Skin> allSkin = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSkin();
		foreach (KeyValuePair<string, Skin> item4 in allSkin)
		{
			SkinData skinData = new SkinData
			{
				shortCode = item4.Key,
				name = item4.Value.name,
				getWay = item4.Value.getWay,
				soloNum = item4.Value.soloNum,
				team1Num = item4.Value.team1Num,
				team2Num = item4.Value.team2Num
			};
			allSkinData.Add(skinData);
			List<SkinColorData> list = new List<SkinColorData>();
			allSkinColorSoloPrefabs.Add(skinData, list);
			List<SkinColorData> list2 = new List<SkinColorData>();
			allSkinColorTeam1Prefabs.Add(skinData, list2);
			List<SkinColorData> list3 = new List<SkinColorData>();
			allSkinColorTeam2Prefabs.Add(skinData, list3);
			for (int i = 0; i < item4.Value.soloNum; i++)
			{
				SkinColorData item = LoadSkinColorData("characterskin", item4.Value.name, i, _isSolo: true, 0);
				list.Add(item);
			}
			for (int j = 0; j < item4.Value.team1Num; j++)
			{
				SkinColorData item2 = LoadSkinColorData("characterskin", item4.Value.name, j, _isSolo: false, 1);
				list2.Add(item2);
			}
			for (int k = 0; k < item4.Value.team2Num; k++)
			{
				SkinColorData item3 = LoadSkinColorData("characterskin", item4.Value.name, k, _isSolo: false, 2);
				list3.Add(item3);
			}
		}
		AssetBundleManager.UnloadAsset("characterskin");
	}

	private static SkinColorData LoadSkinColorData(string skinAssetBundleName, string _skinName, int _colorIndex, bool _isSolo, int teamIndex)
	{
		SkinColorData skinColorData = new SkinColorData
		{
			skinName = _skinName,
			colorIndex = _colorIndex,
			isSolo = _isSolo,
			skinColorName = (_isSolo ? $"{_skinName}-Solo-{_colorIndex:d2}" : $"{_skinName}-Team{teamIndex}-{_colorIndex:d2}")
		};
		skinColorData.skinColorGo = AssetBundleManager.LoadAssetFromFile<GameObject>(skinAssetBundleName, skinColorData.skinColorName);
		if (skinColorData.skinColorGo != null)
		{
			GearMananger component = skinColorData.skinColorGo.GetComponent<GearMananger>();
			if (component != null)
			{
				skinColorData.sprite = component.portrait;
			}
		}
		return skinColorData;
	}

	public IEnumerator LoadAllSkinsAsync()
	{
		if (m_IsLoaded)
		{
			yield break;
		}
		m_IsLoaded = true;
		Dictionary<string, Skin> allSkinConfig = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSkin();
		foreach (KeyValuePair<string, Skin> keyValuePair in allSkinConfig)
		{
			SkinData skinData = new SkinData
			{
				shortCode = keyValuePair.Key,
				name = keyValuePair.Value.name,
				getWay = keyValuePair.Value.getWay,
				soloNum = keyValuePair.Value.soloNum,
				team1Num = keyValuePair.Value.team1Num,
				team2Num = keyValuePair.Value.team2Num
			};
			allSkinData.Add(skinData);
			List<SkinColorData> allSoloSkinColorDataList = new List<SkinColorData>();
			allSkinColorSoloPrefabs.Add(skinData, allSoloSkinColorDataList);
			List<SkinColorData> allTeam1SkinColorDataList = new List<SkinColorData>();
			allSkinColorTeam1Prefabs.Add(skinData, allTeam1SkinColorDataList);
			List<SkinColorData> allTeam2SkinColorDataList = new List<SkinColorData>();
			allSkinColorTeam2Prefabs.Add(skinData, allTeam2SkinColorDataList);
			int index2 = 0;
			while (index2 < keyValuePair.Value.soloNum)
			{
				yield return LoadSkinColorDataAsync("characterskin", keyValuePair.Value.name, index2, _isSolo: true, 0, delegate(SkinColorData skinColorData)
				{
					allSoloSkinColorDataList.Add(skinColorData);
				});
				int num = index2 + 1;
				index2 = num;
			}
			int index3 = 0;
			while (index3 < keyValuePair.Value.team1Num)
			{
				yield return LoadSkinColorDataAsync("characterskin", keyValuePair.Value.name, index3, _isSolo: false, 1, delegate(SkinColorData skinColorData)
				{
					allTeam1SkinColorDataList.Add(skinColorData);
				});
				int num = index3 + 1;
				index3 = num;
			}
			int index = 0;
			while (index < keyValuePair.Value.team2Num)
			{
				yield return LoadSkinColorDataAsync("characterskin", keyValuePair.Value.name, index, _isSolo: false, 2, delegate(SkinColorData skinColorData)
				{
					allTeam2SkinColorDataList.Add(skinColorData);
				});
				int num = index + 1;
				index = num;
			}
		}
		AssetBundleManager.UnloadAsset("characterskin");
	}

	private static IEnumerator LoadSkinColorDataAsync(string skinAssetBundleName, string _skinName, int _colorIndex, bool _isSolo, int teamIndex, Action<SkinColorData> callback)
	{
		string tempSkinColorName = (_isSolo ? $"{_skinName}-Solo-{_colorIndex:d2}" : $"{_skinName}-Team{teamIndex}-{_colorIndex:d2}");
		yield return AssetBundleManager.LoadGameObjectAsync(skinAssetBundleName, tempSkinColorName, delegate(GameObject go)
		{
			SkinColorData skinColorData = new SkinColorData
			{
				skinName = _skinName,
				colorIndex = _colorIndex,
				isSolo = _isSolo,
				skinColorName = tempSkinColorName,
				skinColorGo = go
			};
			if (skinColorData.skinColorGo != null)
			{
				GearMananger component = skinColorData.skinColorGo.GetComponent<GearMananger>();
				if (component != null)
				{
					skinColorData.sprite = component.portrait;
				}
			}
			callback?.Invoke(skinColorData);
		});
	}

	public void LoadAllSkinParameters()
	{
		Dictionary<string, SkinParameter> allSkinParameter = SingletonMonoBehaviour<ConfigDataManager>.singleton.GetAllSkinParameter();
		foreach (KeyValuePair<string, SkinParameter> item in allSkinParameter)
		{
			SkinParameterData value = new SkinParameterData
			{
				skinName = item.Key,
				maxHealth = item.Value.maxHealth,
				maxPower = item.Value.maxPower,
				powerConsumptionSpeed = item.Value.powerConsumptionSpeed,
				powerRegenerationSpeed = item.Value.powerRegenerationSpeed,
				healthRecoverSpeed = item.Value.healthRecoverSpeed,
				dizzyRecoverSpeed = item.Value.dizzyRecoverSpeed,
				antiElectrifiedMinDuration = item.Value.antiElectrifiedMinDuration,
				antiElectrifiedMaxDuration = item.Value.antiElectrifiedMaxDuration,
				antiElectrifiedRiseSpeed = item.Value.antiElectrifiedRiseSpeed,
				antiElectrifiedDropSpeed = item.Value.antiElectrifiedDropSpeed,
				customBankName = item.Value.customBankName,
				standingId = item.Value.standingId,
				walkingId = item.Value.walkingId,
				runningId = item.Value.runningId,
				useDefaultSound = item.Value.useDefaultSound,
				speedThresholdL1 = item.Value.speedThresholdL1,
				speedThresholdL2 = item.Value.speedThresholdL2,
				speedThresholdL3 = item.Value.speedThresholdL3
			};
			allSkinParameterDataDic.Add(item.Key, value);
		}
	}

	public string GetSkinName(int index)
	{
		if (index < 0 || index >= allSkinData.Count)
		{
			Debug.LogErrorFormat("Index {0} out of bound", index);
			return string.Empty;
		}
		return allSkinData[index].name;
	}

	public string[] GetAllSkinNames()
	{
		string[] array = new string[allSkinData.Count];
		for (int i = 0; i < allSkinData.Count; i++)
		{
			if (allSkinData[i] != null)
			{
				array[i] = allSkinData[i].name;
			}
		}
		return array;
	}

	public bool TryGetSkinIndex(string skinName, out int index)
	{
		index = 0;
		SkinData skinDataByName = GetSkinDataByName(skinName);
		if (skinDataByName != null)
		{
			index = allSkinData.IndexOf(skinDataByName);
			return true;
		}
		return false;
	}

	public SkinData GetSkinDataByIndex(int index)
	{
		if (index < 0 || index >= allSkinData.Count)
		{
			return null;
		}
		return allSkinData[index];
	}

	public SkinData GetSkinDataByName(string skinName)
	{
		for (int i = 0; i < allSkinData.Count; i++)
		{
			SkinData skinData = allSkinData[i];
			if (skinData.name == skinName)
			{
				return skinData;
			}
		}
		return null;
	}

	public SkinColorData GetSoloSkinColorData(string skinName, int colorIndex)
	{
		SkinData skinDataByName = GetSkinDataByName(skinName);
		List<SkinColorData> value = null;
		if (allSkinColorSoloPrefabs.TryGetValue(skinDataByName, out value) && value.Count > colorIndex)
		{
			return value[colorIndex];
		}
		Debug.LogErrorFormat("[SkinLoadManager] GetSoloSkinColorData skinName:{0}, colorIndex:{1}", skinName, colorIndex);
		return null;
	}

	public SkinColorData GetTeamSkinColorData(string skinName, int teamIndex, int colorIndex)
	{
		Dictionary<SkinData, List<SkinColorData>> dictionary = null;
		dictionary = ((teamIndex != 1) ? allSkinColorTeam2Prefabs : allSkinColorTeam1Prefabs);
		SkinData skinDataByName = GetSkinDataByName(skinName);
		List<SkinColorData> value = null;
		if (dictionary.TryGetValue(skinDataByName, out value))
		{
			return value[colorIndex];
		}
		Debug.LogErrorFormat("[SkinLoadManager] GetTeamSkinColorData skinName:{0}, teamIndex:{1}, colorIndex:{2}", skinName, teamIndex, colorIndex);
		return null;
	}

	public SkinData GetSkinDataByShortCode(string shortCode)
	{
		for (int i = 0; i < allSkinData.Count; i++)
		{
			SkinData skinData = allSkinData[i];
			if (skinData.shortCode == shortCode)
			{
				return skinData;
			}
		}
		return null;
	}

	public int GetSkinIndex(string skinName)
	{
		SkinData skinDataByName = GetSkinDataByName(skinName);
		if (skinDataByName != null)
		{
			return allSkinData.IndexOf(skinDataByName);
		}
		return -1;
	}
}
