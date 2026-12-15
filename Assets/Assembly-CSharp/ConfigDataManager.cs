using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using AssetBundles;
using ConfigData;
using MessagePack.Resolvers;
using UnityEngine;

public class ConfigDataManager : SingletonMonoBehaviour<ConfigDataManager>
{
	private Dictionary<string, AccountPortrait> m_AccountPortrait;

	private Dictionary<string, AdditiveScene> m_AdditiveScene;

	private Dictionary<int, AiDeathMatchDispositionConfig> m_AiDeathMatchDispositionConfig;

	private Dictionary<int, AiSceneAotLoadData> m_AiSceneAotLoadData;

	private Dictionary<string, GameConfig> m_GameConfig;

	private Dictionary<int, LevelExperience> m_LevelExperience;

	private Dictionary<string, RoomListForDebug> m_RoomListForDebug;

	private Dictionary<int, SelectableScene> m_SelectableScene;

	private Dictionary<string, Skin> m_Skin;

	private Dictionary<string, SkinParameter> m_SkinParameter;

	private Dictionary<int, SoundConfig> m_SoundConfig;

	private Dictionary<string, ConfigData.Weapon> m_Weapon;

	private Action m_ReadAccountPortraitFinished;

	private Action m_ReadAdditiveSceneFinished;

	private Action m_ReadAiDeathMatchDispositionConfigFinished;

	private Action m_ReadAiSceneAotLoadDataFinished;

	private Action m_ReadGameConfigFinished;

	private Action m_ReadLevelExperienceFinished;

	private Action m_ReadRoomListForDebugFinished;

	private Action m_ReadSelectableSceneFinished;

	private Action m_ReadSkinFinished;

	private Action m_ReadSkinParameterFinished;

	private Action m_ReadSoundConfigFinished;

	private Action m_ReadWeaponFinished;

	public bool editorReadFromFile = true;

	private bool m_ReadFromFile;

	public bool isReadDone { get; set; }

	public List<AdditiveSceneInfo> GetAdditiveSceneInfo(string sceneName)
	{
		List<AdditiveSceneInfo> list = new List<AdditiveSceneInfo>();
		if (m_AdditiveScene.ContainsKey(sceneName))
		{
			foreach (string scene in m_AdditiveScene[sceneName].scenes)
			{
				string[] array = scene.Split('|');
				AdditiveSceneInfo item = default(AdditiveSceneInfo);
				item.sceneName = array[0];
				item.assetBundleName = array[1];
				list.Add(item);
			}
		}
		return list;
	}

	public Dictionary<string, AccountPortrait> GetAllAccountPortrait()
	{
		return m_AccountPortrait;
	}

	public AccountPortrait GetAccountPortraitBy(string key)
	{
		if (m_AccountPortrait == null || !m_AccountPortrait.ContainsKey(key))
		{
			return null;
		}
		return m_AccountPortrait[key];
	}

	public string GetNameFromAccountPortraitBy(string key)
	{
		return GetAccountPortraitBy(key)?.name;
	}

	public int GetGetWayFromAccountPortraitBy(string key)
	{
		return GetAccountPortraitBy(key)?.getWay ?? 0;
	}

	public Dictionary<string, AdditiveScene> GetAllAdditiveScene()
	{
		return m_AdditiveScene;
	}

	public AdditiveScene GetAdditiveSceneBy(string key)
	{
		if (m_AdditiveScene == null || !m_AdditiveScene.ContainsKey(key))
		{
			return null;
		}
		return m_AdditiveScene[key];
	}

	public List<string> GetScenesFromAdditiveSceneBy(string key)
	{
		return GetAdditiveSceneBy(key)?.scenes;
	}

	public Dictionary<int, AiDeathMatchDispositionConfig> GetAllAiDeathMatchDispositionConfig()
	{
		return m_AiDeathMatchDispositionConfig;
	}

