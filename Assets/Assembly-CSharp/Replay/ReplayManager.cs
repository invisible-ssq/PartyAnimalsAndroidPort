using System;
using System.Collections;
using System.Collections.Generic;
using AssetBundles;
using MeshSlowMotion;
using UnityEngine;
using UnityEngine.Video;

namespace Replay;

public class ReplayManager : SingletonMonoBehaviour<ReplayManager>, GreenBehaviour.IGreenBehaviour
{
	public interface IVideoPlayCallbacks
	{
		void OnVideoPlayBegan();

		void OnVideoPlayEnd();
	}

	public interface IEnterReplayVideoCallbacks
	{
		void OnEnterReplayVideoStart();

		void OnEnterReplayVideoEnd();
	}

	public interface IExitReplayVideoCallbacks
	{
		void OnExitReplayVideoStart();

		void OnExitReplayVideoFullScreen();

		void OnExitReplayVideoEnd();
	}

	public interface IIsReplayingChangedCallback
	{
		void OnIsReplayingChanged(bool isReplaying);
	}

	private HashSet<IVideoPlayCallbacks> m_VideoPlayCallbackses = new HashSet<IVideoPlayCallbacks>();

	private HashSet<IEnterReplayVideoCallbacks> m_EnterReplayVideoCallbackses = new HashSet<IEnterReplayVideoCallbacks>();

	private HashSet<IExitReplayVideoCallbacks> m_ExitReplayVideoCallbackses = new HashSet<IExitReplayVideoCallbacks>();

	private HashSet<IIsReplayingChangedCallback> m_IsReplayingChangedCallbacks = new HashSet<IIsReplayingChangedCallback>();

	private static readonly float[] s_validSteps = new float[5] { -1f, -0.05f, 0f, 0.05f, 1f };

	private bool m_IsReplayDisabled;

	private bool m_IsRecordDisabled;

	private int m_ReplayCurIdx;

	private int m_ReplayNextIdx;

	private bool m_IsReplaying;

	private int m_NewStepIdx;

	private float m_NewStep;

	private float m_ReplayFloatIdx;

	private int m_ReplayIdxEndBound;

	private int m_ReplyIdxStartBound;

	private bool m_IsReplayRequested;

	private bool m_IsCancelRequested;

	private bool m_ShouldStopReplay;

	private int m_UiShowCount;

	private int m_UiHideCount;

	private float m_AutoSlowFirstIdx;

	private GameObject m_StatusBar;

	private GameObject m_UpBorder;

	private GameObject m_BottomBorder;

	private RectTransform m_UpBorderRect;

	private RectTransform m_BottomBorderRect;

	private float m_BorderHeight;

	private float m_BorderWidth;

	private bool m_IsBorderIn;

	private float m_BorderAnimSpeed;

	private readonly float m_BorderAnimDuration = 0.8f;

	private bool m_IsStartVideoReady;

	public int recordIdx { get; private set; }

	public int replayCurIdx
	{
		get
		{
			return m_ReplayCurIdx;
		}
		set
		{
			if (m_ReplayCurIdx != value)
			{
				m_ReplayCurIdx = value;
			}
		}
	}

	public int replayNextIdx
	{
		get
		{
			return m_ReplayNextIdx;
		}
		set
		{
			if (m_ReplayNextIdx != value)
			{
				m_ReplayNextIdx = value;
			}
		}
	}

	public float percentage { get; private set; }

	public bool isReplaying
	{
		get
		{
			return m_IsReplaying;
		}
		set
		{
			if (m_IsReplaying == value)
			{
				return;
			}
			m_IsReplaying = value;
			foreach (IIsReplayingChangedCallback isReplayingChangedCallback in m_IsReplayingChangedCallbacks)
			{
				isReplayingChangedCallback.OnIsReplayingChanged(m_IsReplaying);
			}
		}
	}

	public long recordIdxCount { get; set; }

	public bool isStartVideoInProgress { get; private set; }

	public bool isEndVideoInProgress { get; private set; }

	public bool isVideoFullScreen { get; private set; }

	public VideoClip enterVideo { get; set; }

	public VideoClip exitVideo { get; set; }

	private float CurReplayStep { get; set; }

	public float replaySpeed => CurReplayStep;

	private bool isAutoSlowInProgress { get; set; }

	public VideoPlayer videoPlayer { get; set; }

	public void AddVideoPlayCallbacks(IVideoPlayCallbacks callbacks)
	{
		m_VideoPlayCallbackses.Add(callbacks);
	}

