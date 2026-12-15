using System.Collections;
using SystemConfig;
using Character;
using Ui;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FullScreenTransition : SingletonMonoBehaviour<FullScreenTransition>, ScreenConfig.IScreenConfigChangedCallback
{
	public delegate void AnimationCompleteDelegate();

	private bool m_IsLobbyTransitionComplete;

	private bool m_IsSkipLobbyTransition;

	private bool m_IsTransitionGoing;

	private RectTransform m_ParentTrans;

	private bool m_IsInGameScene;

	private bool m_CheckAutoTransitionDone = false;

	private bool m_EligibleToCheck;

	private AnimationCompleteDelegate m_ScoreboardTransitionSlideInCompleteDelegate;

	private AnimationCompleteDelegate m_ScoreboardTransitionSlideOutCompleteDelegate;

	private FullScreenTransitionScoreboard m_FullScreenTransitionScoreboard;

	private FullScreenTransitionLobby m_FullScreenTransitionLobby;

	public Transform m_UnityCamera { get; set; }

	public CamTargetManager camTargetManager { get; set; }

	public bool isLobbyTransitionComplete
	{
		get
		{
			return m_IsLobbyTransitionComplete;
		}
		set
		{
			if (m_IsLobbyTransitionComplete != value)
			{
				m_IsLobbyTransitionComplete = value;
				Debug.LogFormat("[FullScreenTransition] m_IsLobbyTransitionComplete: {0}", m_IsLobbyTransitionComplete);
			}
		}
	}

	public bool isSkipLobbyTransition
	{
		get
		{
			return m_IsSkipLobbyTransition;
		}
		set
		{
			if (m_IsSkipLobbyTransition != value)
			{
				m_IsSkipLobbyTransition = value;
				Debug.LogFormat("[FullScreenTransition] m_IsSkipLobbyTransition: {0}", m_IsSkipLobbyTransition);
			}
		}
	}

	public bool isTransitionGoing
	{
		get
		{
			return m_IsTransitionGoing;
		}
		set
		{
			if (m_IsTransitionGoing != value)
			{
				m_IsTransitionGoing = value;
				Debug.LogFormat("[FullScreenTransition] m_IsTransitionGoing: {0}", m_IsTransitionGoing);
			}
		}
	}

	public float extraLobbyAnimTime { get; set; }

	public bool eligibleToCheck
	{
		get
		{
			return m_EligibleToCheck;
		}
		set
		{
			if (m_EligibleToCheck != value)
			{
				m_EligibleToCheck = value;
				Debug.LogFormat("[FullScreenTransition] eligibleToCheck: {0}", eligibleToCheck);
			}
		}
	}

	protected override void Awake()
	{
		if (ServerHelper.IsHeadlessMode())
		{
			Object.Destroy(this);
		}
		base.Awake();
	}

	private void Start()
	{
		AutoCreateSingleton<ScreenConfig>.singleton.AddScreenConfigChangedCallback(this);
		SceneManager.activeSceneChanged += ActiveSceneChanged;
	}

	private void ActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		m_CheckAutoTransitionDone = false;
		m_IsInGameScene = HelperUtil.IsGameScene(newScene.name);
	}

	public void UpdateLogic()
	{
		if (!eligibleToCheck || !SingletonMonoBehaviour<LoadingScene>.singleton.isAnimationComplete || m_CheckAutoTransitionDone || !m_IsInGameScene || !(SingletonMonoBehaviour<CharacterListManager>.singleton != null))
		{
			return;
		}
		bool flag = false;
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType != 0)
			{
				if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap)
				{
					if (SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState != 0)
					{
						m_CheckAutoTransitionDone = true;
						flag = SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing;
					}
				}
				else if (SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.SecondOrAfterMap)
				{
					m_CheckAutoTransitionDone = true;
					flag = true;
				}
			}
		}
		else if (SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0)
		{
			MainController mainController = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
			if (mainController != null && mainController.skinSource != 0)
			{
				m_CheckAutoTransitionDone = true;
				flag = mainController.skinSource == AccountInfoInGame.SkinSourceType.OldSkin;
			}
		}
		if (flag)
		{
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.FadeInGameSoundsGroup(3f);
			}
			PlayFullScreenTransitionLobby();
		}
		if (m_CheckAutoTransitionDone)
		{
			eligibleToCheck = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (AutoCreateSingleton<ScreenConfig>.singleton != null)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.RemoveScreenConfigChangedCallback(this);
		}
	}

	public void SetScoreboardTransitionSlideInCompleteCallback(AnimationCompleteDelegate slideInCompleteDelegate)
	{
		m_ScoreboardTransitionSlideInCompleteDelegate = slideInCompleteDelegate;
	}

	public void SetScoreboardTransitionSlideOutCompleteCallback(AnimationCompleteDelegate slideOutCompleteDelegate)
	{
		m_ScoreboardTransitionSlideOutCompleteDelegate = slideOutCompleteDelegate;
	}

	public void ScoreboardTransitionSlideInComplete()
	{
		if (m_ScoreboardTransitionSlideInCompleteDelegate != null)
		{
			Debug.LogFormat("[FullScreenTransition] ScoreboardTransitionSlideInComplete");
			m_ScoreboardTransitionSlideInCompleteDelegate();
			m_ScoreboardTransitionSlideInCompleteDelegate = null;
		}
	}

	public void ScoreboardTransitionSlideOutComplete()
	{
		if (m_ScoreboardTransitionSlideOutCompleteDelegate != null)
		{
			Debug.LogFormat("[FullScreenTransition] ScoreboardTransitionSlideOutComplete");
			m_ScoreboardTransitionSlideOutCompleteDelegate();
			m_ScoreboardTransitionSlideOutCompleteDelegate = null;
		}
	}

	public void ShowFullScreenTransitionScoreboard()
	{
		Debug.Log("[FullScreenTransition] ShowFullScreenTransitionScoreboard Start");
		if (SingletonMonoBehaviour<MainCanvas>.singleton == null)
		{
			Debug.Log("[FullScreenTransition] ShowFullScreenTransitionScoreboard Termination");
			return;
		}
		m_ParentTrans = SingletonMonoBehaviour<MainCanvas>.singleton.transform as RectTransform;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "LoadingScene";
		createUiItemTask.assetName = "FullScreenTransitionScoreboard";
		createUiItemTask.parentTransform = m_ParentTrans;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		if (gameObject != null)
		{
			m_FullScreenTransitionScoreboard = gameObject.GetComponent<FullScreenTransitionScoreboard>();
			RectTransform rectTransform = (RectTransform)m_FullScreenTransitionScoreboard.transform;
			Vector2 sizeDelta = m_ParentTrans.sizeDelta;
			float num = sizeDelta.y / m_FullScreenTransitionScoreboard.imageNativeSize.y * (m_FullScreenTransitionScoreboard.imageNativeSize.x * 1.5f);
			rectTransform.sizeDelta = new Vector2(num, sizeDelta.y);
			float num2 = sizeDelta.x * 0.5f + num * 0.5f + m_FullScreenTransitionScoreboard.screenToImageOffset;
			rectTransform.anchoredPosition = new Vector2(num2, rectTransform.anchoredPosition.y);
			m_FullScreenTransitionScoreboard.slideOutEndPos = num2 * -1f;
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] ShowFullScreenTransitionScoreboard fullScreenTransitionUi is null");
		}
	}

	public void DestroyFullScreenTransitionScoreboard()
	{
		Debug.Log("[FullScreenTransition] DestroyFullScreenTransitionScoreboard Start");
		if (m_FullScreenTransitionScoreboard != null)
		{
			m_FullScreenTransitionScoreboard.SlideOutAndDestroy();
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] DestroyFullScreenTransitionScoreboard m_FullScreenTransitionScoreboard is null");
		}
	}

	public void PlayFullScreenTransitionLobby()
	{
		StartCoroutine(PlayFullScreenTransitionLobbyCoroutine());
	}

	private IEnumerator PlayFullScreenTransitionLobbyCoroutine()
	{
		InitFullScreenTransitionLobby();
		ShowFullScreenTransitionLobby();
		yield return new WaitForSeconds(0.1f);
		StartGameCameraTransition();
	}

	public void InitFullScreenTransitionLobby()
	{
		Debug.Log("[FullScreenTransition] InitFullScreenTransitionLobby");
		if (isSkipLobbyTransition)
		{
			Debug.Log("[FullScreenTransition] InitFullScreenTransitionLobby SkipLobbyTransition");
			return;
		}
		m_ParentTrans = SingletonMonoBehaviour<MainCanvas>.singleton.transform as RectTransform;
		CreateUiItemTask createUiItemTask = new CreateUiItemTask();
		createUiItemTask.assetBundleName = "LoadingScene";
		createUiItemTask.assetName = "FullScreenTransitionLobby";
		createUiItemTask.parentTransform = m_ParentTrans;
		GameObject gameObject = AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(createUiItemTask);
		if (gameObject != null)
		{
			m_FullScreenTransitionLobby = gameObject.GetComponent<FullScreenTransitionLobby>();
			Resolution resolution = AutoCreateSingleton<ScreenConfig>.singleton.resolution;
			UpdateLobbyAnimParams(resolution.width, resolution.height);
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] ShowFullScreenTransitionLobby fullScreenTransitionUi is null");
		}
	}

	public void UpdateLobbyAnimParams(int width, int height)
	{
		if (!(m_FullScreenTransitionLobby == null))
		{
			RectTransform rectTransform = (RectTransform)m_FullScreenTransitionLobby.transform;
			Vector2 referenceResolution = SingletonMonoBehaviour<MainCanvas>.singleton.canvasScaler.referenceResolution;
			Vector2 vector = new Vector2((float)width * referenceResolution.y / (float)height, referenceResolution.y);
			float y = vector.x / m_FullScreenTransitionLobby.imageNativeSize.x * (m_FullScreenTransitionLobby.imageNativeSize.y * 1.5f);
			rectTransform.sizeDelta = new Vector2(vector.x, y);
			Debug.LogFormat("[FullScreenTransition] UpdateLobbyAnimParams parentTransSizeDelta: {0}, childTrans.sizeDelta: {1}, screenResolution: {2}", vector, rectTransform.sizeDelta, new Vector2(width, height));
			float y2 = vector.y * -0.5f;
			rectTransform.anchoredPosition = new Vector2(0f, y2);
			m_FullScreenTransitionLobby.slideInEndPos = rectTransform.sizeDelta.y / 10f * 1.5f;
			m_FullScreenTransitionLobby.slideOutEndPos = rectTransform.sizeDelta.y + vector.y * 0.5f;
			m_FullScreenTransitionLobby.startupUiOffsetMax = new Vector2(0f, vector.y);
			m_FullScreenTransitionLobby.startupUiOffsetMin = new Vector2(0f, vector.y);
		}
	}

	public void ShowFullScreenTransitionLobby()
	{
		Debug.Log("[FullScreenTransition] ShowFullScreenTransitionLobby");
		if (isSkipLobbyTransition)
		{
			Debug.Log("[FullScreenTransition] ShowFullScreenTransitionLobby SkipLobbyTransition");
		}
		else if (m_FullScreenTransitionLobby != null)
		{
			isTransitionGoing = true;
			m_FullScreenTransitionLobby.StartTransition();
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] ShowFullScreenTransitionLobby m_FullScreenTransitionLobby is null");
		}
	}

	public void StartGameCameraTransition()
	{
		Debug.Log("[FullScreenTransition] StartGameCameraTransition");
		if (camTargetManager != null)
		{
			camTargetManager.transitionEase = m_FullScreenTransitionLobby.slideOutEase;
			camTargetManager.transitionDuration = m_FullScreenTransitionLobby.gameCameraAnimDuration;
			camTargetManager.isStartLobbyTransitionAnim = true;
			Debug.LogFormat("[FullScreenTransition] StartGameCameraTransition isStartLobbyTransitionAnim true, start time: {0}", Time.realtimeSinceStartup);
		}
	}

	public Transform GetScoreboardTransitionTransform()
	{
		if (m_FullScreenTransitionScoreboard != null)
		{
			return m_FullScreenTransitionScoreboard.transform;
		}
		return null;
	}

	public Transform GetLobbyTransitionTransform()
	{
		if (m_FullScreenTransitionLobby != null)
		{
			return m_FullScreenTransitionLobby.transform;
		}
		return null;
	}

	public void EnableCurrentArtLightScene()
	{
		string arg = SceneManager.GetActiveScene().name;
		string text = $"{arg}-ArtLight";
		Scene sceneByName = SceneManager.GetSceneByName(text);
		if (sceneByName.IsValid())
		{
			GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
			if (rootGameObjects == null)
			{
				return;
			}
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (SingletonMonoBehaviour<GameControllerUtility>.singleton.allArtSceneGoSet.Contains(gameObject))
				{
					gameObject.SetActive(value: true);
				}
			}
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] EnableCurrentArtLightScene artLightScene is invalid");
		}
	}

	public void DisableLobbyArtScene()
	{
		Scene sceneByName = SceneManager.GetSceneByName("LobbySceneArtScene");
		if (sceneByName.IsValid())
		{
			GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
			if (rootGameObjects != null)
			{
				foreach (GameObject gameObject in rootGameObjects)
				{
					gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			Debug.LogWarning("[FullScreenTransition] DisableLobbyArtScene lobbyArtScene is invalid");
		}
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnFullScreenModeChanged(bool fullScreen)
	{
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnResolutionChanged(int width, int height)
	{
		UpdateLobbyAnimParams(width, height);
	}
}
