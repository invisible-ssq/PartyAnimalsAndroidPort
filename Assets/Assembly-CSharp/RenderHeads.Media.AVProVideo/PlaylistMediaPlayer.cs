using System;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

[AddComponentMenu("AVPro Video/Playlist Media Player (BETA)", -100)]
public class PlaylistMediaPlayer : MediaPlayer, IMediaProducer
{
	public enum Transition
	{
		None,
		Fade,
		Black,
		White,
		Transparent,
		Horiz,
		Vert,
		Diag,
		MirrorH,
		MirrorV,
		MirrorD,
		ScrollV,
		ScrollH,
		Circle,
		Diamond,
		Blinds,
		Arrows,
		SlideH,
		SlideV,
		Zoom,
		RectV,
		Random
	}

	public enum PlaylistLoopMode
	{
		None,
		Loop
	}

	public enum StartMode
	{
		Immediate,
		Manual
	}

	public enum ProgressMode
	{
		OnFinish,
		BeforeFinish,
		Manual
	}

	[Serializable]
	public class Easing
	{
		public enum Preset
		{
			Step,
			Linear,
			InQuad,
			OutQuad,
			InOutQuad,
			InCubic,
			OutCubic,
			InOutCubic,
			InQuint,
			OutQuint,
			InOutQuint,
			InQuart,
			OutQuart,
			InOutQuart,
			InExpo,
			OutExpo,
			InOutExpo,
			Random,
			RandomNotStep
		}

		public Preset preset = Preset.Linear;

		public static Func<float, float> GetFunction(Preset preset)
		{
			Func<float, float> result = null;
			switch (preset)
			{
			case Preset.Step:
				result = Step;
				break;
			case Preset.Linear:
				result = Linear;
				break;
			case Preset.InQuad:
				result = InQuad;
				break;
			case Preset.OutQuad:
				result = OutQuad;
				break;
			case Preset.InOutQuad:
				result = InOutQuad;
				break;
			case Preset.InCubic:
				result = InCubic;
				break;
			case Preset.OutCubic:
				result = OutCubic;
				break;
			case Preset.InOutCubic:
				result = InOutCubic;
				break;
			case Preset.InQuint:
				result = InQuint;
				break;
			case Preset.OutQuint:
				result = OutQuint;
				break;
			case Preset.InOutQuint:
				result = InOutQuint;
				break;
			case Preset.InQuart:
				result = InQuart;
				break;
			case Preset.OutQuart:
				result = OutQuart;
				break;
			case Preset.InOutQuart:
				result = InOutQuart;
				break;
			case Preset.InExpo:
				result = InExpo;
				break;
			case Preset.OutExpo:
				result = OutExpo;
				break;
			case Preset.InOutExpo:
				result = InOutExpo;
				break;
			case Preset.Random:
				result = GetFunction((Preset)UnityEngine.Random.Range(0, 17));
				break;
			case Preset.RandomNotStep:
				result = GetFunction((Preset)UnityEngine.Random.Range(1, 17));
				break;
			}
			return result;
		}

		public static float PowerEaseIn(float t, float power)
		{
			return Mathf.Pow(t, power);
		}

		public static float PowerEaseOut(float t, float power)
		{
			return 1f - Mathf.Abs(Mathf.Pow(t - 1f, power));
		}

		public static float PowerEaseInOut(float t, float power)
		{
			if (t < 0.5f)
			{
				return PowerEaseIn(t * 2f, power) / 2f;
			}
			return PowerEaseOut(t * 2f - 1f, power) / 2f + 0.5f;
		}

		public static float Step(float t)
		{
			float result = 0f;
			if (t >= 0.5f)
			{
				result = 1f;
			}
			return result;
		}

		public static float Linear(float t)
		{
			return t;
		}

		public static float InQuad(float t)
		{
			return PowerEaseIn(t, 2f);
		}

		public static float OutQuad(float t)
		{
			return PowerEaseOut(t, 2f);
		}