	public void RemoveVideoPlayCallback(IVideoPlayCallbacks callbacks)
	{
		m_VideoPlayCallbackses.Remove(callbacks);
	}

	public void AddEnterReplayVideoCallbacks(IEnterReplayVideoCallbacks callbacks)
	{
		m_EnterReplayVideoCallbackses.Add(callbacks);
	}

	public void RemoveEnterReplayVideoCallbacks(IEnterReplayVideoCallbacks callbacks)
	{
		m_EnterReplayVideoCallbackses.Remove(callbacks);
	}

	public void AddExitReplayVideoCallbacks(IExitReplayVideoCallbacks callbacks)
	{
		m_ExitReplayVideoCallbackses.Add(callbacks);
	}

	public void RemoveExitReplayVideoCallbacks(IExitReplayVideoCallbacks callbacks)
	{
		m_ExitReplayVideoCallbackses.Remove(callbacks);
	}

	public void AddIsReplayingChangedCallback(IIsReplayingChangedCallback callback)
	{
		m_IsReplayingChangedCallbacks.Add(callback);
	}

	public void RemoveIsReplayingChangedCallback(IIsReplayingChangedCallback callback)
	{
		m_IsReplayingChangedCallbacks.Remove(callback);
	}

	protected override void Awake()
	{
		base.Awake();
		GreenBehaviour.AddIGreenBehaviour(this);
		recordIdx = 0;
		replayCurIdx = 0;
		videoPlayer = base.gameObject.AddComponent<VideoPlayer>();
		videoPlayer.renderMode = VideoRenderMode.RenderTexture;
		videoPlayer.Prepare();
		m_StatusBar = GameObject.Find("CharacterStatusBar");
		if (m_StatusBar != null)
		{
			Transform transform = m_StatusBar.transform.Find("ReplayUpBorder");
			m_UpBorder = ((transform != null) ? transform.gameObject : null);
			Transform transform2 = m_StatusBar.transform.Find("ReplayBottomBorder");
			m_BottomBorder = ((transform2 != null) ? transform2.gameObject : null);
		}
		if (m_UpBorder != null)
		{
			m_UpBorderRect = m_UpBorder.GetComponent<RectTransform>();
			m_BottomBorderRect = m_BottomBorder.GetComponent<RectTransform>();
			m_BorderHeight = m_UpBorderRect.rect.height;
			m_BorderWidth = m_UpBorderRect.rect.width;
			m_UpBorderRect.sizeDelta = new Vector2(0f, 0f);
			m_BottomBorderRect.sizeDelta = new Vector2(0f, 0f);
			m_BorderAnimSpeed = m_BorderHeight / m_BorderAnimDuration;
		}
	}

	public void MarkReplayStartPoint(int delayed = 0)
	{
		recordIdxCount = -delayed;
		Debug.LogFormat("MarkReplayStartPoint, delayed = {0}, recordIdx = {1}", delayed, recordIdx);
	}

	public void EnableReplay()
	{
		m_IsReplayDisabled = false;
	}

	public void DisableReplay()
	{
		m_IsReplayDisabled = true;
	}

	public void PlayStartVideo()
	{
		if (enterVideo == null)
		{
			enterVideo = AssetBundleManager.LoadAssetFromFile<VideoClip>("replyvideo", "replay");
		}
		isStartVideoInProgress = true;
		m_IsStartVideoReady = false;
		videoPlayer.clip = enterVideo;
		foreach (IVideoPlayCallbacks videoPlayCallbackse in m_VideoPlayCallbackses)
		{
			videoPlayCallbackse.OnVideoPlayBegan();
		}
		foreach (IEnterReplayVideoCallbacks enterReplayVideoCallbackse in m_EnterReplayVideoCallbackses)
		{
			enterReplayVideoCallbackse.OnEnterReplayVideoStart();
		}
		videoPlayer.Play();
		StartCoroutine(StopStartVideoEnumerator());
	}

	public void PlayEndVideo()
	{
		if (exitVideo == null)
		{
			exitVideo = AssetBundleManager.LoadAssetFromFile<VideoClip>("gameonvideo", "gameon");
		}
		isEndVideoInProgress = true;
		videoPlayer.clip = exitVideo;
		foreach (IVideoPlayCallbacks videoPlayCallbackse in m_VideoPlayCallbackses)
		{
			videoPlayCallbackse.OnVideoPlayBegan();
		}
		foreach (IExitReplayVideoCallbacks exitReplayVideoCallbackse in m_ExitReplayVideoCallbackses)
		{
			exitReplayVideoCallbackse.OnExitReplayVideoStart();
		}
		videoPlayer.Play();
		StartCoroutine(StopVideoEnumerator());
	}

