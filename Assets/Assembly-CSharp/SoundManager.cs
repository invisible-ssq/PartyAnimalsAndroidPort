using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using SystemConfig;
using AssetBundles;
using Character;
using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using Recreate.Scripts.Core.Managers;
using Ui;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SoundManager : SingletonMonoBehaviour<SoundManager>, LoadingScene.IShowLoadingSceneCallbacks, GameStateManager.IGamePhaseChangeCallBacks, CamTargetManager.ICamTargetChangeCallBacks
{
	public interface IStartGameSceneBGMCallbacks
	{
		void OnStartGameSceneBGM(bool start);
	}

	private bool m_IsDisabled = false;

	private float m_MasterVolume = 1f;

	private float m_MusicVolume = 1f;

	private float m_InterfaceVolume = 1f;

	private float m_CharacterVolume = 1f;

	private float m_SFXVolume = 1f;

	private float m_AmbienceVolume = 1f;

	private bool m_StartGameSceneBGM;

	private HashSet<IStartGameSceneBGMCallbacks> m_StartGameSceneBGMCallbackses = new HashSet<IStartGameSceneBGMCallbacks>();

	[Header("UI_SOUND")]
	public string clickId;

	public string hoverId;

	public string rightClickId;

	public List<string> uiBGMList = new List<string>();

	private EventInstance m_UiBackgroundMusicEvent;

	private PLAYBACK_STATE m_UiBackgroundMusicPlayState;

	[Header("BANK")]
	[BankRef]
	public string logoBank;

	[BankRef]
	public string character_Default_BankName;

	[BankRef]
	public string weaponBankName;

	[Header("CHARACTER_DEFAULT_SOUND")]
	public string characterDefaultDeadId;

	public string characterDefaultDropInId;

	public string characterDefaultSprayId;

	public string characterUnderWaterId;

	[Header("BUS")]
	public string masterBusPath = "Bus:/";

	public string musicBusPath = "Bus:/Music";

	public string interfaceBusPath = "Bus:/UI";

	public string characterBusPath = "Bus:/Character";

	public string sfxBusPath = "Bus:/SFX";

	public string ambienceBusPath = "Bus:/Environment";

	[Header("SNAPSHOT")]
	[EventRef]
	public string menuSnapshot;

	[EventRef]
	public string slowMotionSnapshot;

	[EventRef]
	public string inWaterSnapshot;

	[Header("BGM")]
	public string tutorialBGMId;

	public string ichibanBGMId;

	public string redOctoberBGMId;

	public string brokenArrowBGMId;

	public string lollipopFactoryBGMId;

	public string steamTrainRushBGMId;

	public string balloonRunnerBGMId;

	public string scoreboardBGMId;

	public string lobbyBGMId;

	[Header("DeathMatch and CaptureFlag")]
	public string countingDown_60;

	public string countingDownLessThanTen;

	[Header("Miscellaneous")]
	public float minInWaterDepth;

	public float maxInWaterDepth;

	public float fadeGroupGainTime = 1f;

	private EventInstance m_MenuSnapshot;

	private EventInstance m_SlowMotionSnapshot;

	private EventInstance m_InWaterSnapshot;

	private Bus m_MasterBus;

	private Bus m_MusicBus;

	private Bus m_InterfaceBus;

	private Bus m_CharacterBus;

	private Bus m_SfxBus;

	private Bus m_AmbienceBus;

	public const string kMasterVolumeKey = "MasterVolume";

	public const string kMusicVolumeKey = "MusicVolume";

	public const string kInterfaceVolumeKey = "InterfaceVolume";

	public const string kCharacterVolumeKey = "CharacterVolume";

	public const string kSFXVolumeKey = "SFXVolume";

	public const string kAmbienceVolumeKey = "AmbienceVolume";

	public const string kSoundSection = "Sound";

	public const string kInWaterDepth = "InWaterDepth";

	public const string kCharacterGroupGain = "CharacterGroupGain";

	public const string kEnvironmentGroupGain = "EnvironmentGroupGain";

	public const string kMusicInGameGroupGain = "MusicInGameGroupGain";

	public const string kSFXGroupGain = "SFXGroupGain";

	public const string kTutorialGroupGain = "TutorialGroupGain";

	private const string kInterfaceBusName = "Interface";

	private const string kCharacterBusName = "Character";

	private const string kSFXBusName = "SFX";

	private const string kAmbienceBusName = "Ambience";

	private const string kCountNum = "CountNum";

	public AudioMixerSnapshot normal;

	public AudioMixerSnapshot inGame;

	public AudioMixerSnapshot selectionCharacter;

	public AudioMixerSnapshot inGameMenu;

	public AudioMixerSnapshot underWater;

	public float transitionTimeNormal = 1f;

	public float transitionInGameMenu = 0.1f;

	private AudioMixerSnapshot m_CurrentSnapshot;

	private AudioMixerSnapshot m_PreSnapshot;

	private AudioMixer m_AudioMixer;

	private bool m_IsMute;

	private bool m_IsPlayingUiBGM;

	private bool m_HasAssets;

	private bool m_IsShowSlowMotion;

	private bool m_IsInWater;

	private float m_LastFrameTimeScale;

	private bool m_IgnoreHoverSound;

	private EventInstance m_UnderWaterInstance;

	private EventInstance m_CharacterSprayInstance;

	private EventInstance m_GameBGMInstance;

	private bool m_GameBGMCreate;

	private string m_CurrentGameBGMSoundId;

	private EventInstance m_ScoreboardBGMInstance;

	private bool m_ScoreboardBGMCreate;

	private EventInstance m_LobbyMusicInstance;

	public float hoverExtraIgnoreTime;

	public List<string> loadedGameSceneBankNames = new List<string>();

	private float m_CharacterGroupGain;

	private float m_EnvironmentGroupGain;

	private float m_MusicInGameGroupGain;

	private float m_SFXGroupGain;

	private float m_TutorialGroupGain;

	private bool m_IsGameStateManagerInit;

	private bool m_IsCamTargetManagerInit;

	public bool isDisabled
	{
		get
		{
			return m_IsDisabled;
		}
		set
		{
			m_IsDisabled = value;
		}
	}

	public float masterVolume
	{
		get
		{
			return m_MasterVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_MasterVolume, value))
			{
				m_MasterVolume = value;
				SetBusVolume(m_MasterBus, value);
			}
		}
	}

	public float musicVolume
	{
		get
		{
			return m_MusicVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_MusicVolume, value))
			{
				m_MusicVolume = value;
				SetBusVolume(m_MusicBus, value);
			}
		}
	}

	public float interfaceVolume
	{
		get
		{
			return m_InterfaceVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_InterfaceVolume, value))
			{
				m_InterfaceVolume = value;
				SetBusVolume(m_InterfaceBus, value);
			}
		}
	}

	public float characterVolume
	{
		get
		{
			return m_CharacterVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_CharacterVolume, value))
			{
				m_CharacterVolume = value;
				SetBusVolume(m_CharacterBus, value);
			}
		}
	}

	public float sFXVolume
	{
		get
		{
			return m_SFXVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_SFXVolume, value))
			{
				m_SFXVolume = value;
				SetBusVolume(m_SfxBus, value);
			}
		}
	}

	public float ambienceVolume
	{
		get
		{
			return m_AmbienceVolume;
		}
		set
		{
			if (!Mathf.Approximately(m_AmbienceVolume, value))
			{
				m_AmbienceVolume = value;
				SetBusVolume(m_AmbienceBus, value);
			}
		}
	}

	public bool startGameSceneBGM
	{
		get
		{
			return m_StartGameSceneBGM;
		}
		set
		{
			if (m_StartGameSceneBGM == value)
			{
				return;
			}
			m_StartGameSceneBGM = value;
			Debug.LogFormat("[SoundManager] startGameSceneBGM: {0}", m_StartGameSceneBGM);
			foreach (IStartGameSceneBGMCallbacks startGameSceneBGMCallbackse in m_StartGameSceneBGMCallbackses)
			{
				startGameSceneBGMCallbackse.OnStartGameSceneBGM(m_StartGameSceneBGM);
			}
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode)
			{
				CreateBGMSoundId(SceneManager.GetActiveScene());
				if (m_CurrentGameBGMSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
				{
					m_GameBGMCreate = CreateSoundInstance(m_CurrentGameBGMSoundId, out m_GameBGMInstance);
				}
				else
				{
					m_GameBGMCreate = false;
				}
				PlayGameBGM();
			}
		}
	}

	public bool isShowSlowMotion
	{
		get
		{
			return m_IsShowSlowMotion;
		}
		set
		{
			if (m_IsShowSlowMotion != value)
			{
				m_IsShowSlowMotion = value;
				if (m_IsShowSlowMotion)
				{
					m_SlowMotionSnapshot.start();
				}
				else
				{
					m_SlowMotionSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
				}
			}
		}
	}

	public bool ignoreHoverSound
	{
		get
		{
			return m_IgnoreHoverSound;
		}
		set
		{
			if (m_IgnoreHoverSound != value)
			{
				m_IgnoreHoverSound = value;
				Debug.LogFormat("[SoundManager] ignoreHoverSound: {0}", m_IgnoreHoverSound);
			}
		}
	}

	public string loadedGameSceneName { get; set; }

	public bool isMute
	{
		get
		{
			return m_IsMute;
		}
		set
		{
			if (m_IsMute != value)
			{
				m_IsMute = value;
				m_MasterBus.setMute(m_IsMute);
			}
		}
	}

	public float characterGroupGain
	{
		get
		{
			return m_CharacterGroupGain;
		}
		set
		{
			m_CharacterGroupGain = value;
			RuntimeManager.StudioSystem.setParameterByName("CharacterGroupGain", m_CharacterGroupGain);
		}
	}

	public float environmentGroupGain
	{
		get
		{
			return m_EnvironmentGroupGain;
		}
		set
		{
			m_EnvironmentGroupGain = value;
			RuntimeManager.StudioSystem.setParameterByName("EnvironmentGroupGain", m_EnvironmentGroupGain);
		}
	}

	public float musicInGameGroupGain
	{
		get
		{
			return m_MusicInGameGroupGain;
		}
		set
		{
			m_MusicInGameGroupGain = value;
			RuntimeManager.StudioSystem.setParameterByName("MusicInGameGroupGain", m_MusicInGameGroupGain);
		}
	}

	public float SFXGroupGain
	{
		get
		{
			return m_SFXGroupGain;
		}
		set
		{
			m_SFXGroupGain = value;
			RuntimeManager.StudioSystem.setParameterByName("SFXGroupGain", m_SFXGroupGain);
		}
	}

	public float tutorialGroupGain
	{
		get
		{
			return m_TutorialGroupGain;
		}
		set
		{
			m_TutorialGroupGain = value;
			RuntimeManager.StudioSystem.setParameterByName("TutorialGroupGain", m_TutorialGroupGain);
		}
	}

	public bool isGameStateManagerInit
	{
		get
		{
			return m_IsGameStateManagerInit;
		}
		set
		{
			if (m_IsGameStateManagerInit != value)
			{
				m_IsGameStateManagerInit = value;
				if (m_IsGameStateManagerInit)
				{
					SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
					Debug.Log("[SoundManager] GameStateManager AddPhaseChangeCallbacks");
				}
			}
		}
	}

	public bool isCamTargetManagerInit
	{
		get
		{
			return m_IsCamTargetManagerInit;
		}
		set
		{
			if (m_IsCamTargetManagerInit != value)
			{
				m_IsCamTargetManagerInit = value;
				if (m_IsCamTargetManagerInit)
				{
					SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager.AddCamCallbacks(this);
					Debug.Log("[SoundManager] CamTargetManager AddCamCallbacks");
				}
			}
		}
	}

	public void AddStartGameSceneBGMCallback(IStartGameSceneBGMCallbacks callbacks)
	{
		m_StartGameSceneBGMCallbackses.Add(callbacks);
	}

	public void RemoveStartGameSceneBGMCallback(IStartGameSceneBGMCallbacks callbacks)
	{
		m_StartGameSceneBGMCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		if (ServerHelper.IsHeadlessMode())
		{
			UnityEngine.Object.Destroy(this);
			return;
		}
		base.Awake();
		SceneManager.activeSceneChanged += ActiveSceneChanged;
	}

	private IEnumerator Start()
	{
		yield return new WaitUntil(() => AssetBundleManager.isInitialized);
		m_HasAssets = File.Exists(Path.Combine(Application.streamingAssetsPath, "Master.bank"));
		RuntimeManager.LoadBank("Master.bank", loadSamples: true);
		RuntimeManager.LoadBank("Master.strings.bank", loadSamples: true);
		RuntimeManager.LoadBank(logoBank, loadSamples: true);
		RuntimeManager.LoadBank("Ui", loadSamples: true);
		RuntimeManager.LoadBank("Weapon", loadSamples: true);
		InitVolumes();
		UiBGMValidate();
		m_MenuSnapshot = RuntimeManager.CreateInstance(menuSnapshot);
		m_SlowMotionSnapshot = RuntimeManager.CreateInstance(slowMotionSnapshot);
		m_InWaterSnapshot = RuntimeManager.CreateInstance(inWaterSnapshot);
		MuteGameSoundsGroup();
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.AddShowLoadingSceneCallback(this);
		}
	}

	public void UpdateLogic()
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			isMute = true;
			m_UiBackgroundMusicEvent.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
			m_UiBackgroundMusicEvent.release();
			m_IsPlayingUiBGM = false;
			UnityEngine.Object.Destroy(this);
			return;
		}
		isCamTargetManagerInit = SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager != null;
		if (SingletonMonoBehaviour<GameStateManager>.singleton == null)
		{
			isGameStateManagerInit = false;
			return;
		}
		isGameStateManagerInit = true;
		if (!(SingletonMonoBehaviour<CharacterListManager>.singleton == null))
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters || !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
			{
				startGameSceneBGM = false;
			}
			else
			{
				startGameSceneBGM = true;
			}
		}
	}

	private void FixedUpdate()
	{
		if (!isShowSlowMotion)
		{
			return;
		}
		if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isClient)
			{
				if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
				{
					float slowMotionSpeed = SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.slowMotionSpeed;
					float value = 1f - Mathf.Clamp01(slowMotionSpeed);
					m_SlowMotionSnapshot.setParameterByName("SlowMotionIntensity", value);
					if (slowMotionSpeed > 1f)
					{
						ShowSlowMotionSnapshot(show: false);
					}
				}
			}
			else if (SingletonMonoBehaviour<HeoSlowMotionManager>.singleton.isSlowMotion)
			{
				float timeScale = Time.timeScale;
				float value2 = 1f - Mathf.Clamp01(timeScale);
				m_SlowMotionSnapshot.setParameterByName("SlowMotionIntensity", value2);
				if (timeScale > 0.95f && timeScale < 1f && m_LastFrameTimeScale < timeScale)
				{
					ShowSlowMotionSnapshot(show: false);
				}
				m_LastFrameTimeScale = timeScale;
			}
		}
		else
		{
			ShowSlowMotionSnapshot(show: false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.RemoveShowLoadingSceneCallback(this);
		}
	}

	public void UpdateWaterDepth(float waterDepth)
	{
		if (m_IsInWater)
		{
			m_InWaterSnapshot.setParameterByName("InWaterDepth", Mathf.Clamp(waterDepth, minInWaterDepth, maxInWaterDepth));
		}
	}

	private float NormalizeWaterDepth(float val)
	{
		if (val <= minInWaterDepth)
		{
			return 0f;
		}
		if (val >= maxInWaterDepth)
		{
			return 1f;
		}
		return (val - minInWaterDepth) / (maxInWaterDepth - minInWaterDepth);
	}

	private void UiBGMValidate()
	{
		if (uiBGMList.Count == 0)
		{
			Debug.LogWarning("[SoundManager] do not have UiBGMList, check SoundManager");
		}
		for (int i = 0; i < uiBGMList.Count; i++)
		{
			string text = uiBGMList[i];
			if (text == "")
			{
				Debug.LogWarning("[SoundManager] UiBGMList has empty sound Id, check SoundManager");
			}
			if (!Guid.TryParse(text, out var _))
			{
				Debug.LogWarning("[SoundManager] UiBGMList has invalid sound Id, check SoundManager");
			}
		}
	}

	public void ShowMenuSnapshot(bool show)
	{
		bool flag = HelperUtil.IsGameScene(SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene);
		Debug.LogFormat("[SoundManager] ShowMenuSnapshot show: {0}, isGameScene: {1}", show, flag);
		if (flag)
		{
			if (show)
			{
				m_MenuSnapshot.start();
			}
			else
			{
				m_MenuSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			}
		}
	}

	public void ShowSlowMotionSnapshot(bool show)
	{
		Debug.LogFormat("[SoundManager] ShowSlowMotionSnapshot {0}", show);
		isShowSlowMotion = show;
	}

	public IEnumerator ShowSlowMotionSnapshotDelay(bool show, float delay)
	{
		yield return new WaitForSeconds(delay);
		ShowSlowMotionSnapshot(show);
	}

	public void ShowInWaterSnapshot(bool show)
	{
		Debug.LogFormat("[SoundManager] ShowInWaterSnapshot {0}", show);
		if (show)
		{
			m_InWaterSnapshot.start();
		}
		else
		{
			m_InWaterSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
		}
		m_IsInWater = show;
	}

	private void TransitionToSnapShot(AudioMixerSnapshot audioMixerSnapshot)
	{
		Debug.LogFormat("[SoundManager] TransitionToSnapShot: {0}", audioMixerSnapshot.name);
		m_PreSnapshot = m_CurrentSnapshot;
		m_CurrentSnapshot = audioMixerSnapshot;
		m_CurrentSnapshot.TransitionTo((m_CurrentSnapshot == inGameMenu) ? transitionInGameMenu : transitionTimeNormal);
	}

	public void TransitionToPreSnapShot()
	{
	}

	public void TransitionToSnapShotsNormal()
	{
	}

	public void TransitionToSnapShotsInGame()
	{
	}

	public void TransitionToSnapShotsSelectionCharacter()
	{
	}

	public void TransitionToSnapShotsInGameMenu()
	{
	}

	public void TransitionToSnapShotsUnderWater()
	{
	}

	private void InitVolumes()
	{
		m_MasterBus = RuntimeManager.GetBus(masterBusPath);
		m_MusicBus = RuntimeManager.GetBus(musicBusPath);
		m_InterfaceBus = RuntimeManager.GetBus(interfaceBusPath);
		m_CharacterBus = RuntimeManager.GetBus(characterBusPath);
		m_SfxBus = RuntimeManager.GetBus(sfxBusPath);
		m_AmbienceBus = RuntimeManager.GetBus(ambienceBusPath);
		masterVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "MasterVolume", 1f);
		musicVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "MusicVolume", 1f);
		interfaceVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "InterfaceVolume", 1f);
		characterVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "CharacterVolume", 1f);
		sFXVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "SFXVolume", 1f);
		ambienceVolume = global::SystemConfig.SystemConfig.GetFloat("Sound", "AmbienceVolume", 1f);
	}

	private void SetBusVolume(Bus busName, float volume)
	{
		busName.setVolume(volume);
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		switch (newScene.name)
		{
		case "HallScene":
		case "RoomScene":
			PlayBGM();
			UnloadBank(character_Default_BankName);
			UnloadBank(weaponBankName);
			break;
		default:
			StopBGM();
			if (newScene.name != "000_Tutorial")
			{
				MuteGameSoundsGroup();
			}
			LoadBank(character_Default_BankName);
			LoadBank(weaponBankName);
			break;
		case "Menu":
		case "NetworkDefaultScene":
		case "VoteScene":
			break;
		}
		CreateBGMSoundId(newScene);
	}

	private void CreateBGMSoundId(Scene newScene)
	{
		m_CurrentGameBGMSoundId = "";
		string text = newScene.name;
		if (HelperUtil.IsGameScene(newScene.name) || newScene.name == "000_Tutorial")
		{
			switch (text)
			{
			case "000_Tutorial":
				m_CurrentGameBGMSoundId = tutorialBGMId;
				break;
			case "Ichiban":
				m_CurrentGameBGMSoundId = ichibanBGMId;
				break;
			case "RedOctober":
				m_CurrentGameBGMSoundId = redOctoberBGMId;
				break;
			case "BrokenArrow":
				m_CurrentGameBGMSoundId = brokenArrowBGMId;
				break;
			case "101_LollipopFactory":
				m_CurrentGameBGMSoundId = lollipopFactoryBGMId;
				break;
			case "102_SteamTrainRush":
				m_CurrentGameBGMSoundId = steamTrainRushBGMId;
				break;
			case "104_BalloonRunner":
				m_CurrentGameBGMSoundId = balloonRunnerBGMId;
				break;
			}
		}
		Debug.LogFormat("[SoundManager] CreateBGMSoundId newSceneName: {0}, m_CurrentGameBGMSoundId: {1}", text, m_CurrentGameBGMSoundId);
	}

	public void IgnoreHoverSound(float ignoreTime = 0f)
	{
		StartCoroutine(IgnoreHoverSoundIEnumerator(ignoreTime));
	}

	private IEnumerator IgnoreHoverSoundIEnumerator(float ignoreTime = 0f)
	{
		ignoreHoverSound = true;
		yield return new WaitForSeconds(hoverExtraIgnoreTime + ignoreTime);
		ignoreHoverSound = false;
	}

	private void PlayBGM()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && !m_IsPlayingUiBGM)
		{
			System.Random random = new System.Random();
			if (uiBGMList.Count == 0)
			{
				Debug.LogWarning("[SoundManager] do not have UiBGMList, check SoundManager");
				return;
			}
			int index = random.Next(uiBGMList.Count);
			string input = uiBGMList[index];
			m_UiBackgroundMusicEvent = RuntimeManager.CreateInstance(Guid.Parse(input));
			m_UiBackgroundMusicEvent.start();
			m_IsPlayingUiBGM = true;
		}
	}

	private void StopBGM()
	{
		if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalTestMode && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_UiBackgroundMusicEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			m_UiBackgroundMusicEvent.release();
			m_IsPlayingUiBGM = false;
		}
	}

	public void PlayCustomEvent(EventInstance customEvent, Guid guid)
	{
		if (customEvent.hasHandle())
		{
			customEvent.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
		}
		customEvent = RuntimeManager.CreateInstance(guid);
		customEvent.start();
		customEvent.release();
	}

	public void PlayHoverEvent(EventInstance customEvent)
	{
		customEvent.start();
	}

	public void StopHoverEvent(EventInstance customEvent)
	{
		customEvent.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
	}

	public bool CreateSoundInstance(string soundId, out EventInstance soundEventInstance)
	{
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			soundEventInstance = default(EventInstance);
			return false;
		}
		if (soundId == "")
		{
			soundEventInstance = default(EventInstance);
			return false;
		}
		if (!Guid.TryParse(soundId, out var result))
		{
			Debug.LogWarningFormat("[SoundManager] name: {0} has invalid sound event guid: {1}", base.gameObject.name, soundId);
			soundEventInstance = default(EventInstance);
			return false;
		}
		soundEventInstance = RuntimeManager.CreateInstance(result);
		return true;
	}

	public void Play3DSoundControlled(EventInstance eventInstance, Transform trans, Rigidbody body, Dictionary<PARAMETER_ID, float> paramIdDic = null, Dictionary<string, float> paramNameDic = null)
	{
		eventInstance.start();
		RuntimeManager.AttachInstanceToGameObject(eventInstance, trans, body);
		if (paramIdDic != null && paramIdDic.Count > 0)
		{
			foreach (KeyValuePair<PARAMETER_ID, float> item in paramIdDic)
			{
				eventInstance.setParameterByID(item.Key, item.Value);
			}
		}
		if (paramNameDic == null || paramNameDic.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item2 in paramNameDic)
		{
			eventInstance.setParameterByName(item2.Key, item2.Value);
		}
	}

	public void Play3DSoundControlled(EventInstance eventInstance, Transform trans, Rigidbody body, string paramName, float paramValue)
	{
		eventInstance.start();
		RuntimeManager.AttachInstanceToGameObject(eventInstance, trans, body);
		eventInstance.setParameterByName(paramName, paramValue);
	}

	public void Update3DSoundControlled(EventInstance eventInstance, Dictionary<PARAMETER_ID, float> paramIdDic = null, Dictionary<string, float> paramNameDic = null)
	{
		if (paramIdDic != null && paramIdDic.Count > 0)
		{
			foreach (KeyValuePair<PARAMETER_ID, float> item in paramIdDic)
			{
				eventInstance.setParameterByID(item.Key, item.Value);
			}
		}
		if (paramNameDic == null || paramNameDic.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item2 in paramNameDic)
		{
			eventInstance.setParameterByName(item2.Key, item2.Value);
		}
	}

	public void Update3DSoundControlled(EventInstance eventInstance, string paramName, float paramValue)
	{
		eventInstance.setParameterByName(paramName, paramValue);
	}

	public void Stop3DSoundControlled(EventInstance eventInstance, bool release)
	{
		if (eventInstance.isValid())
		{
			eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			if (release)
			{
				eventInstance.release();
			}
		}
	}

	public void Play3DSoundOneShot(string soundId, Transform trans, Rigidbody body, Dictionary<PARAMETER_ID, float> paramIdDic = null, Dictionary<string, float> paramNameDic = null)
	{
		if (soundId == "")
		{
			return;
		}
		if (!Guid.TryParse(soundId, out var result))
		{
			Debug.LogWarningFormat("[SoundManager] name: {0} has invalid sound event guid: {1}", base.gameObject.name, soundId);
			return;
		}
		EventInstance instance = RuntimeManager.CreateInstance(result);
		instance.start();
		RuntimeManager.AttachInstanceToGameObject(instance, trans, body);
		if (paramIdDic != null && paramIdDic.Count > 0)
		{
			foreach (KeyValuePair<PARAMETER_ID, float> item in paramIdDic)
			{
				instance.setParameterByID(item.Key, item.Value);
			}
		}
		if (paramNameDic != null && paramNameDic.Count > 0)
		{
			foreach (KeyValuePair<string, float> item2 in paramNameDic)
			{
				instance.setParameterByName(item2.Key, item2.Value);
			}
		}
		instance.release();
	}

	public void Play3DSoundOneShot(string soundId, Transform trans, string paramName = "", float paramValue = 0f)
	{
		Play3DSoundOneShot(soundId, trans.position, paramName, paramValue);
	}

	public void Play3DSoundOneShot(string soundId, Vector3 pos, string paramName = "", float paramValue = 0f)
	{
		if (soundId == "")
		{
			return;
		}
		if (!Guid.TryParse(soundId, out var result))
		{
			Debug.LogWarningFormat("[SoundManager] name: {0} has invalid sound event guid: {1}", base.gameObject.name, soundId);
			return;
		}
		EventInstance eventInstance = RuntimeManager.CreateInstance(result);
		eventInstance.start();
		eventInstance.set3DAttributes(pos.To3DAttributes());
		if (paramName != "")
		{
			eventInstance.setParameterByName(paramName, paramValue);
		}
		eventInstance.release();
	}

	public void Play3DSoundOneShotFollow(string soundId, Transform trans, Rigidbody body, string paramName = "", float paramValue = 0f)
	{
		if (soundId == "")
		{
			return;
		}
		if (!Guid.TryParse(soundId, out var result))
		{
			Debug.LogWarningFormat("[MissileSystem] name: {0} has invalid sound event guid: {1}", base.gameObject.name, soundId);
			return;
		}
		EventInstance instance = RuntimeManager.CreateInstance(result);
		instance.start();
		RuntimeManager.AttachInstanceToGameObject(instance, trans, body);
		if (paramName != "")
		{
			instance.setParameterByName(paramName, paramValue);
		}
		instance.release();
	}

	public void Play2DSoundControlled(EventInstance eventInstance, string paramName = "", float paramValue = 0f)
	{
		eventInstance.start();
		if (!string.IsNullOrEmpty(paramName))
		{
			eventInstance.setParameterByName(paramName, paramValue);
		}
	}

	public void Update2DSoundControlled(EventInstance eventInstance, string paramName, float paramValue)
	{
		eventInstance.setParameterByName(paramName, paramValue);
	}

	public void Stop2DSoundControlled(EventInstance eventInstance, bool release)
	{
		if (eventInstance.isValid())
		{
			eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
			if (release)
			{
				eventInstance.release();
			}
		}
	}

	public void StopEverything()
	{
		m_MusicBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
		m_InterfaceBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
		m_CharacterBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
		m_SfxBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
		m_AmbienceBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
		m_MasterBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
	}

	public void LoadBank(string customBankName)
	{
		Debug.LogFormat("[SoundManager] LoadBank customBankName: {0}", customBankName);
		RuntimeManager.LoadBank(customBankName, loadSamples: true);
	}

	public void UnloadBank(string customBankName)
	{
		if (customBankName != "")
		{
			Debug.LogFormat("[SoundManager] UnloadBank customBankName: {0}", customBankName);
			RuntimeManager.UnloadBank(customBankName);
		}
	}

	public void UnloadGameBank()
	{
		Debug.LogFormat("[SoundManager] UnloadGameBank loadedGameSceneName: {0}", loadedGameSceneName);
		for (int i = 0; i < loadedGameSceneBankNames.Count; i++)
		{
			string text = loadedGameSceneBankNames[i];
			RuntimeManager.UnloadBank(text);
			Debug.LogFormat("[SoundManager] UnloadGameBank loadedGameSceneBankName: {0}", text);
		}
		loadedGameSceneName = string.Empty;
		loadedGameSceneBankNames.Clear();
	}

	public void PlayLogoSound(Guid guid)
	{
		Play2DSoundOneShot(guid);
	}

	public void Play2DSoundOneShot(string soundId, string paramName = "", float paramValue = 0f)
	{
		if (!Guid.TryParse(soundId, out var result))
		{
			Debug.LogWarningFormat("[SoundManager] name: {0} has invalid sound event guid: {1}", base.gameObject.name, soundId);
		}
		else
		{
			Play2DSoundOneShot(result, paramName, paramValue);
		}
	}

	public void Play2DSoundOneShot(Guid id, string paramName = "", float paramValue = 0f)
	{
		EventInstance eventInstance = RuntimeManager.CreateInstance(id);
		eventInstance.start();
		if (paramName != "")
		{
			eventInstance.setParameterByName("CountNum", paramValue);
		}
		eventInstance.release();
	}

	public void PlayCharacterDropInOcean(Transform characterTransform)
	{
		Debug.LogFormat("[SoundManager] PlayCharacterDropInOcean: {0}", Time.frameCount);
		if (CreateSoundInstance(characterDefaultDropInId, out var soundEventInstance))
		{
			soundEventInstance.set3DAttributes(characterTransform.To3DAttributes());
			soundEventInstance.start();
			soundEventInstance.release();
		}
	}

	public void PlayCharacterSpray(Transform characterTransform)
	{
		Debug.LogFormat("[SoundManager] PlayCharacterSpray: {0}", Time.frameCount);
		if (CreateSoundInstance(characterDefaultSprayId, out m_CharacterSprayInstance))
		{
			m_CharacterSprayInstance.set3DAttributes(characterTransform.To3DAttributes());
			m_CharacterSprayInstance.start();
			m_CharacterSprayInstance.release();
		}
	}

	public bool IsPlayingCharacterSpray()
	{
		return m_CharacterSprayInstance.isValid();
	}

	public void PlayUnderWaterSound(float depth)
	{
		Debug.LogFormat("[SoundManager] PlayUnderWaterSound: {0}", Time.frameCount);
		if (CreateSoundInstance(characterUnderWaterId, out m_UnderWaterInstance))
		{
			Play2DSoundControlled(m_UnderWaterInstance, "InWaterDepth", depth);
		}
	}

	public void UpdateUnderWaterSound(float depth)
	{
		Update2DSoundControlled(m_UnderWaterInstance, "InWaterDepth", Mathf.Clamp(depth, minInWaterDepth, maxInWaterDepth));
	}

	public void StopUnderWaterSound()
	{
		Stop2DSoundControlled(m_UnderWaterInstance, release: true);
	}

	public void MuteGameSoundsGroup()
	{
		Debug.Log("[SoundManager] MuteGameSoundsGroup");
		characterGroupGain = 0f;
		environmentGroupGain = 0f;
		musicInGameGroupGain = 0f;
		SFXGroupGain = 0f;
		tutorialGroupGain = 0f;
	}

	public void EnableGameSoundsGroup()
	{
		Debug.Log("[SoundManager] EnableGameSoundsGroup");
		characterGroupGain = 1f;
		environmentGroupGain = 1f;
		musicInGameGroupGain = 1f;
		SFXGroupGain = 1f;
		tutorialGroupGain = 1f;
	}

	public void FadeCharacterAndSFXGroupsGain(float fadeTime, float desValue)
	{
		Debug.LogFormat("[SoundManager] FadeCharacterAndSFXGroupsGain fadeTime: {0}, desValue: {1}", fadeTime, desValue);
		DOTween.To(() => characterGroupGain, delegate(float x)
		{
			characterGroupGain = x;
		}, desValue, fadeTime);
		DOTween.To(() => SFXGroupGain, delegate(float x)
		{
			SFXGroupGain = x;
		}, desValue, fadeTime);
	}

	public void FadeGroupGainDuringLoading(float desValue)
	{
		Debug.Log("[SoundManager] FadeGroupGainDuringLoading");
		DOTween.To(() => characterGroupGain, delegate(float x)
		{
			characterGroupGain = x;
		}, desValue, fadeGroupGainTime);
		DOTween.To(() => SFXGroupGain, delegate(float x)
		{
			SFXGroupGain = x;
		}, desValue, fadeGroupGainTime);
		DOTween.To(() => environmentGroupGain, delegate(float x)
		{
			environmentGroupGain = x;
		}, desValue, fadeGroupGainTime);
		DOTween.To(() => tutorialGroupGain, delegate(float x)
		{
			tutorialGroupGain = x;
		}, desValue, fadeGroupGainTime);
	}

	public void FadeInGameSoundsGroup(float fadeTime)
	{
		Debug.Log("[SoundManager] FadeInGameSoundsGroup");
		DOTween.To(() => characterGroupGain, delegate(float x)
		{
			characterGroupGain = x;
		}, 1f, fadeTime);
		DOTween.To(() => environmentGroupGain, delegate(float x)
		{
			environmentGroupGain = x;
		}, 1f, fadeTime);
		DOTween.To(() => musicInGameGroupGain, delegate(float x)
		{
			musicInGameGroupGain = x;
		}, 1f, fadeTime);
		DOTween.To(() => SFXGroupGain, delegate(float x)
		{
			SFXGroupGain = x;
		}, 1f, fadeTime);
		DOTween.To(() => tutorialGroupGain, delegate(float x)
		{
			tutorialGroupGain = x;
		}, 1f, fadeTime);
		PlayGameBGM();
	}

	public void PlayGameBGM()
	{
		StartCoroutine(PlayGameBGMDelay());
	}

	private IEnumerator PlayGameBGMDelay()
	{
		float timer = Time.realtimeSinceStartup;
		while (!m_GameBGMCreate && Time.realtimeSinceStartup - timer < 5f)
		{
			yield return null;
		}
		Debug.LogFormat("[SoundManager] PlayGameBGMDelay BGMCreate: {0}", m_GameBGMCreate);
		if (m_GameBGMCreate)
		{
			Play2DSoundControlled(m_GameBGMInstance);
		}
	}

	public void StopGameBGM()
	{
		Debug.LogFormat("[SoundManager] StopGameBGM BGMCreate: {0}", m_GameBGMCreate);
		if (m_GameBGMCreate)
		{
			m_GameBGMCreate = false;
			Stop2DSoundControlled(m_GameBGMInstance, release: true);
		}
	}

	public void PlayScoreboardBGM()
	{
		if (scoreboardBGMId == "" || SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_ScoreboardBGMCreate = false;
			return;
		}
		m_ScoreboardBGMCreate = CreateSoundInstance(scoreboardBGMId, out m_ScoreboardBGMInstance);
		if (m_ScoreboardBGMCreate)
		{
			Play2DSoundControlled(m_ScoreboardBGMInstance);
		}
		Debug.LogFormat("[SoundManager] PlayScoreboardBGM m_ScoreboardBGMCreate: {0}", m_ScoreboardBGMCreate);
	}

	public void StopScoreboardBGM()
	{
		Debug.LogFormat("[SoundManager] StopScoreboardBGM m_ScoreboardBGMCreate: {0}", m_ScoreboardBGMCreate);
		if (m_ScoreboardBGMCreate)
		{
			m_ScoreboardBGMCreate = false;
			Stop2DSoundControlled(m_ScoreboardBGMInstance, release: true);
		}
	}

	public void PlayCountingDown60()
	{
		if (!(countingDown_60 == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Play2DSoundOneShot(countingDown_60);
		}
	}

	public void PlayCountingDownLessThanTen(int countingDownNum)
	{
		if (!(countingDownLessThanTen == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			Play2DSoundOneShot(countingDownLessThanTen, "CountNum", countingDownNum);
		}
	}

	public void PlayLobbyMusic()
	{
		if (m_LobbyMusicInstance.isValid())
		{
			StopLobbyMusic();
		}
		if (CreateSoundInstance(lobbyBGMId, out m_LobbyMusicInstance))
		{
			Play2DSoundControlled(m_LobbyMusicInstance);
		}
	}

	public void StopLobbyMusic()
	{
		if (m_LobbyMusicInstance.isValid())
		{
			Stop2DSoundControlled(m_LobbyMusicInstance, release: true);
		}
	}

	void LoadingScene.IShowLoadingSceneCallbacks.OnShowLoadingScene()
	{
		Debug.Log("[SoundManager] OnShowLoadingScene");
		FadeGroupGainDuringLoading(0f);
		StopScoreboardBGM();
		StopGameBGM();
	}

	void LoadingScene.IShowLoadingSceneCallbacks.OnSlideOutEnd()
	{
		if (m_CurrentGameBGMSoundId != "" && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			m_GameBGMCreate = CreateSoundInstance(m_CurrentGameBGMSoundId, out m_GameBGMInstance);
		}
		else
		{
			m_GameBGMCreate = false;
		}
		Debug.LogFormat("[SoundManager] OnSlideOutEnd m_CurrentBGMSoundId: {0}", m_CurrentGameBGMSoundId);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentActiveScene == "000_Tutorial")
		{
			FadeInGameSoundsGroup(0.5f);
		}
		if ((bool)SingletonMonoBehaviour<MainCanvas>.singleton && (bool)SingletonMonoBehaviour<MainCanvas>.singleton.startUpTopGo && (bool)SingletonMonoBehaviour<BaseGameController>.singleton && (bool)SingletonMonoBehaviour<BaseGameController>.singleton.lobbySceneReferences)
		{
			PlayLobbyMusic();
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
		Debug.LogFormat("[SoundManager] RoundStateChangeCallBack: {0}", roundState);
		if (roundState == GameStateManager.RoundState.Ending)
		{
			ShowSlowMotionSnapshot(show: false);
		}
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnIsObservingChange(bool isObserving)
	{
		Debug.LogFormat("[SoundManager] OnIsObservingChange isObserving: {0}", isObserving);
		if (isObserving)
		{
			ShowSlowMotionSnapshot(show: false);
		}
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnObserveTargetChange(MainController newTarget)
	{
	}
}