		public static float InOutQuad(float t)
		{
			return PowerEaseInOut(t, 2f);
		}

		public static float InCubic(float t)
		{
			return PowerEaseIn(t, 3f);
		}

		public static float OutCubic(float t)
		{
			return PowerEaseOut(t, 3f);
		}

		public static float InOutCubic(float t)
		{
			return PowerEaseInOut(t, 3f);
		}

		public static float InQuart(float t)
		{
			return PowerEaseIn(t, 4f);
		}

		public static float OutQuart(float t)
		{
			return PowerEaseOut(t, 4f);
		}

		public static float InOutQuart(float t)
		{
			return PowerEaseInOut(t, 4f);
		}

		public static float InQuint(float t)
		{
			return PowerEaseIn(t, 5f);
		}

		public static float OutQuint(float t)
		{
			return PowerEaseOut(t, 5f);
		}

		public static float InOutQuint(float t)
		{
			return PowerEaseInOut(t, 5f);
		}

		public static float InExpo(float t)
		{
			float result = 0f;
			if (t != 0f)
			{
				result = Mathf.Pow(2f, 10f * (t - 1f));
			}
			return result;
		}

		public static float OutExpo(float t)
		{
			float result = 1f;
			if (t != 1f)
			{
				result = 0f - Mathf.Pow(2f, -10f * t) + 1f;
			}
			return result;
		}

		public static float InOutExpo(float t)
		{
			float result = 0f;
			if (t > 0f)
			{
				result = 1f;
				if (t < 1f)
				{
					t *= 2f;
					if (t < 1f)
					{
						result = 0.5f * Mathf.Pow(2f, 10f * (t - 1f));
					}
					else
					{
						t -= 1f;
						result = 0.5f * (0f - Mathf.Pow(2f, -10f * t) + 2f);
					}
				}
			}
			return result;
		}
	}

	[SerializeField]
	private MediaPlayer _playerA = null;

	[SerializeField]
	private MediaPlayer _playerB = null;

	[SerializeField]
	private bool _playlistAutoProgress = true;

	[SerializeField]
	[Tooltip("Close the video on the other MediaPlayer when it is not visible any more.  This is useful for freeing up memory and GPU decoding resources.")]
	private bool _autoCloseVideo = true;

	[SerializeField]
	private PlaylistLoopMode _playlistLoopMode = PlaylistLoopMode.None;

	[SerializeField]
	private MediaPlaylist _playlist = new MediaPlaylist();

	[SerializeField]
	[Tooltip("Pause the previously playing video. This is useful for systems that will struggle to play 2 videos at once")]
	private bool _pausePreviousOnTransition = true;

	[SerializeField]
	private Transition _nextTransition = Transition.None;

	[SerializeField]
	private float _transitionDuration = 1f;

	[SerializeField]
	private Easing _transitionEasing = null;

	private static int _propFromTex;

	private static int _propT;

	private int _playlistIndex = 0;

	private MediaPlayer _nextPlayer;

	private Shader _shader;

	private Material _material;

	private Transition _currentTransition = Transition.None;

	private string _currentTransitionName = "LERP_NONE";

	private float _currentTransitionDuration = 1f;

	private Easing.Preset _currentTransitionEasing;

	private float _textureTimer;

	private float _transitionTimer;

	private Func<float, float> _easeFunc;

	private RenderTexture _rt;

	private MediaPlaylist.MediaItem _currentItem;

	private MediaPlaylist.MediaItem _nextItem;

	public MediaPlayer CurrentPlayer
	{
		get
		{
			if (NextPlayer == _playerA)
			{
				return _playerB;
			}
			return _playerA;
		}
	}

	public MediaPlayer NextPlayer => _nextPlayer;

	public MediaPlaylist Playlist => _playlist;

	public int PlaylistIndex => _playlistIndex;

	public MediaPlaylist.MediaItem PlaylistItem
	{
		get
		{
			if (_playlist.HasItemAt(_playlistIndex))
			{
				return _playlist.Items[_playlistIndex];
			}
			return null;
		}
	}

