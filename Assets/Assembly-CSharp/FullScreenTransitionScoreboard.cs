using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Ui;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class FullScreenTransitionScoreboard : MonoBehaviour
{
	[Header("Slide in")]
	public float slideInEndPos = 0f;

	public Ease slideInEase = Ease.InOutQuad;

	[Header("Slide out")]
	public float slideOutEndPos = 10240f;

	public Ease slideOutEase = Ease.InOutQuad;

	public Vector3 gameCameraEndPosition;

	public Vector3 gameCameraEndRotation;

	public Vector3 uiCameraStartPosition;

	public Vector3 uiCameraStartRotation;

	public Vector3 uiCameraEndPosition;

	public Vector3 uiCameraEndRotation;

	[Header("Miscellaneous")]
	public Vector2 imageNativeSize = new Vector2(1920f, 500f);

	public float screenToImageOffset;

	private RectTransform m_BackgroundRectTransform;

	private void Start()
	{
		m_BackgroundRectTransform = GetComponent<RectTransform>();
		CamTargetManager camTargetManager = null;
		Transform transform = null;
		List<CameraItem> allCameras = SingletonMonoBehaviour<CameraManager>.singleton.allCameras;
		if (allCameras.Count > 0)
		{
			CameraItem cameraItem = allCameras[0];
			if (cameraItem != null)
			{
				camTargetManager = cameraItem.camTargetManager;
				if (camTargetManager != null)
				{
					camTargetManager.enabled = false;
				}
				transform = cameraItem.unityCamera.transform;
			}
		}
		Sequence sequence = DOTween.Sequence();
		sequence.Append(m_BackgroundRectTransform.DOLocalMoveX(slideInEndPos, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime).SetEase(slideInEase));
		if (transform != null)
		{
			sequence.Join(transform.DOLocalMove(gameCameraEndPosition, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime).SetEase(slideInEase));
			sequence.Join(transform.DOLocalRotate(gameCameraEndRotation, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundInTweenTime).SetEase(slideInEase));
		}
		sequence.OnComplete(delegate
		{
			SlideInComplete();
		});
	}

	private void SlideInComplete()
	{
		if (SingletonMonoBehaviour<FullScreenTransition>.singleton != null)
		{
			SingletonMonoBehaviour<FullScreenTransition>.singleton.ScoreboardTransitionSlideInComplete();
		}
	}

	private void SlideOutComplete()
	{
		if (SingletonMonoBehaviour<FullScreenTransition>.singleton != null)
		{
			SingletonMonoBehaviour<FullScreenTransition>.singleton.ScoreboardTransitionSlideOutComplete();
		}
	}

	public void SlideOutAndDestroy()
	{
		SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.UpdateCameraTransform(uiCameraStartPosition, uiCameraStartRotation);
		PostProcessLayer.Antialiasing lastAntialiasing = PostProcessLayer.Antialiasing.None;
		PostProcessLayer postProcessLayer = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.postProcessLayer;
		if (postProcessLayer != null)
		{
			lastAntialiasing = postProcessLayer.antialiasingMode;
			postProcessLayer.antialiasingMode = PostProcessLayer.Antialiasing.None;
		}
		Sequence sequence = DOTween.Sequence();
		sequence.Append(m_BackgroundRectTransform.DOLocalMoveX(slideOutEndPos, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundOutTweenTime).SetEase(slideOutEase));
		sequence.Join(SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.transform.DOLocalMove(uiCameraEndPosition, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundOutTweenTime).SetEase(slideOutEase));
		sequence.Join(SingletonMonoBehaviour<MenuUiRoot>.singleton.mainCamera.transform.DOLocalRotate(uiCameraEndRotation, SingletonMonoBehaviour<UiAnimationConfig>.singleton.backgroundOutTweenTime).SetEase(slideOutEase));
		sequence.OnComplete(delegate
		{
			SlideOutComplete();
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(RestoreAntialiasing(lastAntialiasing));
			SingletonMonoBehaviour<MenuUiRoot>.singleton.BlocksRaycastsScoreBoard(blocksRaycasts: true);
			Object.Destroy(base.gameObject);
		});
	}

	private IEnumerator RestoreAntialiasing(PostProcessLayer.Antialiasing lastAntialiasing)
	{
		PostProcessLayer postProcessLayer = SingletonMonoBehaviour<MenuUiRoot>.singleton.cameraAnimation.postProcessLayer;
		if (postProcessLayer != null)
		{
			float lastStationary = 0f;
			if (postProcessLayer.temporalAntialiasing != null)
			{
				lastStationary = postProcessLayer.temporalAntialiasing.stationaryBlending;
				postProcessLayer.temporalAntialiasing.stationaryBlending = 0f;
			}
			postProcessLayer.antialiasingMode = lastAntialiasing;
			yield return null;
			if (postProcessLayer.temporalAntialiasing != null)
			{
				postProcessLayer.temporalAntialiasing.stationaryBlending = lastStationary;
			}
		}
	}
}