	public AiDeathMatchDispositionConfig GetAiDeathMatchDispositionConfigBy(int key)
	{
		if (m_AiDeathMatchDispositionConfig == null || !m_AiDeathMatchDispositionConfig.ContainsKey(key))
		{
			return null;
		}
		return m_AiDeathMatchDispositionConfig[key];
	}

	public string GetMapFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.map;
	}

	public string GetGameTypeFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.gameType;
	}

	public string GetDispositionFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.disposition;
	}

	public float GetAttackPreferScaleFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.attackPreferScale ?? 0f;
	}

	public float GetFleePreferScaleFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.fleePreferScale ?? 0f;
	}

	public float GetDeadZonePreferScaleFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.deadZonePreferScale ?? 0f;
	}

	public float GetThrowPreferScaleFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.throwPreferScale ?? 0f;
	}

	public float GetGrabWeaponPreferScaleFromAiDeathMatchDispositionConfigBy(int key)
	{
		return GetAiDeathMatchDispositionConfigBy(key)?.grabWeaponPreferScale ?? 0f;
	}

	public Dictionary<int, AiSceneAotLoadData> GetAllAiSceneAotLoadData()
	{
		return m_AiSceneAotLoadData;
	}

	public AiSceneAotLoadData GetAiSceneAotLoadDataBy(int key)
	{
		if (m_AiSceneAotLoadData == null || !m_AiSceneAotLoadData.ContainsKey(key))
		{
			return null;
		}
		return m_AiSceneAotLoadData[key];
	}

	public string GetMapFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.map;
	}

	public string GetGameTypeFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.gameType;
	}

	public string GetSceneCtrlFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.sceneCtrl;
	}

	public string GetAiModuleFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.aiModule;
	}

	public string GetAssetBundle_NavMeshFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.assetBundle_NavMesh;
	}

	public string GetAssetBundle_HeightMapFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.assetBundle_HeightMap;
	}

	public string GetAiCtrlType_HostedAiFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.aiCtrlType_HostedAi;
	}

	public string GetAiCtrlType_AiFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.aiCtrlType_Ai;
	}

	public string GetAiCtrlType_HostedCtrlFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.aiCtrlType_HostedCtrl;
	}

	public string GetAiCtrlType_CtrlFromAiSceneAotLoadDataBy(int key)
	{
		return GetAiSceneAotLoadDataBy(key)?.aiCtrlType_Ctrl;
	}

	public Dictionary<string, GameConfig> GetAllGameConfig()
	{
		return m_GameConfig;
	}

	public GameConfig GetGameConfigBy(string key)
	{
		if (m_GameConfig == null || !m_GameConfig.ContainsKey(key))
		{
			return null;
		}
		return m_GameConfig[key];
	}

	public string GetValueFromGameConfigBy(string key)
	{
		return GetGameConfigBy(key)?.value;
	}

	public Dictionary<int, LevelExperience> GetAllLevelExperience()
	{
		return m_LevelExperience;
	}

	public LevelExperience GetLevelExperienceBy(int key)
	{
		if (m_LevelExperience == null || !m_LevelExperience.ContainsKey(key))
		{
			return null;
		}
		return m_LevelExperience[key];
	}

	public int GetExperienceFromLevelExperienceBy(int key)
	{
		return GetLevelExperienceBy(key)?.experience ?? 0;
	}

	public string GetPortaritFromLevelExperienceBy(int key)
	{
		return GetLevelExperienceBy(key)?.portarit;
	}

	public string GetSkinFromLevelExperienceBy(int key)
	{
		return GetLevelExperienceBy(key)?.skin;
	}

	public Dictionary<string, RoomListForDebug> GetAllRoomListForDebug()
	{
		return m_RoomListForDebug;
	}

	public RoomListForDebug GetRoomListForDebugBy(string key)
	{
		if (m_RoomListForDebug == null || !m_RoomListForDebug.ContainsKey(key))
		{
			return null;
		}
		return m_RoomListForDebug[key];
	}

	public string GetRoomNameFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.roomName;
	}

	public string GetPwdHashFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.pwdHash;
	}

	public string GetGameModeTypeFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.gameModeType;
	}

	public bool GetIsGamingFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.isGaming ?? false;
	}

	public int GetCurPlayerNumberFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.curPlayerNumber ?? 0;
	}

	public int GetPingFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.ping ?? 0;
	}

	public int GetObserverNumFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.observerNum ?? 0;
	}

	public string GetClosedSeatsMaskFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.closedSeatsMask;
	}

	public string GetDescriptionFromRoomListForDebugBy(string key)
	{
		return GetRoomListForDebugBy(key)?.description;
	}

	public Dictionary<int, SelectableScene> GetAllSelectableScene()
	{
		return m_SelectableScene;
	}

	public SelectableScene GetSelectableSceneBy(int key)
	{
		if (m_SelectableScene == null || !m_SelectableScene.ContainsKey(key))
		{
			return null;
		}
		return m_SelectableScene[key];
	}

	public string GetSceneNameFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.sceneName;
	}

	public string GetDisPlayNameFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.disPlayName;
	}

	public bool GetIsTeamModeFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.isTeamMode ?? false;
	}

	public string GetGameModeTypeFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.gameModeType;
	}

	public bool GetIsFormalMapFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.isFormalMap ?? false;
	}

	public string GetGameModeFromSelectableSceneBy(int key)
	{
		return GetSelectableSceneBy(key)?.gameMode;
	}

	public Dictionary<string, Skin> GetAllSkin()
	{
		return m_Skin;
	}

	public Skin GetSkinBy(string key)
	{
		if (m_Skin == null || !m_Skin.ContainsKey(key))
		{
			return null;
		}
		return m_Skin[key];
	}

	public string GetNameFromSkinBy(string key)
	{
		return GetSkinBy(key)?.name;
	}

	public int GetGetWayFromSkinBy(string key)
	{
		return GetSkinBy(key)?.getWay ?? 0;
	}

	public int GetSoloNumFromSkinBy(string key)
	{
		return GetSkinBy(key)?.soloNum ?? 0;
	}

	public int GetTeam1NumFromSkinBy(string key)
	{
		return GetSkinBy(key)?.team1Num ?? 0;
	}

	public int GetTeam2NumFromSkinBy(string key)
	{
		return GetSkinBy(key)?.team2Num ?? 0;
	}

	public Dictionary<string, SkinParameter> GetAllSkinParameter()
	{
		return m_SkinParameter;
	}

	public SkinParameter GetSkinParameterBy(string key)
	{
		if (m_SkinParameter == null || !m_SkinParameter.ContainsKey(key))
		{
			return null;
		}
		return m_SkinParameter[key];
	}

	public int GetMaxHealthFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.maxHealth ?? 0;
	}

	public int GetMaxPowerFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.maxPower ?? 0;
	}

	public int GetPowerConsumptionSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.powerConsumptionSpeed ?? 0;
	}

	public int GetPowerRegenerationSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.powerRegenerationSpeed ?? 0;
	}

	public int GetHealthRecoverSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.healthRecoverSpeed ?? 0;
	}

	public int GetDizzyRecoverSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.dizzyRecoverSpeed ?? 0;
	}

	public int GetAntiElectrifiedMinDurationFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.antiElectrifiedMinDuration ?? 0;
	}

	public int GetAntiElectrifiedMaxDurationFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.antiElectrifiedMaxDuration ?? 0;
	}

	public int GetAntiElectrifiedRiseSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.antiElectrifiedRiseSpeed ?? 0;
	}

	public int GetAntiElectrifiedDropSpeedFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.antiElectrifiedDropSpeed ?? 0;
	}

	public string GetCustomBankNameFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.customBankName;
	}

	public string GetStandingIdFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.standingId;
	}

	public string GetWalkingIdFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.walkingId;
	}

	public string GetRunningIdFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.runningId;
	}

	public bool GetUseDefaultSoundFromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.useDefaultSound ?? false;
	}

	public float GetSpeedThresholdL1FromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.speedThresholdL1 ?? 0f;
	}

	public float GetSpeedThresholdL2FromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.speedThresholdL2 ?? 0f;
	}

	public float GetSpeedThresholdL3FromSkinParameterBy(string key)
	{
		return GetSkinParameterBy(key)?.speedThresholdL3 ?? 0f;
	}

	public Dictionary<int, SoundConfig> GetAllSoundConfig()
	{
		return m_SoundConfig;
	}

	public SoundConfig GetSoundConfigBy(int key)
	{
		if (m_SoundConfig == null || !m_SoundConfig.ContainsKey(key))
		{
			return null;
		}
		return m_SoundConfig[key];
	}

	public int GetSoundTypeFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.soundType ?? 0;
	}

	public string GetPrefabAssetNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.prefabAssetName;
	}

	public string GetPrefabAssetPathFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.prefabAssetPath;
	}

	public string GetPrefabAssetBundleNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.prefabAssetBundleName;
	}

	public string GetAudioClipNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioClipName;
	}

	public string GetAudioClipPathFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioClipPath;
	}

	public int GetSoundGroupFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.soundGroup ?? 0;
	}

	public string GetAudioClipAssetBundleNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioClipAssetBundleName;
	}

	public string GetAudioMixerGroupNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioMixerGroupName;
	}

	public string GetAudioMixerGroupPathFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioMixerGroupPath;
	}

	public string GetAudioMixerGroupAssetBundleNameFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.audioMixerGroupAssetBundleName;
	}

	public int GetSoundPlayModeFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.soundPlayMode ?? 0;
	}

	public bool GetPlayOnStartFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.playOnStart ?? false;
	}

	public bool GetIsPersistFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.isPersist ?? false;
	}

	public bool GetMuteFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.mute ?? false;
	}

	public bool GetBypassEffectsFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.bypassEffects ?? false;
	}

	public bool GetBypassListenerEffectsFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.bypassListenerEffects ?? false;
	}

	public bool GetBypassReverbZonesFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.bypassReverbZones ?? false;
	}

	public bool GetLoopFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.loop ?? false;
	}

	public int GetPriorityFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.priority ?? 0;
	}

	public float GetVolumeFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.volume ?? 0f;
	}

	public float GetPitchFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.pitch ?? 0f;
	}

	public float GetStereoPanFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.stereoPan ?? 0f;
	}

	public float GetSpatialBlendFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.spatialBlend ?? 0f;
	}

	public float GetReverbZoneMixFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.reverbZoneMix ?? 0f;
	}

	public float GetDopplerLevelFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.dopplerLevel ?? 0f;
	}

	public float GetSpreadFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.spread ?? 0f;
	}

	public int GetRolloffModeFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.rolloffMode ?? 0;
	}

	public float GetMinDistanceFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.minDistance ?? 0f;
	}

	public float GetMaxDistanceFromSoundConfigBy(int key)
	{
		return GetSoundConfigBy(key)?.maxDistance ?? 0f;
	}

	public Dictionary<string, ConfigData.Weapon> GetAllWeapon()
	{
		return m_Weapon;
	}

	public ConfigData.Weapon GetWeaponBy(string key)
	{
		if (m_Weapon == null || !m_Weapon.ContainsKey(key))
		{
			return null;
		}
		return m_Weapon[key];
	}

	public string GetAssetBundleNameFromWeaponBy(string key)
	{
		return GetWeaponBy(key)?.assetBundleName;
	}

	public string GetGameObjectNameFromWeaponBy(string key)
	{
		return GetWeaponBy(key)?.gameObjectName;
	}

	private void ReadConfigData()
	{
		if (!m_ReadFromFile)
		{
			StartCoroutine(ReadAsync());
			return;
		}
		new AccountPortraitParser().Parse("AccountPortrait.txt", out m_AccountPortrait);
		if (m_ReadAccountPortraitFinished != null)
		{
			m_ReadAccountPortraitFinished();
		}
		new AdditiveSceneParser().Parse("AdditiveScene.txt", out m_AdditiveScene);
		if (m_ReadAdditiveSceneFinished != null)
		{
			m_ReadAdditiveSceneFinished();
		}
		new AiDeathMatchDispositionConfigParser().Parse("AiDeathMatchDispositionConfig.txt", out m_AiDeathMatchDispositionConfig);
		if (m_ReadAiDeathMatchDispositionConfigFinished != null)
		{
			m_ReadAiDeathMatchDispositionConfigFinished();
		}
		new AiSceneAotLoadDataParser().Parse("AiSceneAotLoadData.txt", out m_AiSceneAotLoadData);
		if (m_ReadAiSceneAotLoadDataFinished != null)
		{
			m_ReadAiSceneAotLoadDataFinished();
		}
		new GameConfigParser().Parse("GameConfig.txt", out m_GameConfig);
		if (m_ReadGameConfigFinished != null)
		{
			m_ReadGameConfigFinished();
		}
		new LevelExperienceParser().Parse("LevelExperience.txt", out m_LevelExperience);
		if (m_ReadLevelExperienceFinished != null)
		{
			m_ReadLevelExperienceFinished();
		}
		new RoomListForDebugParser().Parse("RoomListForDebug.txt", out m_RoomListForDebug);
		if (m_ReadRoomListForDebugFinished != null)
		{
			m_ReadRoomListForDebugFinished();
		}
		new SelectableSceneParser().Parse("SelectableScene.txt", out m_SelectableScene);
		if (m_ReadSelectableSceneFinished != null)
		{
			m_ReadSelectableSceneFinished();
		}
		new SkinParser().Parse("Skin.txt", out m_Skin);
		if (m_ReadSkinFinished != null)
		{
			m_ReadSkinFinished();
		}
		new SkinParameterParser().Parse("SkinParameter.txt", out m_SkinParameter);
		if (m_ReadSkinParameterFinished != null)
		{
			m_ReadSkinParameterFinished();
		}
		new SoundConfigParser().Parse("SoundConfig.txt", out m_SoundConfig);
		if (m_ReadSoundConfigFinished != null)
		{
			m_ReadSoundConfigFinished();
		}
		new WeaponParser().Parse("Weapon.txt", out m_Weapon);
		if (m_ReadWeaponFinished != null)
		{
			m_ReadWeaponFinished();
		}
		isReadDone = true;
	}

	private IEnumerator ReadAsync()
	{
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "AccountPortrait", LoadAccountPortraitCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "AdditiveScene", LoadAdditiveSceneCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "AiDeathMatchDispositionConfig", LoadAiDeathMatchDispositionConfigCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "AiSceneAotLoadData", LoadAiSceneAotLoadDataCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "GameConfig", LoadGameConfigCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "LevelExperience", LoadLevelExperienceCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "RoomListForDebug", LoadRoomListForDebugCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "SelectableScene", LoadSelectableSceneCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "Skin", LoadSkinCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "SkinParameter", LoadSkinParameterCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "SoundConfig", LoadSoundConfigCallback);
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAssetAsync<TextAsset>("config data", "Weapon", LoadWeaponCallback);
		isReadDone = true;
	}

	private void LoadAccountPortraitCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new AccountPortraitParser().Deserialize(asset.bytes, out m_AccountPortrait);
			if (m_ReadAccountPortraitFinished != null)
			{
				m_ReadAccountPortraitFinished();
			}
		}
	}

	private void LoadAdditiveSceneCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new AdditiveSceneParser().Deserialize(asset.bytes, out m_AdditiveScene);
			if (m_ReadAdditiveSceneFinished != null)
			{
				m_ReadAdditiveSceneFinished();
			}
		}
	}

	private void LoadAiDeathMatchDispositionConfigCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new AiDeathMatchDispositionConfigParser().Deserialize(asset.bytes, out m_AiDeathMatchDispositionConfig);
			if (m_ReadAiDeathMatchDispositionConfigFinished != null)
			{
				m_ReadAiDeathMatchDispositionConfigFinished();
			}
		}
	}

	private void LoadAiSceneAotLoadDataCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new AiSceneAotLoadDataParser().Deserialize(asset.bytes, out m_AiSceneAotLoadData);
			if (m_ReadAiSceneAotLoadDataFinished != null)
			{
				m_ReadAiSceneAotLoadDataFinished();
			}
		}
	}

	private void LoadGameConfigCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new GameConfigParser().Deserialize(asset.bytes, out m_GameConfig);
			if (m_ReadGameConfigFinished != null)
			{
				m_ReadGameConfigFinished();
			}
		}
	}

	private void LoadLevelExperienceCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new LevelExperienceParser().Deserialize(asset.bytes, out m_LevelExperience);
			if (m_ReadLevelExperienceFinished != null)
			{
				m_ReadLevelExperienceFinished();
			}
		}
	}

	private void LoadRoomListForDebugCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new RoomListForDebugParser().Deserialize(asset.bytes, out m_RoomListForDebug);
			if (m_ReadRoomListForDebugFinished != null)
			{
				m_ReadRoomListForDebugFinished();
			}
		}
	}

	private void LoadSelectableSceneCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new SelectableSceneParser().Deserialize(asset.bytes, out m_SelectableScene);
			if (m_ReadSelectableSceneFinished != null)
			{
				m_ReadSelectableSceneFinished();
			}
		}
	}

	private void LoadSkinCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new SkinParser().Deserialize(asset.bytes, out m_Skin);
			if (m_ReadSkinFinished != null)
			{
				m_ReadSkinFinished();
			}
		}
	}

	private void LoadSkinParameterCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new SkinParameterParser().Deserialize(asset.bytes, out m_SkinParameter);
			if (m_ReadSkinParameterFinished != null)
			{
				m_ReadSkinParameterFinished();
			}
		}
	}

	private void LoadSoundConfigCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new SoundConfigParser().Deserialize(asset.bytes, out m_SoundConfig);
			if (m_ReadSoundConfigFinished != null)
			{
				m_ReadSoundConfigFinished();
			}
		}
	}

	private void LoadWeaponCallback(TextAsset asset)
	{
		if (!(asset == null))
		{
			new WeaponParser().Deserialize(asset.bytes, out m_Weapon);
			if (m_ReadWeaponFinished != null)
			{
				m_ReadWeaponFinished();
			}
		}
	}

	private void Start()
	{
		CompositeResolver.RegisterAndSetAsDefault(GeneratedResolver.Instance, BuiltinResolver.Instance, AttributeFormatterResolver.Instance, PrimitiveObjectResolver.Instance);
		try
		{
			if (HelperUtil.IsRedPillExist() && File.Exists(Application.streamingAssetsPath + "/AssetBundles/ReadConfigFromText"))
			{
				m_ReadFromFile = true;
			}
		}
		catch
		{
		}
		ReadConfigData();
	}

	public T LoadValueFromGameConfig<T>(string paramName, T defaultValue)
	{
		if (m_GameConfig != null && m_GameConfig.ContainsKey(paramName))
		{
			return (T)Convert.ChangeType(m_GameConfig[paramName].value, typeof(T), CultureInfo.InvariantCulture);
		}
		return defaultValue;
	}

	public bool IsKeyContained(string keyName)
	{
		return m_GameConfig != null && m_GameConfig.ContainsKey(keyName);
	}
}
