using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace RenderHeads.Media.AVProVideo;

[Serializable]
public class MediaPlayerEvent : UnityEvent<MediaPlayer, MediaPlayerEvent.EventType, ErrorCode>
{
	public enum EventType
	{
		MetaDataReady,
		ReadyToPlay,
		Started,
		FirstFrameReady,
		FinishedPlaying,
		Closing,
		Error,
		SubtitleChange,
		Stalled,
		Unstalled,
		ResolutionChanged,
		StartedSeeking,
		FinishedSeeking,
		StartedBuffering,
		FinishedBuffering,
		PropertiesChanged,
		PlaylistItemChanged,
		PlaylistFinished
	}

	private List<UnityAction<MediaPlayer, EventType, ErrorCode>> _listeners = new List<UnityAction<MediaPlayer, EventType, ErrorCode>>(4);

	public bool HasListeners()
	{
		return _listeners.Count > 0 || GetPersistentEventCount() > 0;
	}

	public new void AddListener(UnityAction<MediaPlayer, EventType, ErrorCode> call)
	{
		if (!_listeners.Contains(call))
		{
			_listeners.Add(call);
			base.AddListener(call);
		}
	}

	public new void RemoveListener(UnityAction<MediaPlayer, EventType, ErrorCode> call)
	{
		int num = _listeners.IndexOf(call);
		if (num >= 0)
		{
			_listeners.RemoveAt(num);
			base.RemoveListener(call);
		}
	}

	public new void RemoveAllListeners()
	{
		_listeners.Clear();
		base.RemoveAllListeners();
	}
}