	private IEnumerator StopStartVideoEnumerator()
	{
		float beginPlayVideoTime = Time.realtimeSinceStartup;
		float videoDuration = float.PositiveInfinity;
		do
		{
			if (float.IsInfinity(videoDuration))
			{
				videoDuration = (float)videoPlayer.frameCount / videoPlayer.frameRate;
			}
			if (!m_IsStartVideoReady && Time.realtimeSinceStartup - beginPlayVideoTime > videoDuration / 2f)
			{
				isVideoFullScreen = true;
				m_IsStartVideoReady = true;
				if (recordIdxCount < GlobalVariables.kReplayFixUpdateLength)
				{
					m_ReplayFloatIdx = recordIdx - recordIdxCount;
					if (m_ReplayFloatIdx < 0f)
					{
						m_ReplayFloatIdx += GlobalVariables.kReplayFixUpdateLength;
					}
					Debug.LogFormat("Start video full screen, m_ReplayFloatIdx = {0}, recordIdx = {1}, recordIdxCount = {2}", m_ReplayFloatIdx, recordIdx, recordIdxCount);
				}
				else
				{
					m_ReplayFloatIdx = recordIdx;
				}
				ResetNormalSpeed();
			}
			yield return null;
		}
		while (Time.realtimeSinceStartup - beginPlayVideoTime < videoDuration);
		if (BoltNetwork.isServer && (double)(Time.realtimeSinceStartup - beginPlayVideoTime) < 1.7)
		{
			Debug.LogErrorFormat("Start video only last for {0}s, recordIdxCount = {1}, m_ReplayFloatIdx = {2}, recordIdx = {3}", Time.realtimeSinceStartup - beginPlayVideoTime, recordIdxCount, m_ReplayFloatIdx, recordIdx);
		}
		foreach (IVideoPlayCallbacks callbacks in m_VideoPlayCallbackses)
		{
			callbacks.OnVideoPlayEnd();
		}
		foreach (IEnterReplayVideoCallbacks c in m_EnterReplayVideoCallbackses)
		{
			c.OnEnterReplayVideoEnd();
		}
		videoPlayer.Stop();
		isVideoFullScreen = false;
		isStartVideoInProgress = false;
	}

	private IEnumerator StopVideoEnumerator()
	{
		float beginPlayVideoTime = Time.realtimeSinceStartup;
		float videoDuration = (float)videoPlayer.frameCount / videoPlayer.frameRate;
		while (Time.realtimeSinceStartup - beginPlayVideoTime < videoDuration)
		{
			videoDuration = (float)videoPlayer.frameCount / videoPlayer.frameRate;
			if (Time.realtimeSinceStartup - beginPlayVideoTime > videoDuration / 2f && !isVideoFullScreen)
			{
				isVideoFullScreen = true;
				m_ReplayFloatIdx = recordIdx;
				replayCurIdx = recordIdx;
				replayNextIdx = recordIdx;
				foreach (IExitReplayVideoCallbacks exitReplayVideoCallbackse in m_ExitReplayVideoCallbackses)
				{
					exitReplayVideoCallbackse.OnExitReplayVideoFullScreen();
				}
				isReplaying = false;
			}
			yield return null;
		}
		foreach (IVideoPlayCallbacks callbacks in m_VideoPlayCallbackses)
		{
			callbacks.OnVideoPlayEnd();
		}
		foreach (IExitReplayVideoCallbacks c in m_ExitReplayVideoCallbackses)
		{
			c.OnExitReplayVideoEnd();
		}
		videoPlayer.Stop();
		isEndVideoInProgress = false;
		isVideoFullScreen = false;
		if (SingletonMonoBehaviour<ReplayRequester>.singleton != null)
		{
			SingletonMonoBehaviour<ReplayRequester>.singleton.requesterMainController = null;
		}
	}

	public bool RequestReplay()
	{
		if (m_IsReplayDisabled)
		{
			Debug.Log("Request replay when replay is disabled, ignore this request");
			return false;
		}
		if (!m_IsReplayRequested && !isReplaying && recordIdxCount > 300)
		{
			m_IsReplayRequested = true;
		}
		return true;
	}

