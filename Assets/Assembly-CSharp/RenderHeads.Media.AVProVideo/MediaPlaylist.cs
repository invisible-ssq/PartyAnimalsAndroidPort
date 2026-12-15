using System;
using System.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[Serializable]
public class MediaPlaylist
{
	[Serializable]
	public class MediaItem
	{
		[SerializeField]
		public MediaPlayer.FileLocation fileLocation = MediaPlayer.FileLocation.RelativeToStreamingAssetsFolder;

		[SerializeField]
		public string filePath;

		[SerializeField]
		public bool loop = false;

		[SerializeField]
		public PlaylistMediaPlayer.StartMode startMode = PlaylistMediaPlayer.StartMode.Immediate;

		[SerializeField]
		public PlaylistMediaPlayer.ProgressMode progressMode = PlaylistMediaPlayer.ProgressMode.OnFinish;

		[SerializeField]
		public float progressTimeSeconds = 0.5f;

		[SerializeField]
		public bool autoPlay = true;

		[SerializeField]
		public StereoPacking stereoPacking = StereoPacking.None;

		[SerializeField]
		public AlphaPacking alphaPacking = AlphaPacking.None;

		[SerializeField]
		public bool isOverrideTransition = false;

		[SerializeField]
		public PlaylistMediaPlayer.Transition overrideTransition = PlaylistMediaPlayer.Transition.None;

		[SerializeField]
		public float overrideTransitionDuration = 1f;

		[SerializeField]
		public PlaylistMediaPlayer.Easing overrideTransitionEasing;
	}

	[SerializeField]
	private List<MediaItem> _items = new List<MediaItem>(8);

	public List<MediaItem> Items => _items;

	public bool HasItemAt(int index)
	{
		return index >= 0 && index < _items.Count;
	}
}
