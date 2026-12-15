using System;
using System.Collections.Generic;
using DG.Tweening;
using Ui;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.UI;

public class FullScreenTransitionLobby : MonoBehaviour
{
	[Header("Slide in")]
	public float slideInEndPos = 0f;

	public float backgroundInTweenTime = 1f;

	public Ease slideInEase = Ease.InOutQuad;

	public float lobbyMainCameraOffsetY = -3.76f;

	public Vector3 lobbyMainCameraEndRotation;

	public Vector2 startupUiOffsetMax;

	public Vector2 startupUiOffsetMin;

	public float bottomMoveOffset;

	public float bottomMoveTime;

	[Header("Slide out")]
	public float slideOutEndPos = 10240f;

	public Ease slideOutEase = Ease.InOutQuad;

	public float backgroundOutTweenTime = 1f;

	public float gameCameraAnimDuration;

	[Header("Miscellaneous")]
	public Sprite defaultImage;

	public Sprite skipLobbyImage;

	public Vector2 imageNativeSize = new Vector2(500f, 2000f);

	public string cameraSwooshSoundId;

	private RectTransform m_BackgroundRectTransform;

	private Transform m_LobbyCamera;

	private StartupUi m_StartupUi;

	private RectTransform m_StartUpTopRectTransform;

	private RectTransform m_StartupUiRectTrans;

	private Sequence m_Sequence;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private IgnoreUiEvents m_IgnoreUiEvents;

	private Image m_Image;

	private RectTransform m_SelfRectTransform;

	private void Awake()
	{
		SingletonMonoBehaviour<FullScreenTransition>.singleton.isLobbyTransitionComplete = false;
		m_AutoNavigatePanel = GetComponent<AutoNavigatePanel>();
		m_AutoNavigatePanel.forbidPopupFromButton = false;
		m_IgnoreUiEvents = GetComponent<IgnoreUiEvents>();
		m_IgnoreUiEvents.interactable = false;
		m_Image = GetComponent<Image>();
		m_SelfRectTransform = (RectTransform)base.transform;
		m_BackgroundRectTransform = GetComponent<RectTransform>();
	}

	private void Start()
	{
		Debug.Log("[FullScreenTransitionLobby] Start");
		if (SingletonMonoBehaviour<MapsLoopController>.singleton != null)
		{
			bool flag = ((!SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode) ? (SingletonMonoBehaviour<CharacterListManager>.singleton.selfSkinSource == AccountInfoInGame.SkinSourceType.NewSkin) : ((SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<BaseGameController>.singleton.currentMapIndexType == BaseGameController.MapIndexType.FirstMap) ? true : false));
			m_Image.sprite = ((!flag) ? skipLobbyImage : defaultImage);
			m_SelfRectTransform.anchoredPosition = new Vector2(0f, (!flag) ? 1440f : (-1440f));
		}
		List<CameraItem> allCameras = SingletonMonoBehaviour<CameraManager>.singleton.allCameras;
		if (allCameras.Count > 0)
		{
			CameraItem cameraItem = allCameras[0];
			if (cameraItem != null)
			{
				SingletonMonoBehaviour<FullScreenTransition>.singleton.m_UnityCamera = cameraItem.unityCamera.transform;
				SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager = cameraItem.camTargetManager;
				SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager.isInLobbyTransition = true;
				Debug.Log("[FullScreenTransitionLobby] Start isInLobbyTransition true");
			}
			else
			{
				Debug.LogWarning("[FullScreenTransitionLobby] Start cameras[0] is null");
			}
		}
	}