	public void DisableRecord()
	{
		m_IsRecordDisabled = true;
	}

	public void EnableRecord()
	{
		m_IsRecordDisabled = false;
	}

	public void RequestShowBorder()
	{
		if (m_UpBorder != null)
		{
			m_IsBorderIn = true;
			m_UpBorder.SetActive(value: true);
			m_BottomBorder.SetActive(value: true);
		}
	}

	public void RequestHideBorder()
	{
		if (m_UpBorder != null && m_UpBorder.activeSelf)
		{
			m_IsBorderIn = false;
		}
	}

	public void CancelReplay()
	{
		if (isReplaying && !isStartVideoInProgress && !isEndVideoInProgress)
		{
			m_IsCancelRequested = true;
		}
	}

	public void FastForwardReplay()
	{
		FastestSpeed();
	}

	private void CalcReplayBounds()
	{
		m_ReplayIdxEndBound = ((recordIdx == 0) ? GlobalVariables.kReplayFixUpdateLength : recordIdx);
		if (recordIdxCount < GlobalVariables.kReplayFixUpdateLength)
		{
			m_ReplyIdxStartBound = recordIdx - (int)recordIdxCount + 1;
			if (m_ReplyIdxStartBound < 0)
			{
				m_ReplyIdxStartBound += GlobalVariables.kReplayFixUpdateLength;
			}
			if (m_ReplyIdxStartBound == GlobalVariables.kReplayFixUpdateLength - 1)
			{
				m_ReplyIdxStartBound = -1;
			}
		}
		else
		{
			m_ReplyIdxStartBound = ((recordIdx != GlobalVariables.kReplayFixUpdateLength - 1) ? (recordIdx + 1) : 0);
		}
	}

	private void GreenFixedUpdate()
	{
		if (m_IsReplayRequested)
		{
			isReplaying = true;
			m_IsReplayRequested = false;
			m_ShouldStopReplay = false;
			m_IsCancelRequested = false;
			CalcReplayBounds();
			m_ReplayFloatIdx = recordIdx;
			CurReplayStep = 0f;
			PlayStartVideo();
			FreezeReplay();
			if (SlowMotionManager.Singleton != null)
			{
				SlowMotionManager.Singleton.AbortSlowMotion();
			}
		}
		else if (m_ShouldStopReplay)
		{
			m_ShouldStopReplay = false;
			m_IsReplayRequested = false;
			replayCurIdx = recordIdx;
			CurReplayStep = 0f;
			FreezeReplay();
			PlayEndVideo();
		}
		if (isReplaying)
		{
			if (m_IsCancelRequested)
			{
				m_IsCancelRequested = false;
				CurReplayStep = 0f;
				FreezeReplay();
				PlayEndVideo();
			}
			else if (!isEndVideoInProgress)
			{
				CalcReplaySteps();
			}
		}
		else if (!m_IsRecordDisabled)
		{
			recordIdx = (recordIdx + 1) % GlobalVariables.kReplayFixUpdateLength;
			recordIdxCount++;
		}
	}

