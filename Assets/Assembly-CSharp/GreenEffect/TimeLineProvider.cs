using System;
using System.Collections.Generic;
using UnityEngine;

namespace GreenEffect;

public class TimeLineProvider
{
	public struct ProgressEvent
	{
		public float time;

		public Action callback;

		public ProgressEvent(float time, Action callback)
		{
			this.time = time;
			this.callback = callback;
		}
	}

	private class TimeAction : IUniqueElement<int>
	{
		private int m_ControlID;

		public float current;

		public float duration;

		public Action<float> callback;

		public int controllID => m_ControlID;

		public int uniqueID => m_ControlID;

		public float progress => current / duration;

		public TimeAction(int controlID, float duration, Action<float> callback)
		{
			if (duration <= 0f)
			{
				throw new ArgumentOutOfRangeException("Time Action duration must greater than 0 !");
			}
			m_ControlID = controlID;
			this.duration = duration;
			this.callback = callback;
		}
	}

	private float m_AnimationDuration;

	private bool m_isPauased = false;

	private bool m_isPlaying = false;

	private float m_currentPlayTime = 0f;

	private List<ProgressEvent> m_ProgressEventCall;

	private List<TimeAction> m_TimeActions;

	public float animationDuration
	{
		get
		{
			return m_AnimationDuration;
		}
		set
		{
			m_AnimationDuration = Mathf.Max(0.0001f, value);
		}
	}

	public bool isPlaying
	{
		get
		{
			return m_isPlaying;
		}
		private set
		{
			m_isPlaying = value;
		}
	}

	public bool isPaused
	{
		get
		{
			return m_isPauased;
		}
		private set
		{
			m_isPauased = value;
		}
	}

	public bool isFinised => m_currentPlayTime >= animationDuration;

	public float animationProgress => m_currentPlayTime / animationDuration;

	public event Action<float> onAnimationPlay = delegate
	{
	};

	public event Action onAnimationStart = delegate
	{
	};

	public event Action onAnimationPaused = delegate
	{
	};

	public event Action onAnimationContinue = delegate
	{
	};

	public event Action onAnimationFinished = delegate
	{
	};

	public event Action onAnimationStoped = delegate
	{
	};

	private TimeLineProvider()
	{
	}

	[ContextMenu("Play")]
	public void Play()
	{
		if (!isPlaying)
		{
			isPlaying = true;
			if (isFinised)
			{
				m_currentPlayTime = 0f;
			}
			this.onAnimationStart();
		}
		else if (isPaused)
		{
			isPaused = false;
			this.onAnimationContinue();
		}
	}

	[ContextMenu("Pause")]
	public void Pause()
	{
		if (isPlaying && !isPaused)
		{
			isPaused = true;
			this.onAnimationPaused();
		}
	}

	[ContextMenu("Stop")]
	public void Stop()
	{
		if (isPlaying)
		{
			isPlaying = false;
		}
		isPaused = false;
		m_currentPlayTime = 0f;
		this.onAnimationStoped();
	}

	private void OnAnimationFinished()
	{
		m_currentPlayTime = animationDuration;
		isPlaying = false;
		isPaused = false;
		this.onAnimationFinished();
	}

	public void NotifyOnWillExecuteToProgress(float notifyProgress01, Action callback)
	{
		if (m_ProgressEventCall == null)
		{
			m_ProgressEventCall = new List<ProgressEvent>();
		}
		m_ProgressEventCall.Add(new ProgressEvent(notifyProgress01 * animationDuration, callback));
	}

	public void NotifyOnWillExecuteToTime(float time, Action callback)
	{
		if (m_ProgressEventCall == null)
		{
			m_ProgressEventCall = new List<ProgressEvent>();
		}
		m_ProgressEventCall.Add(new ProgressEvent(time, callback));
	}

	private void OnAnimationPlay(float deltaTime)
	{
		if (isPaused)
		{
			return;
		}
		for (int i = 0; i < m_ProgressEventCall.Count; i++)
		{
			if (m_currentPlayTime + deltaTime > m_ProgressEventCall[i].time)
			{
				m_ProgressEventCall[i].callback();
				m_ProgressEventCall.RemoveAt(i);
			}
		}
		if (m_currentPlayTime + deltaTime > animationDuration)
		{
			m_currentPlayTime = animationDuration;
			OnAnimationFinished();
			this.onAnimationPlay(1f);
		}
		else
		{
			this.onAnimationPlay(animationProgress);
			m_currentPlayTime += deltaTime;
		}
	}

	public void Update(float deltaTime)
	{
		if (isPlaying)
		{
			OnAnimationPlay(deltaTime);
		}
		OnUpdateTemprorayAction(deltaTime);
	}

	public void StartTemproray(float timeLength, Action<float> callback, out int controlID)
	{
		controlID = -1;
		if (m_TimeActions == null)
		{
			m_TimeActions = new List<TimeAction>();
			controlID = 0;
		}
		else
		{
			controlID = m_TimeActions[m_TimeActions.Count - 1].controllID + 1;
		}
		TimeAction exists = null;
		if (m_TimeActions.TryGetExist(controlID, out exists))
		{
			Debug.LogError("Should never execute this line !");
		}
		else
		{
			exists = new TimeAction(controlID, timeLength, callback);
		}
	}

	public bool AbortTemproray(int controlID)
	{
		if (m_TimeActions == null)
		{
			m_TimeActions = new List<TimeAction>();
		}
		if (m_TimeActions.TryGetExistIndex(controlID, out var exists))
		{
			m_TimeActions.RemoveAt(exists);
			return true;
		}
		return false;
	}

	private void OnUpdateTemprorayAction(float deltaTime)
	{
		if (m_TimeActions == null)
		{
			return;
		}
		for (int i = 0; i < m_TimeActions.Count; i++)
		{
			if (m_TimeActions[i].progress > 1f)
			{
				m_TimeActions[i].current = m_TimeActions[i].duration;
				m_TimeActions[i].callback(m_TimeActions[i].progress);
				AbortTemproray(m_TimeActions[i].controllID);
				Debug.Log("Temproray Action Finished , ID: " + m_TimeActions[i].controllID);
			}
			else
			{
				m_TimeActions[i].callback(m_TimeActions[i].progress);
				m_TimeActions[i].current += deltaTime;
			}
		}
	}

	public TimeLineProvider(float animationDuration)
	{
		if (animationDuration <= 0f)
		{
			throw new ArgumentOutOfRangeException("TimelineProvider does not allow negative or zero animation duration !");
		}
		this.animationDuration = animationDuration;
		isPlaying = false;
		isPaused = false;
		m_ProgressEventCall = new List<ProgressEvent>();
	}
}