	private void Update()
	{
		if (m_StartUpTopRectTransform == null && SingletonMonoBehaviour<MainCanvas>.singleton != null && SingletonMonoBehaviour<MainCanvas>.singleton.startUpTopGo != null)
		{
			m_StartUpTopRectTransform = SingletonMonoBehaviour<MainCanvas>.singleton.startUpTopGo.GetComponent<RectTransform>();
		}
		if (m_StartupUiRectTrans == null && SingletonMonoBehaviour<MainCanvas>.singleton != null)
		{
			m_StartupUi = SingletonMonoBehaviour<MainCanvas>.singleton.GetStartupUi();
			if (m_StartupUi != null)
			{
				m_StartupUiRectTrans = m_StartupUi.GetComponent<RectTransform>();
			}
		}
		if (m_LobbyCamera == null && SingletonMonoBehaviour<BaseGameController>.singleton != null)
		{
			LobbySceneReferences lobbySceneReferences = SingletonMonoBehaviour<BaseGameController>.singleton.lobbySceneReferences;
			if (lobbySceneReferences != null)
			{
				m_LobbyCamera = lobbySceneReferences.lobbyCamera.transform;
			}
		}
	}

	private void OnDestroy()
	{
		Debug.Log("[FullScreenTransitionLobby] OnDestroy");
		HelperUtil.KillTween(m_Sequence);
		if (SingletonMonoBehaviour<FullScreenTransition>.singleton != null && SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager != null)
		{
			SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager.isInLobbyTransition = false;
			SingletonMonoBehaviour<FullScreenTransition>.singleton.camTargetManager.isStartLobbyTransitionAnim = false;
		}
	}