	private void Update()
	{
		if (!(m_UpBorder != null) || !m_UpBorder.activeSelf)
		{
			return;
		}
		float num = float.MinValue;
		if (m_IsBorderIn)
		{
			if (m_UpBorderRect.rect.height < m_BorderHeight)
			{
				num = m_UpBorderRect.rect.height + Time.deltaTime * m_BorderAnimSpeed;
				num = ((num > m_BorderHeight) ? m_BorderHeight : num);
			}
		}
		else if (m_UpBorderRect.rect.height > 0f)
		{
			num = m_UpBorderRect.rect.height - Time.deltaTime * m_BorderAnimSpeed;
			num = ((num > 0f) ? num : 0f);
		}
		else
		{
			m_UpBorder.SetActive(value: false);
			m_BottomBorder.SetActive(value: false);
		}
		if (num >= 0f)
		{
			m_UpBorderRect.sizeDelta = new Vector2(m_BorderWidth, num);
			m_BottomBorderRect.sizeDelta = new Vector2(m_BorderWidth, num);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		GreenBehaviour.RemoveIGreenBehaviour(this);
		AssetBundleManager.UnloadAsset("replyvideo");
		AssetBundleManager.UnloadAsset("gameonvideo");
	}

	private void CalcReplaySteps()
	{
		m_ReplayFloatIdx = (m_ReplayFloatIdx + CurReplayStep) % (float)GlobalVariables.kReplayFixUpdateLength;
		if (m_ReplayFloatIdx < 0f)
		{
			m_ReplayFloatIdx += GlobalVariables.kReplayFixUpdateLength;
		}
		replayCurIdx = (int)m_ReplayFloatIdx;
		percentage = m_ReplayFloatIdx - (float)replayCurIdx;
		replayNextIdx = (replayCurIdx + 1) % GlobalVariables.kReplayFixUpdateLength;
		CurReplayStep = m_NewStep;
		if (CurReplayStep >= 0f)
		{
			if (m_ReplayFloatIdx < (float)m_ReplayIdxEndBound && m_ReplayFloatIdx + CurReplayStep >= (float)m_ReplayIdxEndBound)
			{
				m_ShouldStopReplay = true;
				replayCurIdx = recordIdx;
				replayNextIdx = recordIdx;
				percentage = 0f;
			}
		}
		else if (m_ReplayFloatIdx > (float)m_ReplyIdxStartBound && m_ReplayFloatIdx + CurReplayStep <= (float)m_ReplyIdxStartBound)
		{
			CurReplayStep = 0f;
			ResetNormalSpeed();
		}
		CalcAutoSlowReplayStep();
	}

	private void CalcAutoSlowReplayStep()
	{
		if (isAutoSlowInProgress)
		{
			float num = m_ReplayFloatIdx;
			if (num < m_AutoSlowFirstIdx)
			{
				num += (float)GlobalVariables.kReplayFixUpdateLength;
			}
			float num2 = num - m_AutoSlowFirstIdx;
			if (num2 <= 98f)
			{
				m_NewStep = 1f;
				return;
			}
			if (num2 <= 101f)
			{
				m_NewStep = 0.025f;
				return;
			}
			if (num2 <= 103f)
			{
				m_NewStep = 0.1f;
				return;
			}
			if (num2 <= 105f)
			{
				m_NewStep = 0.3f;
				return;
			}
			ResetNormalSpeed();
			isAutoSlowInProgress = false;
		}
	}

	public void Slower()
	{
		if (isReplaying && !isStartVideoInProgress && !isEndVideoInProgress)
		{
			isAutoSlowInProgress = false;
			if (m_NewStepIdx - 1 >= 0)
			{
				m_NewStepIdx--;
			}
			m_NewStep = s_validSteps[m_NewStepIdx];
		}
	}

	private void ResetNormalSpeed()
	{
		m_NewStepIdx = 4;
		m_NewStep = s_validSteps[m_NewStepIdx];
	}

	private void FreezeReplay()
	{
		m_NewStepIdx = 2;
		m_NewStep = s_validSteps[m_NewStepIdx];
	}

	public void Faster()
	{
		if (isReplaying && !isStartVideoInProgress && !isEndVideoInProgress)
		{
			isAutoSlowInProgress = false;
			if (m_NewStepIdx + 1 < s_validSteps.Length)
			{
				m_NewStepIdx++;
			}
			m_NewStep = s_validSteps[m_NewStepIdx];
		}
	}

	private void FastestSpeed()
	{
		isAutoSlowInProgress = false;
		if (isReplaying)
		{
			m_NewStepIdx = s_validSteps.Length - 1;
			m_NewStep = s_validSteps[m_NewStepIdx];
		}
	}

	public void StartAutoSlowReplay()
	{
		isAutoSlowInProgress = true;
		m_AutoSlowFirstIdx = m_ReplayFloatIdx;
	}

	public float ReplayIdxToProgress(int idx)
	{
		if (!isReplaying)
		{
			throw new InvalidOperationException("Cannot calc replay progress when replay is not running");
		}
		float num = ((idx < recordIdx) ? ((float)(idx + GlobalVariables.kReplayFixUpdateLength - recordIdx)) : ((float)(idx - recordIdx)));
		return num / (float)GlobalVariables.kReplayFixUpdateLength;
	}

	public float CurrentReplayProgress()
	{
		if (isReplaying)
		{
			if (m_IsStartVideoReady)
			{
				return ReplayIdxToProgress(replayCurIdx);
			}
			return 0f;
		}
		throw new InvalidOperationException("Cannot calc replay progress when replay is not running");
	}

	void GreenBehaviour.IGreenBehaviour.GreenEarlyFixedUpdate()
	{
	}

	void GreenBehaviour.IGreenBehaviour.GreenFixedUpdate()
	{
		GreenFixedUpdate();
	}
}