	public PlaylistLoopMode LoopMode
	{
		get
		{
			return _playlistLoopMode;
		}
		set
		{
			_playlistLoopMode = value;
		}
	}

	public bool AutoProgress
	{
		get
		{
			return _playlistAutoProgress;
		}
		set
		{
			_playlistAutoProgress = value;
		}
	}

	public override IMediaInfo Info
	{
		get
		{
			if (CurrentPlayer != null)
			{
				return CurrentPlayer.Info;
			}
			return null;
		}
	}

	public override IMediaControl Control
	{
		get
		{
			if (CurrentPlayer != null)
			{
				return CurrentPlayer.Control;
			}
			return null;
		}
	}

	public override IMediaProducer TextureProducer
	{
		get
		{
			if (CurrentPlayer != null)
			{
				if (IsTransitioning())
				{
					return this;
				}
				return CurrentPlayer.TextureProducer;
			}
			return null;
		}
	}

	private void SwapPlayers()
	{
		if (_pausePreviousOnTransition)
		{
			CurrentPlayer.Pause();
		}
		base.Events.Invoke(this, MediaPlayerEvent.EventType.PlaylistItemChanged, ErrorCode.None);
		if (_currentTransition != 0)
		{
			Texture currentTexture = GetCurrentTexture();
			Texture nextTexture = GetNextTexture();
			if (currentTexture != null && nextTexture != null)
			{
				int num = Mathf.Max(nextTexture.width, currentTexture.width);
				int num2 = Mathf.Max(nextTexture.height, currentTexture.height);
				if (_rt != null && (_rt.width != num || _rt.height != num2))
				{
					RenderTexture.ReleaseTemporary(_rt = null);
				}
				if (_rt == null)
				{
					_rt = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Default, 1);
				}
				Graphics.Blit(currentTexture, _rt);
				_material.SetTexture(_propFromTex, currentTexture);
				_easeFunc = Easing.GetFunction(_currentTransitionEasing);
				_transitionTimer = 0f;
			}
			else
			{
				_transitionTimer = _currentTransitionDuration;
				if (_autoCloseVideo)
				{
					CurrentPlayer.CloseVideo();
				}
			}
		}
		if (NextPlayer == _playerA)
		{
			_nextPlayer = _playerB;
		}
		else
		{
			_nextPlayer = _playerA;
		}
		_currentItem = _nextItem;
		_nextItem = null;
	}

	private Texture GetCurrentTexture()
	{
		if (CurrentPlayer != null && CurrentPlayer.TextureProducer != null)
		{
			return CurrentPlayer.TextureProducer.GetTexture();
		}
		return null;
	}

	private Texture GetNextTexture()
	{
		if (_nextPlayer != null && _nextPlayer.TextureProducer != null)
		{
			return _nextPlayer.TextureProducer.GetTexture();
		}
		return null;
	}

	private void Awake()
	{
		_nextPlayer = _playerA;
		_shader = Shader.Find("AVProVideo/Helper/Transition");
		_material = new Material(_shader);
		_propFromTex = Shader.PropertyToID("_FromTex");
		_propT = Shader.PropertyToID("_Fade");
		_easeFunc = Easing.GetFunction(_transitionEasing.preset);
	}

	protected override void OnDestroy()
	{
		if (_rt != null)
		{
			RenderTexture.ReleaseTemporary(_rt);
			_rt = null;
		}
		if (_material != null)
		{
			UnityEngine.Object.Destroy(_material);
			_material = null;
		}
		base.OnDestroy();
	}

	private void Start()
	{
		if ((bool)CurrentPlayer)
		{
			CurrentPlayer.Events.AddListener(OnVideoEvent);
			if ((bool)NextPlayer)
			{
				NextPlayer.Events.AddListener(OnVideoEvent);
			}
		}
		JumpToItem(0);
	}

	public void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
	{
		if (mp == CurrentPlayer)
		{
			base.Events.Invoke(mp, et, errorCode);
		}
		switch (et)
		{
		case MediaPlayerEvent.EventType.FirstFrameReady:
			if (mp == NextPlayer)
			{
				SwapPlayers();
				base.Events.Invoke(mp, et, errorCode);
			}
			break;
		case MediaPlayerEvent.EventType.FinishedPlaying:
			if (_playlistAutoProgress && mp == CurrentPlayer && _currentItem.progressMode == ProgressMode.OnFinish)
			{
				NextItem();
			}
			break;
		}
	}

	public bool PrevItem()
	{
		return JumpToItem(_playlistIndex - 1);
	}

	public bool NextItem()
	{
		bool flag = JumpToItem(_playlistIndex + 1);
		if (!flag)
		{
			base.Events.Invoke(this, MediaPlayerEvent.EventType.PlaylistFinished, ErrorCode.None);
		}
		return flag;
	}

	public bool CanJumpToItem(int index)
	{
		if (_playlistLoopMode == PlaylistLoopMode.Loop && _playlist.Items.Count > 0)
		{
			index %= _playlist.Items.Count;
			if (index < 0)
			{
				index += _playlist.Items.Count;
			}
		}
		return _playlist.HasItemAt(index);
	}

	public bool JumpToItem(int index)
	{
		if (_playlistLoopMode == PlaylistLoopMode.Loop && _playlist.Items.Count > 0)
		{
			index %= _playlist.Items.Count;
			if (index < 0)
			{
				index += _playlist.Items.Count;
			}
		}
		if (_playlist.HasItemAt(index))
		{
			_playlistIndex = index;
			_nextItem = _playlist.Items[_playlistIndex];
			OpenVideoFile(_nextItem);
			return true;
		}
		return false;
	}

	public void OpenVideoFile(MediaPlaylist.MediaItem mediaItem)
	{
		bool flag = false;
		if (NextPlayer.m_VideoPath == mediaItem.filePath && NextPlayer.m_VideoLocation == mediaItem.fileLocation)
		{
			flag = true;
		}
		if (mediaItem.isOverrideTransition)
		{
			SetTransition(mediaItem.overrideTransition, mediaItem.overrideTransitionDuration, mediaItem.overrideTransitionEasing.preset);
		}
		else
		{
			SetTransition(_nextTransition, _transitionDuration, _transitionEasing.preset);
		}
		m_Loop = (NextPlayer.m_Loop = mediaItem.loop);
		m_AutoStart = (NextPlayer.m_AutoStart = mediaItem.autoPlay);
		m_VideoLocation = (NextPlayer.m_VideoLocation = mediaItem.fileLocation);
		m_VideoPath = (NextPlayer.m_VideoPath = mediaItem.filePath);
		m_StereoPacking = (NextPlayer.m_StereoPacking = mediaItem.stereoPacking);
		m_AlphaPacking = (NextPlayer.m_AlphaPacking = mediaItem.alphaPacking);
		if (flag)
		{
			NextPlayer.Rewind(pause: false);
			if (_nextItem.startMode == StartMode.Immediate)
			{
				NextPlayer.Play();
			}
			SwapPlayers();
		}
		else if (string.IsNullOrEmpty(NextPlayer.m_VideoPath))
		{
			NextPlayer.CloseVideo();
		}
		else
		{
			NextPlayer.OpenVideoFromFile(NextPlayer.m_VideoLocation, NextPlayer.m_VideoPath, _nextItem.startMode == StartMode.Immediate);
		}
	}

	private bool IsTransitioning()
	{
		if (_rt != null && _transitionTimer < _currentTransitionDuration && _currentTransition != 0)
		{
			return true;
		}
		return false;
	}

	private void SetTransition(Transition transition, float duration, Easing.Preset easing)
	{
		if (transition == Transition.Random)
		{
			transition = (Transition)UnityEngine.Random.Range(0, 21);
		}
		if (transition != _currentTransition)
		{
			if (!string.IsNullOrEmpty(_currentTransitionName))
			{
				_material.DisableKeyword(_currentTransitionName);
			}
			_currentTransition = transition;
			_currentTransitionName = GetTransitionName(transition);
			_material.EnableKeyword(_currentTransitionName);
		}
		_currentTransitionDuration = duration;
		_currentTransitionEasing = easing;
	}

	protected override void Update()
	{
		if (IsTransitioning())
		{
			_transitionTimer += Time.deltaTime;
			float num = _easeFunc(Mathf.Clamp01(_transitionTimer / _currentTransitionDuration));
			NextPlayer.Control.SetVolume(1f - num);
			CurrentPlayer.Control.SetVolume(num);
			_material.SetFloat(_propT, num);
			_rt.DiscardContents();
			Graphics.Blit(GetCurrentTexture(), _rt, _material);
			if (!IsTransitioning())
			{
				if (_autoCloseVideo)
				{
					if (NextPlayer != null)
					{
						NextPlayer.m_VideoPath = string.Empty;
						NextPlayer.CloseVideo();
					}
				}
				else if (!_pausePreviousOnTransition && NextPlayer != null && NextPlayer.Control.IsPlaying())
				{
					NextPlayer.Pause();
				}
			}
		}
		else if (_playlistAutoProgress && _nextItem == null && _currentItem != null && _currentItem.progressMode == ProgressMode.BeforeFinish && Control != null && Control.GetCurrentTimeMs() >= Info.GetDurationMs() - _currentItem.progressTimeSeconds * 1000f)
		{
			NextItem();
		}
		base.Update();
	}

	public Texture GetTexture(int index = 0)
	{
		return _rt;
	}

	public int GetTextureCount()
	{
		return CurrentPlayer.TextureProducer.GetTextureCount();
	}

	public int GetTextureFrameCount()
	{
		return CurrentPlayer.TextureProducer.GetTextureFrameCount();
	}

	public bool SupportsTextureFrameCount()
	{
		return CurrentPlayer.TextureProducer.SupportsTextureFrameCount();
	}

	public long GetTextureTimeStamp()
	{
		return CurrentPlayer.TextureProducer.GetTextureTimeStamp();
	}

	public bool RequiresVerticalFlip()
	{
		return CurrentPlayer.TextureProducer.RequiresVerticalFlip();
	}

	public Matrix4x4 GetYpCbCrTransform()
	{
		return CurrentPlayer.TextureProducer.GetYpCbCrTransform();
	}

	private static string GetTransitionName(Transition transition)
	{
		return transition switch
		{
			Transition.None => "LERP_NONE", 
			Transition.Fade => "LERP_FADE", 
			Transition.Black => "LERP_BLACK", 
			Transition.White => "LERP_WHITE", 
			Transition.Transparent => "LERP_TRANSP", 
			Transition.Horiz => "LERP_HORIZ", 
			Transition.Vert => "LERP_VERT", 
			Transition.Diag => "LERP_DIAG", 
			Transition.MirrorH => "LERP_HORIZ_MIRROR", 
			Transition.MirrorV => "LERP_VERT_MIRROR", 
			Transition.MirrorD => "LERP_DIAG_MIRROR", 
			Transition.ScrollV => "LERP_SCROLL_VERT", 
			Transition.ScrollH => "LERP_SCROLL_HORIZ", 
			Transition.Circle => "LERP_CIRCLE", 
			Transition.Diamond => "LERP_DIAMOND", 
			Transition.Blinds => "LERP_BLINDS", 
			Transition.Arrows => "LERP_ARROW", 
			Transition.SlideH => "LERP_SLIDE_HORIZ", 
			Transition.SlideV => "LERP_SLIDE_VERT", 
			Transition.Zoom => "LERP_ZOOM_FADE", 
			Transition.RectV => "LERP_RECTS_VERT", 
			_ => string.Empty, 
		};
	}
}