	public void StartTransition()
	{
		Debug.Log("[FullScreenTransitionLobby] StartTransition");
		m_AutoNavigatePanel.forbidPopupFromButton = true;
		m_IgnoreUiEvents.interactable = true;
		if (cameraSwooshSoundId != "" && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(cameraSwooshSoundId);
		}
		StartBottomAnim(delegate
		{
			Debug.Log("[FullScreenTransitionLobby] StartBottomAnim Complete");
			StartTransitionAnim();
			if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.TransitionToSnapShotsInGame();
			}
		});
	}

	private void StartBottomAnim(Action onComplete)
	{
		Debug.LogFormat("[FullScreenTransitionLobby] StartBottomAnim");
		m_Sequence = DOTween.Sequence();
		if (m_StartupUi != null)
		{
			m_Sequence.Append(m_StartupUi.changeHeroRoot.DOLocalMoveY(bottomMoveOffset, bottomMoveTime));
			m_Sequence.Join(m_StartupUi.changeWeaponRoot.DOLocalMoveY(bottomMoveOffset, bottomMoveTime));
			m_Sequence.Join(m_StartupUi.box.DOLocalMoveY(bottomMoveOffset, bottomMoveTime));
			m_Sequence.Join(m_StartupUi.readyToPlay.DOLocalMoveY(bottomMoveOffset, bottomMoveTime));
			m_Sequence.OnComplete(delegate
			{
				m_StartupUi.changeHeroRoot.gameObject.SetActive(value: false);
				m_StartupUi.changeWeaponRoot.gameObject.SetActive(value: false);
				m_StartupUi.box.gameObject.SetActive(value: false);
				m_StartupUi.readyToPlay.gameObject.SetActive(value: false);
				if (onComplete != null)
				{
					onComplete();
				}
			});
		}
		else
		{
			Debug.LogWarning("[FullScreenTransitionLobby] StartBottomAnim m_StartupUi is null");
			if (onComplete != null)
			{
				onComplete();
			}
		}
	}

	private void StartTransitionAnim()
	{
		Debug.Log("[FullScreenTransitionLobby] StartTransitionAnim");
		SingletonMonoBehaviour<MainCanvas>.singleton.StartCameraTransition();
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(m_BackgroundRectTransform.DOLocalMoveY(slideInEndPos, backgroundInTweenTime).SetEase(slideInEase));
		if (m_LobbyCamera != null)
		{
			m_Sequence.Join(m_LobbyCamera.DOLocalMoveY(lobbyMainCameraOffsetY, backgroundInTweenTime).SetEase(slideInEase));
			m_Sequence.Join(m_LobbyCamera.DOLocalRotate(lobbyMainCameraEndRotation, backgroundInTweenTime).SetEase(slideInEase));
		}
		else
		{
			Debug.LogWarning("[FullScreenTransitionLobby] StartTransitionAnim m_LobbyCamera is null");
		}
		if (m_StartupUiRectTrans != null)
		{
			m_Sequence.Join(DOTween.To(() => m_StartupUiRectTrans.offsetMax, delegate(Vector2 x)
			{
				m_StartupUiRectTrans.offsetMax = x;
			}, startupUiOffsetMax, backgroundInTweenTime).SetEase(slideInEase));
			m_Sequence.Join(DOTween.To(() => m_StartupUiRectTrans.offsetMin, delegate(Vector2 x)
			{
				m_StartupUiRectTrans.offsetMin = x;
			}, startupUiOffsetMin, backgroundInTweenTime).SetEase(slideInEase));
		}
		else
		{
			Debug.LogWarning("[FullScreenTransitionLobby] StartTransitionAnim m_StartupUiRectTrans is null");
		}
		if (m_StartUpTopRectTransform != null)
		{
			m_Sequence.Join(m_StartUpTopRectTransform.DOAnchorPosY(m_StartUpTopRectTransform.anchoredPosition.y + startupUiOffsetMin.y, backgroundInTweenTime).SetEase(slideInEase));
		}
		m_Sequence.OnComplete(OnFullBlack);
	}

	private void SlideOutAndDestroy()
	{
		Debug.Log("[FullScreenTransitionLobby] SlideOutAndDestroy");
		m_Sequence = DOTween.Sequence();
		Debug.LogFormat("[FullScreenTransitionLobby] SlideOutAndDestroy AnimationTime: {0}", backgroundOutTweenTime + SingletonMonoBehaviour<FullScreenTransition>.singleton.extraLobbyAnimTime);
		if (m_BackgroundRectTransform != null)
		{
			m_Sequence.Append(m_BackgroundRectTransform.DOLocalMoveY(slideOutEndPos, backgroundOutTweenTime + SingletonMonoBehaviour<FullScreenTransition>.singleton.extraLobbyAnimTime).SetEase(slideOutEase)).OnComplete(delegate
			{
				SingletonMonoBehaviour<MainCanvas>.singleton.DestroyLobbyUi();
				SingletonMonoBehaviour<FullScreenTransition>.singleton.isLobbyTransitionComplete = true;
				SingletonMonoBehaviour<FullScreenTransition>.singleton.isTransitionGoing = false;
				UnityEngine.Object.Destroy(base.gameObject);
				Debug.Log("[FullScreenTransitionLobby] transition end.");
			});
			return;
		}
		Debug.LogWarning("[FullScreenTransitionLobby] SlideOutAndDestroy m_BackgroundRectTransform is null");
		m_Sequence.OnComplete(delegate
		{
			SingletonMonoBehaviour<MainCanvas>.singleton.DestroyLobbyUi();
			SingletonMonoBehaviour<FullScreenTransition>.singleton.isLobbyTransitionComplete = true;
			SingletonMonoBehaviour<FullScreenTransition>.singleton.isTransitionGoing = false;
			UnityEngine.Object.Destroy(base.gameObject);
			Debug.Log("[FullScreenTransitionLobby] transition end.");
		});
	}

	private void OnFullBlack()
	{
		Debug.Log("[FullScreenTransitionLobby] OnFullBlack");
		SingletonMonoBehaviour<CameraSwitchController>.singleton.pauseSwitch = false;
		SubSceneLoader component = SingletonMonoBehaviour<GameStateManager>.singleton.GetComponent<SubSceneLoader>();
		component.lobbyArtSceneCouldUnload = true;
		if (m_LobbyCamera != null)
		{
			m_LobbyCamera.gameObject.SetActive(value: false);
		}
		SingletonMonoBehaviour<CameraManager>.singleton.currentActiveCamera = SingletonMonoBehaviour<CameraManager>.singleton.allCameras[0].unityCamera;
		SingletonMonoBehaviour<BaseGameController>.singleton.ProcessSceneWhenFullBlack();
		SingletonMonoBehaviour<FullScreenTransition>.singleton.EnableCurrentArtLightScene();
		SingletonMonoBehaviour<FullScreenTransition>.singleton.DisableLobbyArtScene();
		SlideOutAndDestroy();
	}
}
