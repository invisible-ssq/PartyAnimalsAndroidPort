using System;
using System.Collections;
using SystemConfig;
using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class CameraAnimation : MonoBehaviour, ScreenConfig.IScreenConfigChangedCallback
{
	public Vector3 menuPosition;

	public Vector3 menuRotation;

	public Vector3 onlineMenuPosition;

	public Vector3 onlineMenuRotation;

	public Vector3 onlineGamePosition;

	public Vector3 onlineGameRotation;

	public Vector3 localGamePosition;

	public Vector3 localGameRotation;

	public float cameraFarPosZ = -26f;

	public float cameraNearPosZ = -16f;

	public int delayFrames = 1;

	public float mainMenuFov = 15f;

	public float nonMainMenuFov = 11f;

	public const float animationTime = 1f;

	public float offsetX;

	public float spotPosX = 5.35f;

	public float prePosX = 3f;

	[Header("TAA")]
	public float taaFadeOutTime = 0.2f;

	public float taaFadeInTime = 0.2f;

	public float taaFadeOutStationaryBlending = 0.2f;

	public float taaFadeInStationaryBlending = 0.623f;

	private Sequence m_CameraAnimation;

	private Sequence m_UiAnimation;

	private GameObject m_WillShowMenuGo;

	private const float kDefaultAspect = 1.7777778f;

	public float baseFov;

	private float m_LastFrameAspect;

	private IntroOutroSound m_IntroOutroSound;

	public PostProcessLayer postProcessLayer { get; set; }

	private void Start()
	{
		SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd = false;
		AutoCreateSingleton<ScreenConfig>.singleton.AddScreenConfigChangedCallback(this);
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		m_IntroOutroSound = GetComponent<IntroOutroSound>();
	}

	private void OnActiveSceneChanged(Scene oldScene, Scene newScene)
	{
		Debug.LogFormat("[CameraAnimation] newScene: {0}, willLoadSceneAtAnimEnd: {1}", newScene.name, SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd);
		if (SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd)
		{
			StartCoroutine(EnableBlockraycastsDelay());
		}
	}

	private IEnumerator EnableBlockraycastsDelay()
	{
		if (m_WillShowMenuGo != null)
		{
			yield return null;
			CanvasGroup cg = m_WillShowMenuGo.GetComponent<CanvasGroup>();
			if (cg != null)
			{
				cg.blocksRaycasts = true;
				Debug.LogFormat("[CameraAnimation] blocksRaycasts enable succeed !: {0}", m_WillShowMenuGo.name);
			}
			m_WillShowMenuGo = null;
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd = false;
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_CameraAnimation);
		HelperUtil.KillTween(m_UiAnimation);
		if (AutoCreateSingleton<ScreenConfig>.singleton != null)
		{
			AutoCreateSingleton<ScreenConfig>.singleton.RemoveScreenConfigChangedCallback(this);
		}
	}

	public void UpdateCameraFov()
	{
		Ui3DCameraGroup ui3DCameraGroup = SingletonMonoBehaviour<MenuUiRoot>.singleton.ui3DCameraGroup;
		if (ui3DCameraGroup != null)
		{
			ui3DCameraGroup.mainCamera.fieldOfView = baseFov / GetFovScale(ui3DCameraGroup.mainCamera);
			ui3DCameraGroup.uiCamera.fieldOfView = baseFov / GetFovScale(ui3DCameraGroup.uiCamera);
		}
	}

	private float GetFovScale(Camera cam)
	{
		float b = cam.aspect / 1.7777778f;
		return Mathf.Min(1f, b);
	}

	public void UpdateCameraTransform(Vector3 position, Vector3 rotation)
	{
		Transform transform = SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.transform;
		transform.localPosition = position;
		transform.localRotation = Quaternion.Euler(rotation);
	}

	public void BackToMainMenu(float time = 1f, Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] BackToMainMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			Debug.Log("[CameraAnimation] BackToMainMenu End");
		});
		Vector3 position = new Vector3(menuPosition.x, menuPosition.y, cameraNearPosZ);
		CameraAnim(position, menuRotation, time, null, onComplete);
	}

	public void BackToOnlineMenu(float time = 1f, Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] BackToOnlineMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var value))
		{
			value = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(value, spotPosX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.EnableOnlineMenu();
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("OnlineMenu3D");
		value.GetComponent<CanvasGroup>().blocksRaycasts = true;
		CameraAnim(onlineMenuPosition, onlineGameRotation, time, null, onComplete);
	}

	public void OnlineMenuToMainMenu(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] OnlineMenuToMainMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo))
		{
			onlineMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(onlineMenuGo, spotPosX);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
		onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			SetLocalPosX(onlineMenuGo, spotPosX + 5f * offsetX);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.DisableOnlineMenu();
			Debug.Log("[CameraAnimation] OnlineMenuToMainMenu End");
		});
		Tweener extraTweener = ((RectTransform)onlineMenuGo.transform).DOLocalMoveX(spotPosX + prePosX, 1f).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(menuPosition, menuRotation, 1f, SingletonMonoBehaviour<MenuUiRoot>.singleton.onOnlineRoomToMainMenu, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void MainMenuToOnlineMenu(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] MainMenuToOnlineMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo))
		{
			onlineMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(onlineMenuGo, spotPosX + prePosX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.EnableOnlineMenu();
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("OnlineMenu3D");
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			mainMenuGo.SetActive(value: false);
			Debug.Log("[CameraAnimation] MainMenuToOnlineMenu End");
		});
		Tweener extraTweener = ((RectTransform)onlineMenuGo.transform).DOLocalMoveX(spotPosX, 1f).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(onlineMenuPosition, onlineMenuRotation, 1f, null, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void LocalGameToMainMenu(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] LocalGameToMainMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_LocalGame", out var localGameGo))
		{
			Debug.LogError("[CameraAnimation] Fatal Error localGameGo is null");
		}
		SetLocalPosX(localGameGo, spotPosX);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
		localGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			localGameGo.SetActive(value: false);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd)
			{
				m_WillShowMenuGo = mainMenuGo;
			}
			else
			{
				mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			}
			Debug.Log("[CameraAnimation] LocalGameToMainMenu End");
		});
		Tweener extraTweener = ((RectTransform)localGameGo.transform).DOLocalMoveX(spotPosX + prePosX, 1f).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(menuPosition, menuRotation, 1f, SingletonMonoBehaviour<MenuUiRoot>.singleton.onLocalGameToMainMenu, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void MainMenuToLocalGame(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] MainMenuToLocalGame Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_LocalGame", out var localGameGo))
		{
			Debug.LogFormat("[CameraAnimation] Fatal Error localGameGo is null");
		}
		SetLocalPosX(localGameGo, spotPosX + prePosX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("WaitingSceneUiRoot3D_LocalGame");
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		localGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			mainMenuGo.SetActive(value: false);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd)
			{
				m_WillShowMenuGo = localGameGo;
			}
			else
			{
				localGameGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			}
			Debug.Log("[CameraAnimation] MainMenuToLocalGame End");
		});
		Tweener extraTweener = ((RectTransform)localGameGo.transform).DOLocalMoveX(spotPosX, 1f).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(localGamePosition, localGameRotation, 1f, null, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void OnlineGameToMainMenu(float time = 1f, Action onComplete = null)
	{
		OnlineGameToMainMenu(onComplete);
	}

	public void OnlineGameToMainMenu(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] OnlineGameToMainMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var onlineGameGo))
		{
			Debug.Log("[CameraAnimation] Fatal Error onlineGameGo is null");
		}
		SetLocalPosX(onlineGameGo, spotPosX);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("HomeMenu3D");
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			onlineGameGo.SetActive(value: false);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd)
			{
				m_WillShowMenuGo = mainMenuGo;
			}
			else
			{
				mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			}
			Debug.Log("[CameraAnimation] OnlineGameToMainMenu End");
		});
		Tweener extraTweener = ((RectTransform)onlineGameGo.transform).DOLocalMoveX(spotPosX + prePosX, 1f).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(menuPosition, menuRotation, 1f, SingletonMonoBehaviour<MenuUiRoot>.singleton.onOnlineGameToMainMenu, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void MainMenuToOnlineGame(float time = 1f, Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] MainMenuToOnlineGame Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("HomeMenu3D", out var mainMenuGo))
		{
			mainMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("HomeMenu3D");
		}
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var onlineGameGo))
		{
			Debug.Log("[CameraAnimation] Fatal Error onlineGameGo is null");
		}
		SetLocalPosX(onlineGameGo, spotPosX + offsetX);
		MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo);
		if (onlineMenuGo != null)
		{
			SetLocalPosX(onlineMenuGo, spotPosX + 5f * offsetX);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.DisableOnlineMenu();
		}
		mainMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("WaitingSceneUiRoot3D_OnlineGame");
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			mainMenuGo.SetActive(value: false);
			onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			if (onlineMenuGo == null)
			{
				onlineMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
				SetLocalPosX(onlineMenuGo, spotPosX - offsetX);
			}
			Debug.Log("[CameraAnimation] MainMenuToOnlineGame End");
		});
		Tweener extraTweener = ((RectTransform)onlineGameGo.transform).DOLocalMoveX(spotPosX, time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase);
		CameraAnim(onlineGamePosition, onlineGameRotation, time, null, onComplete, extraTweener);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void OnlineMenuToOnlineGame(Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] OnlineMenuToOnlineGame Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo))
		{
			onlineMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(onlineMenuGo, spotPosX);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var onlineGameGo))
		{
			Debug.Log("[CameraAnimation] Fatal Error onlineGameGo is null");
		}
		SetLocalPosX(onlineGameGo, spotPosX + offsetX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("WaitingSceneUiRoot3D_OnlineGame");
		onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			SetLocalPosX(onlineMenuGo, spotPosX + 5f * offsetX);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.DisableOnlineMenu();
			onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
			Debug.Log("[CameraAnimation] OnlineMenuToOnlineGame End");
		});
		UpdateCameraTransform(onlineMenuPosition, onlineMenuRotation);
		baseFov = nonMainMenuFov;
		UpdateCameraFov();
		UiAnimation(spotPosX - offsetX, spotPosX, 1f, onComplete);
		CameraAnim(onlineGamePosition, onlineGameRotation);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	public void OnlineGameToOnlineMenu(float time = 1f, Action onComplete = null)
	{
		Debug.Log("[CameraAnimation] OnlineGameToOnlineMenu Start");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var onlineGameGo))
		{
			Debug.Log("[CameraAnimation] Fatal Error onlineGameGo is null");
		}
		SetLocalPosX(onlineGameGo, spotPosX);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var onlineMenuGo))
		{
			onlineMenuGo = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(onlineMenuGo, spotPosX - offsetX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.EnableOnlineMenu();
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("OnlineMenu3D");
		onlineGameGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = false;
		onComplete = (Action)Delegate.Combine(onComplete, (Action)delegate
		{
			onlineGameGo.SetActive(value: false);
			if (SingletonMonoBehaviour<StaticGameInfo>.singleton.willLoadUiSceneAtAnimEnd)
			{
				m_WillShowMenuGo = onlineMenuGo;
			}
			else
			{
				onlineMenuGo.GetComponent<CanvasGroup>().blocksRaycasts = true;
				Debug.Log("[CameraAnimation] OnlineGameToOnlineMenu blocksRaycasts true");
			}
			Debug.Log("[CameraAnimation] OnlineGameToOnlineMenu End");
		});
		UiAnimation(spotPosX, spotPosX + offsetX, time, onComplete);
		CameraAnim(onlineMenuPosition, onlineMenuRotation, time);
		m_IntroOutroSound.PlayMenuTransitionSound();
	}

	private void UiAnimation(float firstGoPosX, float secondGoPosX, float time = 1f, Action onComplete = null)
	{
		HelperUtil.KillTween(m_UiAnimation);
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var value))
		{
			value = SingletonMonoBehaviour<MenuUiRoot>.singleton.CreateWaitingSceneUiOnline();
		}
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var value2))
		{
			value2 = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SaveAntialiasing();
		RestoreAntialiasingDelay(time * 0.8f - taaFadeInTime, taaFadeInTime);
		m_UiAnimation = DOTween.Sequence();
		m_UiAnimation.SetDelay(SingletonMonoBehaviour<MenuUiRoot>.singleton.menuAnimationDelay);
		m_UiAnimation.Append(((RectTransform)value2.transform).DOLocalMoveX(firstGoPosX, time * 0.8f).SetEase(Ease.OutQuint));
		m_UiAnimation.Join(((RectTransform)value.transform).DOLocalMoveX(secondGoPosX, time * 0.8f).SetEase(Ease.OutQuint));
		m_UiAnimation.OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
			Debug.Log("[CameraAnimation] UiAnimation End");
		});
	}

	public void SetLocalPosX(GameObject go, float posX)
	{
		RectTransform rectTransform = (RectTransform)go.transform;
		Vector3 localPosition = rectTransform.localPosition;
		localPosition = new Vector3(posX, localPosition.y, localPosition.z);
		rectTransform.localPosition = localPosition;
	}

	public void MainMenuCameraMoveToNearPos(float time)
	{
		MainMenuCameraMove(cameraNearPosZ, time);
	}

	public void MainMenuCameraMoveToFarPos(float time)
	{
		MainMenuCameraMove(cameraFarPosZ, time);
	}

	private void MainMenuCameraMove(float posZ, float time)
	{
		SaveAntialiasing();
		RestoreAntialiasingDelay(time - taaFadeInTime, taaFadeInTime);
		Transform target = SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.transform;
		target.DOLocalMoveZ(posZ, time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase).OnComplete(delegate
		{
			Debug.LogFormat("[CameraAnimation] MainMenuCameraMove Complete posZ: {0}", posZ);
		});
	}

	private bool IsInMenuPosition(Vector2 pos)
	{
		Vector2 vector = menuPosition;
		return vector != pos;
	}

	public void PreCreateOnlineMenu()
	{
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("OnlineMenu3D", out var value))
		{
			value = SingletonMonoBehaviour<MenuUiRoot>.singleton.Create3DUi("OnlineMenu3D");
		}
		SetLocalPosX(value, spotPosX - offsetX);
	}

	public void ShowOnlineGameDirectly()
	{
		Debug.Log("[CameraAnimation] ShowOnlineGameDirectly");
		if (!MenuUiRoot.s_Menu3DUiDic.TryGetValue("WaitingSceneUiRoot3D_OnlineGame", out var value))
		{
			Debug.Log("[CameraAnimation] Fatal Error onlineGameGo is null");
		}
		SetLocalPosX(value, spotPosX);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.ShowMenu("WaitingSceneUiRoot3D_OnlineGame");
		value.GetComponent<CanvasGroup>().blocksRaycasts = true;
		UpdateCameraTransform(onlineMenuPosition, onlineMenuRotation);
		baseFov = nonMainMenuFov;
		UpdateCameraFov();
	}

	private void CameraAnim(Vector3 position, Vector3 rotation, float time = 1f, Action action = null, Action onComplete = null, Tweener extraTweener = null)
	{
		action?.Invoke();
		HelperUtil.KillTween(m_CameraAnimation);
		Transform target = SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.transform;
		SaveAntialiasing();
		RestoreAntialiasingDelay(time - taaFadeInTime, taaFadeInTime);
		baseFov = (IsInMenuPosition(position) ? nonMainMenuFov : mainMenuFov);
		m_CameraAnimation = DOTween.Sequence();
		m_CameraAnimation.SetDelay(SingletonMonoBehaviour<MenuUiRoot>.singleton.menuAnimationDelay);
		m_CameraAnimation.Append(target.DOLocalMove(position, time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase));
		m_CameraAnimation.Join(target.DOLocalRotate(rotation, time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase));
		m_CameraAnimation.Join(SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.DOFieldOfView(baseFov / GetFovScale(SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera), time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase));
		m_CameraAnimation.Join(SingletonMonoBehaviour<MenuUiRoot>.singleton.uiCamera.DOFieldOfView(baseFov / GetFovScale(SingletonMonoBehaviour<MenuUiRoot>.singleton.uiCamera), time).SetEase(SingletonMonoBehaviour<UiAnimationConfig>.singleton.cameraAnimEase));
		if (extraTweener != null)
		{
			m_CameraAnimation.Join(extraTweener);
		}
		m_CameraAnimation.OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
			Debug.Log("[CameraAnimation] CameraAnim End");
		});
	}

	private IEnumerator EnableTaaDelay(float delayTime, float time)
	{
		Debug.Log("[CameraAnimation] EnableTaaDelay Start");
		if (!AutoCreateSingleton<VideoConfig>.singleton.aaEnabled)
		{
			yield break;
		}
		yield return new WaitForSeconds(delayTime);
		if (postProcessLayer != null && postProcessLayer.temporalAntialiasing != null)
		{
			DOTween.To(() => postProcessLayer.temporalAntialiasing.stationaryBlending, delegate(float x)
			{
				postProcessLayer.temporalAntialiasing.stationaryBlending = x;
			}, taaFadeInStationaryBlending, time);
		}
	}

	public void SaveAntialiasing()
	{
		Debug.Log("[CameraAnimation] SaveAntialiasing");
		if (AutoCreateSingleton<VideoConfig>.singleton.aaEnabled && postProcessLayer != null && postProcessLayer.temporalAntialiasing != null)
		{
			DOTween.To(() => postProcessLayer.temporalAntialiasing.stationaryBlending, delegate(float x)
			{
				postProcessLayer.temporalAntialiasing.stationaryBlending = x;
			}, taaFadeOutStationaryBlending, taaFadeOutTime);
		}
	}

	private void RestoreAntialiasingDelay(float delayTime, float time)
	{
		Debug.Log("[CameraAnimation] RestoreAntialiasing");
		StartCoroutine(EnableTaaDelay(delayTime, time));
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnFullScreenModeChanged(bool fullScreen)
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton.ui3DCameraGroup != null)
		{
			StartCoroutine(UpdateFovNextFrame());
		}
	}

	void ScreenConfig.IScreenConfigChangedCallback.OnResolutionChanged(int width, int height)
	{
		if (SingletonMonoBehaviour<MenuUiRoot>.singleton.ui3DCameraGroup != null)
		{
			StartCoroutine(UpdateFovNextFrame());
		}
	}

	public IEnumerator UpdateFovNextFrame()
	{
		yield return null;
		UpdateCameraFov();
	}
}
