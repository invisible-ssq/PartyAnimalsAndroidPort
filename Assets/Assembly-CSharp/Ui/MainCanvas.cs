using System.Collections;
using System.Collections.Generic;
using SystemConfig;
using Character;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class MainCanvas : SingletonMonoBehaviour<MainCanvas>, GameStateManager.IGamePhaseChangeCallBacks, IEventHandler<ClientEventId>, CustomRewiredInputModule.IPostInputProcessCallbacks, GameControllerUtility.ITeamSizeBalancedCallbacks, CharacterListManager.IIsAllControlledCharactersInGameChangedCallbacks
{
	public float showReadyGoTime = 1.5f;

	public float showDisplayTime = 2f;

	public float characterUiRootOriPosY = 500f;

	public float characterUiRootMoveDuration = 0.5f;

	public AnimationCurve characterUiRootMoveCurve;

	public float characterUiRootFadeInDuration = 0.5f;

	private bool m_StartupUiCreated = false;

	private bool m_StartupShouldBeDestroyed = false;

	private StartupUi m_StartupUi;

	private GameObject m_ScoreBoardGo;

	private GameObject m_ObserverDisplay;

	private GameObject m_ReplaySpeedDisplay;

	private bool m_ScoreBoardCreated;

	private Canvas m_Canvas;

	private GameStateManager.GameState m_LastGameState = GameStateManager.GameState.Unknown;

	private NextRound m_NextRound;

	private bool m_ForceShowCharacterList = false;

	private CharacterList m_CharacterList;

	private CharacterListBackground m_CharacterListBackground;

	private bool m_ForceShowDisplayTime = false;

	private DisplayTime m_DisplayTime;

	private AfkWarning m_AfkWarning;

	private FullScreenBlack m_FullScreenBlack;

	private bool m_ShowRoundBaseEndUi = false;

	private float m_ShowRoundBaseTime = 0f;

	private float m_ShowRoundBaseLastTime = 0f;

	private bool m_CharacterListShowing = false;

	private bool m_CreateCharacterListWhenOngoing = false;

	private bool m_IsCameraStartedTransition = false;

	private float m_CameraTransitionTime = 0f;

	private float m_CameraTransitionTimeInLastFrame = 0f;

	private float m_GameTimeRemain = 0f;

	private float m_GameTimeRemainInLastFrame;

	private bool m_ShowReadyGoAnimation = false;

	private CanvasGroup m_CharacterUiRootCanvasGroup;

	private RectTransform m_CharacterUiRootRectTransform;

	private float m_CharacterUiRootTime = 0f;

	private bool m_StartupTopCreated;

	private bool m_StartupTopShouldBeDestroyed;

	private ControllerButton m_PauseButton = new ControllerButton("Pause");

	public CharacterUiRoot characterUiRoot { get; private set; }

	public Camera uiCamera { get; private set; }

	private RectTransform m_CharacterUiRootGroupRectTransform { get; set; }

	public RectTransform inGameUiRootRectTransform { get; private set; }

	public bool showCharacterList { get; private set; }

	private bool startupTopCreated
	{
		get
		{
			return m_StartupTopCreated;
		}
		set
		{
			if (m_StartupTopCreated != value)
			{
				m_StartupTopCreated = value;
				Debug.Log($"[MainCanvas] startupTopCreated:{m_StartupTopCreated}");
			}
		}
	}

	public bool startupTopShouldBeDestroyed
	{
		get
		{
			return m_StartupTopShouldBeDestroyed;
		}
		set
		{
			if (m_StartupTopShouldBeDestroyed != value)
			{
				m_StartupTopShouldBeDestroyed = value;
				Debug.Log($"[MainCanvas] startupTopShouldBeDestroyed:{m_StartupTopShouldBeDestroyed}");
			}
		}
	}

	public GameObject startUpTopGo { get; private set; }

	public CanvasScaler canvasScaler { get; private set; }

	protected override void Awake()
	{
		base.Awake();
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton != null && SingletonMonoBehaviour<StaticGameInfo>.singleton.isSupportReplay)
		{
			base.gameObject.AddComponent<MainCanvasReplayHelper>();
		}
		GameObject gameObject = new GameObject("CharacterReadyToPlayUi");
		gameObject.AddComponent<CharacterReadyToPlayUi>();
		gameObject = SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObject("ui", "UiCamera", "UiCamera");
		uiCamera = gameObject.GetComponent<Camera>();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.currentBlurCamera = uiCamera;
		m_CharacterUiRootGroupRectTransform = CreateFullScreenUi("CharacterUiRootGroup");
		inGameUiRootRectTransform = CreateFullScreenUi("InGameUiRoot");
		m_Canvas = GetComponent<Canvas>();
		m_Canvas.renderMode = RenderMode.ScreenSpaceCamera;
		m_Canvas.worldCamera = uiCamera;
		canvasScaler = GetComponent<CanvasScaler>();
		Debug.LogFormat("[MainCanvas] Awake");
	}

	private void Start()
	{
		SingletonMonoBehaviour<CharacterListManager>.singleton.AddIsAllControlledCharactersInGameChangedCallback(this);
		SingletonMonoBehaviour<GameStateManager>.singleton.AddPhaseChangeCallbacks(this);
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
		CreateCharacterUiRoots(SingletonMonoBehaviour<CameraManager>.singleton.allCameras);
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddTeamSizeBalancedCallback(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.AfkWarningInGameBegin, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.RegisterEvent(ClientEventId.AfkWarningInGameEnd, this);
		SingletonMonoBehaviour<FullScreenTransition>.singleton.isLobbyTransitionComplete = false;
	}

	private void Update()
	{
		if (startupTopShouldBeDestroyed)
		{
			if (startUpTopGo != null)
			{
				Debug.Log("[MainCanvas] startUpTopGo Destroy");
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(startUpTopGo);
				startUpTopGo = null;
			}
		}
		else if (!startupTopCreated)
		{
			bool flag = false;
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
			{
				if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap)
				{
					flag = true;
				}
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton.selfSkinSource == AccountInfoInGame.SkinSourceType.NewSkin)
			{
				flag = true;
			}
			if (flag)
			{
				startupTopCreated = true;
				CreateUiItemTask createUiItemTask = new CreateUiItemTask
				{
					assetBundleName = "ui",
					assetName = "StartUpTop",
					parentTransform = base.transform
				};
				startUpTopGo = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			}
		}
		if (m_StartupShouldBeDestroyed)
		{
			if (m_StartupUi != null)
			{
				Debug.LogFormat("[MainCanvas] DestroyStartupUi");
				Object.Destroy(m_StartupUi.gameObject);
				m_StartupUi = null;
			}
		}
		else if (SingletonMonoBehaviour<CharacterListManager>.singleton.selfSkinSource == AccountInfoInGame.SkinSourceType.NewSkin && !m_StartupUiCreated)
		{
			m_StartupUiCreated = true;
			StartCoroutine(LoadStartupUi());
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame() && characterUiRoot != null)
		{
			m_CharacterUiRootTime += Time.unscaledDeltaTime;
			if (m_CharacterUiRootTime <= characterUiRootMoveDuration)
			{
				float time = m_CharacterUiRootTime / characterUiRootMoveDuration;
				float t = characterUiRootMoveCurve.Evaluate(time);
				float y = Mathf.Lerp(characterUiRootOriPosY, 0f, t);
				m_CharacterUiRootRectTransform.anchoredPosition = new Vector2(0f, y);
			}
			else
			{
				m_CharacterUiRootRectTransform.anchoredPosition = Vector2.zero;
			}
			if (m_CharacterUiRootTime <= characterUiRootFadeInDuration)
			{
				float alpha = m_CharacterUiRootTime / characterUiRootFadeInDuration;
				m_CharacterUiRootCanvasGroup.alpha = alpha;
			}
			else
			{
				m_CharacterUiRootCanvasGroup.alpha = 1f;
			}
		}
		if (m_IsCameraStartedTransition && m_ShowReadyGoAnimation)
		{
			m_CameraTransitionTime += Time.unscaledDeltaTime;
			if (m_CameraTransitionTimeInLastFrame < showReadyGoTime && m_CameraTransitionTime >= showReadyGoTime && SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				bool flag2 = SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode;
				if (!flag2)
				{
					flag2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0 && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0] != null && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0].isInMainLobby;
				}
				if (flag2)
				{
					CreateUiItemTask createUiItemTask2 = new CreateUiItemTask
					{
						assetBundleName = "ui",
						assetName = "ReadyGo",
						parentTransform = inGameUiRootRectTransform
					};
					AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask2);
				}
			}
			if (m_CameraTransitionTimeInLastFrame < showDisplayTime && m_CameraTransitionTime >= showDisplayTime && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType != GlobalVariables.GameModeType.RoundBaseSolo && SingletonMonoBehaviour<CharacterListManager>.singleton != null)
			{
				bool flag3 = SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode;
				if (!flag3)
				{
					flag3 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0 && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0] != null && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0].isInMainLobby;
				}
				if (flag3)
				{
					if (m_DisplayTime == null)
					{
						CreateDisplayTime();
					}
					m_DisplayTime.FadeIn(2);
				}
			}
			m_CameraTransitionTimeInLastFrame = m_CameraTransitionTime;
		}
		if (SingletonMonoBehaviour<BaseGameController>.singleton == null)
		{
			return;
		}
		if (m_CharacterUiRootGroupRectTransform != null)
		{
			m_CharacterUiRootGroupRectTransform.gameObject.SetActive(showCharacterList || AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState <= GameStateManager.GameState.WinnerGenerated)
		{
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
			{
				m_GameTimeRemain = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType != GlobalVariables.GameModeType.RoundBaseSolo)
				{
					m_ForceShowDisplayTime = m_GameTimeRemain <= 10f;
					if (m_GameTimeRemainInLastFrame > 62f && m_GameTimeRemain <= 62f && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.PlayCountingDown60();
					}
					if (m_GameTimeRemainInLastFrame > 60f && m_GameTimeRemain <= 60f)
					{
						if (m_DisplayTime == null)
						{
							CreateDisplayTime();
						}
						m_DisplayTime.FadeIn(2);
					}
					if (m_GameTimeRemainInLastFrame > 11f && m_GameTimeRemain <= 11f && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
					{
						SingletonMonoBehaviour<SoundManager>.singleton.PlayCountingDownLessThanTen(10);
					}
					if (m_GameTimeRemainInLastFrame > 10f && m_GameTimeRemain <= 10f)
					{
						if (m_DisplayTime == null)
						{
							CreateDisplayTime();
						}
						m_DisplayTime.FadeIn(3);
					}
				}
				m_GameTimeRemainInLastFrame = m_GameTimeRemain;
				if (SingletonMonoBehaviour<GamepadManager>.singleton.GetDefaultButtonDown(75))
				{
					CreateCharacterList();
					m_CharacterList.SlideIn();
					m_CharacterListBackground.SlideIn();
					if (!m_ForceShowDisplayTime)
					{
						if (m_DisplayTime == null)
						{
							CreateDisplayTime();
						}
						m_DisplayTime.FadeIn(1);
					}
					showCharacterList = true;
				}
				if (!SingletonMonoBehaviour<GamepadManager>.singleton.GetDefaultButton(75))
				{
					if (m_CharacterList != null && !m_ForceShowCharacterList)
					{
						m_CharacterList.SlideOut(isEase: true);
						m_CharacterListBackground.SlideOut();
					}
					if (m_DisplayTime != null && !m_ForceShowDisplayTime && !m_DisplayTime.isAutoFadeOut)
					{
						m_DisplayTime.FadeOut();
					}
					showCharacterList = false;
				}
			}
		}
		else if (m_CharacterList != null)
		{
			m_CharacterList.SlideOut(isEase: true);
			m_CharacterListBackground.SlideOut();
		}
		if (m_LastGameState != SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState)
		{
			if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ending)
			{
				SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowFinishUi());
			}
			m_LastGameState = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState;
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState >= GameStateManager.GameState.TeleportCharacters && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame() && (SingletonMonoBehaviour<FullScreenTransition>.singleton.isLobbyTransitionComplete || SingletonMonoBehaviour<FullScreenTransition>.singleton.isSkipLobbyTransition))
		{
			DestroyLobbyUi();
			Transform lobbyTransitionTransform = SingletonMonoBehaviour<FullScreenTransition>.singleton.GetLobbyTransitionTransform();
			if (lobbyTransitionTransform != null)
			{
				Debug.Log("[MainCanvas] LobbyTransition Destroy");
				Object.Destroy(lobbyTransitionTransform.gameObject);
			}
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != GameStateManager.GameState.Ongoing)
		{
			return;
		}
		if (m_CreateCharacterListWhenOngoing)
		{
			m_CreateCharacterListWhenOngoing = false;
			m_ForceShowCharacterList = true;
			if (m_FullScreenBlack == null)
			{
				CreateUiItemTask createUiItemTask3 = new CreateUiItemTask
				{
					assetBundleName = "ui",
					assetName = "FullScreenBlack"
				};
				GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask3);
				m_FullScreenBlack = gameObject.GetComponent<FullScreenBlack>();
				m_FullScreenBlack.image.color = new Color(0f, 0f, 0f, 0f);
			}
			if (m_CharacterList != null)
			{
				int siblingIndex = m_CharacterList.transform.GetSiblingIndex();
				m_FullScreenBlack.transform.SetSiblingIndex(siblingIndex);
				m_CharacterListShowing = true;
			}
			else
			{
				CreateCharacterList();
				m_CharacterListShowing = false;
			}
		}
		if (!m_ShowRoundBaseEndUi)
		{
			return;
		}
		m_ShowRoundBaseTime += Time.unscaledDeltaTime;
		float num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.characterListHideTime;
		if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundHideTime;
		}
		if (m_ShowRoundBaseTime >= num + SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundFadeOutDuration)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_FullScreenBlack.gameObject);
			m_ShowRoundBaseEndUi = false;
		}
		else if (m_ShowRoundBaseTime >= num)
		{
			float t2 = (m_ShowRoundBaseTime - num) / SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundFadeOutDuration;
			Color color = m_FullScreenBlack.image.color;
			color.a = Mathf.Lerp(0.23529412f, 0f, t2);
			m_FullScreenBlack.image.color = color;
		}
		else if (m_ShowRoundBaseTime >= SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundShowTime)
		{
			float t3 = (m_ShowRoundBaseTime - SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundShowTime) / SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundFadeInDuration;
			Color color2 = m_FullScreenBlack.image.color;
			color2.a = Mathf.Lerp(0f, 0.23529412f, t3);
			m_FullScreenBlack.image.color = color2;
		}
		if (m_ShowRoundBaseLastTime < SingletonMonoBehaviour<UiAnimationConfig>.singleton.characterListShowTime && m_ShowRoundBaseTime >= SingletonMonoBehaviour<UiAnimationConfig>.singleton.characterListShowTime)
		{
			if (!m_CharacterListShowing)
			{
				m_CharacterList.SlideIn();
				m_CharacterListBackground.SlideIn();
			}
		}
		else if (m_ShowRoundBaseLastTime < SingletonMonoBehaviour<UiAnimationConfig>.singleton.characterListHideTime && m_ShowRoundBaseTime >= SingletonMonoBehaviour<UiAnimationConfig>.singleton.characterListHideTime)
		{
			m_CharacterList.SlideOut(isEase: false);
			m_CharacterListBackground.SlideOut();
			m_ForceShowCharacterList = false;
		}
		if (m_ShowRoundBaseLastTime < SingletonMonoBehaviour<UiAnimationConfig>.singleton.nextRoundShowTime && m_ShowRoundBaseTime >= SingletonMonoBehaviour<UiAnimationConfig>.singleton.nextRoundShowTime && m_NextRound == null)
		{
			CreateUiItemTask createUiItemTask4 = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "NextRound",
				parentTransform = inGameUiRootRectTransform
			};
			GameObject gameObject2 = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask4);
			m_NextRound = gameObject2.GetComponent<NextRound>();
			if (m_CharacterList != null)
			{
				int siblingIndex2 = m_CharacterList.transform.GetSiblingIndex();
				m_NextRound.transform.SetSiblingIndex(siblingIndex2);
			}
		}
		m_ShowRoundBaseLastTime = m_ShowRoundBaseTime;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			SingletonMonoBehaviour<CharacterListManager>.singleton.RemoveIsAllControlledCharactersInGameChangedCallback(this);
		}
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveTeamSizeBalancedCallback(this);
		}
		if (SingletonMonoBehaviour<GameStateManager>.singleton != null)
		{
			SingletonMonoBehaviour<GameStateManager>.singleton.RemovePhaseChangeCallbacks(this);
		}
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.AfkWarningInGameBegin, this);
		AutoCreateSingleton<ClientEventDispatcherBase>.singleton.UnregisterEvent(ClientEventId.AfkWarningInGameEnd, this);
	}

	private IEnumerator LoadStartupUi()
	{
		Debug.LogFormat("[MainCanvas] LoadStartupUi");
		yield return SingletonMonoBehaviour<AssetLoader>.singleton.InstantiateGameObjectAsync("ui", "Startup", "StartupUi", base.transform, delegate(GameObject go)
		{
			Debug.LogFormat("[MainCanvas] LoadStartupUi done.");
			if (go != null)
			{
				m_StartupUi = go.GetComponent<StartupUi>();
			}
			SingletonMonoBehaviour<FullScreenTransition>.singleton.InitFullScreenTransitionLobby();
		});
	}

	public StartupUi GetStartupUi()
	{
		return m_StartupUi;
	}

	private void CreateCharacterList()
	{
		if (m_CharacterList == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask();
			createUiItemTask.assetBundleName = "ui";
			createUiItemTask.assetName = ((SingletonMonoBehaviour<BaseGameController>.singleton is LsRoundBasedController) ? "CharacterLastStandList" : "CharacterList");
			createUiItemTask.parentTransform = inGameUiRootRectTransform;
			CreateUiItemTask createUiItemTask2 = createUiItemTask;
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask2);
			m_CharacterList = gameObject.GetComponent<CharacterList>();
			m_CharacterList.parentCanvas = m_Canvas;
		}
		if (m_CharacterListBackground == null)
		{
			CreateUiItemTask createUiItemTask3 = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "CharacterListBackground",
				parentTransform = base.transform
			};
			GameObject gameObject2 = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask3);
			gameObject2.transform.SetSiblingIndex(0);
			m_CharacterListBackground = gameObject2.GetComponent<CharacterListBackground>();
		}
	}

	private RectTransform CreateFullScreenUi(string name)
	{
		GameObject gameObject = new GameObject(name, typeof(RectTransform));
		gameObject.transform.SetParent(base.transform);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.anchoredPosition = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		component.localScale = Vector3.one;
		return component;
	}

	void CharacterListManager.IIsAllControlledCharactersInGameChangedCallbacks.OnIsAllControlledCharactersInGameChanged(bool isAllControlledCharactersInGame)
	{
		if (!(SingletonMonoBehaviour<GameStateManager>.singleton == null) && !(SingletonMonoBehaviour<StaticGameInfo>.singleton == null) && isAllControlledCharactersInGame && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing && SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.RoundBaseSolo)
		{
			string you_will_join_the_fight_in_the_next_round = ScriptLocalization.Tips.You_will_join_the_fight_in_the_next_round;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(you_will_join_the_fight_in_the_next_round);
		}
	}

	void IEventHandler<ClientEventId>.HandleEvent(ClientEventId eventId, EventParamTemplate eventTemplate)
	{
		switch (eventId)
		{
		case ClientEventId.AfkWarningInGameBegin:
			CreateAfkWarning();
			break;
		case ClientEventId.AfkWarningInGameEnd:
			DestroyAfkWarning();
			break;
		}
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (!SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_PauseButton))
		{
			return;
		}
		if (SingletonMonoBehaviour<RootCanvas>.singleton.pauseMenu3D == null)
		{
			if (!DefaultSelectable.IsPopupFromButtonSupported())
			{
				return;
			}
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowPauseMenu3D();
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				if (SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState < GameStateManager.GameState.TeleportCharacters || !SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
				{
					SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsSelectionCharacter();
				}
				else
				{
					SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsInGameMenu();
				}
			}
		}
		else
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.pauseMenu3D.SlideOutAndDestroy();
		}
	}

	void GameControllerUtility.ITeamSizeBalancedCallbacks.OnTeamSizeBalanced()
	{
		string teams_will_be_balanced_for_the_next_game = ScriptLocalization.Tips.Teams_will_be_balanced_for_the_next_game;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(teams_will_be_balanced_for_the_next_game);
	}

	private void CreateCharacterUiRoots(IReadOnlyList<CameraItem> allCameras)
	{
		if (characterUiRoot == null)
		{
			for (int i = 0; i < allCameras.Count; i++)
			{
				GameObject gameObject = new GameObject($"CharacterUiRoot{i}");
				m_CharacterUiRootRectTransform = gameObject.AddComponent<RectTransform>();
				gameObject.transform.SetParent(m_CharacterUiRootGroupRectTransform, worldPositionStays: false);
				characterUiRoot = gameObject.AddComponent<CharacterUiRoot>();
				m_CharacterUiRootCanvasGroup = gameObject.AddComponent<CanvasGroup>();
				m_CharacterUiRootCanvasGroup.alpha = 0f;
				CameraItem cameraItem = allCameras[i];
				Rect rect = cameraItem.unityCamera.rect;
				m_CharacterUiRootRectTransform.anchorMin = new Vector2(rect.x, rect.y);
				m_CharacterUiRootRectTransform.anchorMax = new Vector2(rect.x + rect.width, rect.y + rect.height);
				m_CharacterUiRootRectTransform.anchoredPosition = new Vector2(0f, characterUiRootOriPosY);
				m_CharacterUiRootRectTransform.sizeDelta = Vector2.zero;
				characterUiRoot.camTargetManager = cameraItem.camTargetManager;
			}
		}
	}

	public void DestroyLobbyUi()
	{
		m_StartupShouldBeDestroyed = true;
		startupTopShouldBeDestroyed = true;
	}

	private void CreateAfkWarning()
	{
		if (m_AfkWarning == null)
		{
			CreateUiItemTask createUiItemTask = new CreateUiItemTask
			{
				assetBundleName = "ui",
				assetName = "AfkWarning"
			};
			GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
			m_AfkWarning = gameObject.GetComponent<AfkWarning>();
		}
	}

	private void DestroyAfkWarning()
	{
		if (m_AfkWarning != null)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(m_AfkWarning.gameObject);
		}
	}

	private void CreateDisplayTime()
	{
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "DisplayTime",
			parentTransform = inGameUiRootRectTransform
		};
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		m_DisplayTime = gameObject.GetComponent<DisplayTime>();
		m_DisplayTime.canvasGroup.alpha = 0f;
		m_DisplayTime.mainCanvas = this;
	}

	void GameStateManager.IGamePhaseChangeCallBacks.RoundStateChangeCallBack(GameStateManager.RoundState roundState)
	{
	}

	void GameStateManager.IGamePhaseChangeCallBacks.GameStateChangeCallBack(GameStateManager.GameState gameState)
	{
		if (gameState <= GameStateManager.GameState.TeleportCharacters)
		{
			m_ShowReadyGoAnimation = true;
		}
		if (gameState == GameStateManager.GameState.WinnerGenerated && SingletonMonoBehaviour<CharacterListManager>.singleton.GetIsSelfInGame())
		{
			StartCoroutine(ShowGameEndVideo());
		}
	}

	private IEnumerator ShowGameEndVideo()
	{
		yield return new WaitForSeconds(SingletonMonoBehaviour<UiAnimationConfig>.singleton.showGameEndVideoDelayTime);
		GameEndVideo.GameEndType gameEndType = GameEndVideo.GameEndType.GameSet;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0)
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex == 0)
			{
				gameEndType = GameEndVideo.GameEndType.Draw;
			}
			else
			{
				bool isSelfWin = false;
				HashSet<int> selfTeamIndexSet = new HashSet<int>();
				for (int index2 = 0; index2 < SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count; index2++)
				{
					MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[index2];
					if (mainController.teamIndex != 0)
					{
						selfTeamIndexSet.Add(mainController.teamIndex);
					}
				}
				if (SingletonMonoBehaviour<StaticGameInfo>.singleton.currentMapGameModeType == GlobalVariables.GameModeType.DeathMatchSolo)
				{
					int winnerNum = GlobalVariables.GetVictoryPlayerNum(SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Count);
					for (int index = 0; index < winnerNum; index++)
					{
						CharacterScoreDataForSort characterScoreDataForSort = SingletonMonoBehaviour<CharacterScoreManager>.singleton.sortedListByCharacterScore[index];
						if (selfTeamIndexSet.Contains(characterScoreDataForSort.mainController.teamIndex))
						{
							isSelfWin = true;
						}
					}
				}
				else if (selfTeamIndexSet.Contains(SingletonMonoBehaviour<BaseGameController>.singleton.winnerTeamIndex))
				{
					isSelfWin = true;
				}
				gameEndType = (isSelfWin ? GameEndVideo.GameEndType.Victory : GameEndVideo.GameEndType.Defeat);
			}
		}
		CreateUiItemTask createUiItemTask = new CreateUiItemTask
		{
			assetBundleName = "ui",
			assetName = "GameEndVideo",
			parentTransform = inGameUiRootRectTransform
		};
		GameObject go = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		GameEndVideo gameEndVideo = go.GetComponent<GameEndVideo>();
		RectTransform selfRectTransform = m_Canvas.GetComponent<RectTransform>();
		gameEndVideo.mainCanvasHeight = selfRectTransform.sizeDelta.y;
		gameEndVideo.LoadVideoClip(gameEndType);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.StopGameBGM();
			SingletonMonoBehaviour<SoundManager>.singleton.PlayScoreboardBGM();
		}
	}

	public void StartCameraTransition()
	{
		m_IsCameraStartedTransition = true;
		m_CameraTransitionTime = 0f;
		m_CameraTransitionTimeInLastFrame = 0f;
	}
}
