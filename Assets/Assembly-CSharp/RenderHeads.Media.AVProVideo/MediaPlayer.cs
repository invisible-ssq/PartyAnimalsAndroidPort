using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace RenderHeads.Media.AVProVideo;

[AddComponentMenu("AVPro Video/Media Player", -100)]
[HelpURL("http://renderheads.com/products/avpro-video/")]
public class MediaPlayer : MonoBehaviour
{
	[Serializable]
	public class Setup
	{
		public bool persistent;
	}

	public enum FileLocation
	{
		AbsolutePathOrURL,
		RelativeToProjectFolder,
		RelativeToStreamingAssetsFolder,
		RelativeToDataFolder,
		RelativeToPersistentDataFolder
	}

	[Serializable]
	public class PlatformOptions
	{
		[Serializable]
		public struct HTTPHeader
		{
			public string header;

			public string value;

			public HTTPHeader(string header, string value)
			{
				this.header = header;
				this.value = value;
			}
		}

		private enum ParseJSONHeadersState
		{
			Begin,
			FindKey,
			ReadKey,
			FindColon,
			FindValue,
			ReadValue,
			FindComma,
			Finished,
			Failed
		}

		public bool overridePath = false;

		public FileLocation pathLocation = FileLocation.RelativeToStreamingAssetsFolder;

		public string path;

		public virtual bool IsModified()
		{
			return overridePath;
		}

		public virtual string GetKeyServerURL()
		{
			return null;
		}

		public virtual string GetKeyServerAuthToken()
		{
			return null;
		}

		public virtual string GetDecryptionKey()
		{
			return null;
		}

		protected static string StringAsJsonString(string str)
		{
			StringBuilder stringBuilder = null;
			for (int i = 0; i < str.Length; i++)
			{
				switch (str[i])
				{
				case '"':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\\"");
					break;
				case '\\':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\\\");
					break;
				case '/':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\/");
					break;
				case '\b':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\b");
					break;
				case '\f':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\f");
					break;
				case '\n':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\n");
					break;
				case '\r':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\r");
					break;
				case '\t':
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder(str.Substring(0, i));
					}
					stringBuilder.Append("\\t");
					break;
				default:
					stringBuilder?.Append(str[i]);
					break;
				}
			}
			if (stringBuilder != null)
			{
				return stringBuilder.ToString();
			}
			return str;
		}

		protected static List<HTTPHeader> ParseJsonHTTPHeadersIntoHTTPHeaderList(string httpHeaderJson)
		{
			ParseJSONHeadersState parseJSONHeadersState = ParseJSONHeadersState.Begin;
			int num = 0;
			string header = null;
			string text = null;
			List<HTTPHeader> list = new List<HTTPHeader>();
			char c = '\0';
			char c2 = c;
			for (int i = 0; i < httpHeaderJson.Length; i++)
			{
				if (parseJSONHeadersState == ParseJSONHeadersState.Finished)
				{
					break;
				}
				if (parseJSONHeadersState == ParseJSONHeadersState.Failed)
				{
					break;
				}
				c2 = c;
				c = httpHeaderJson[i];
				switch (parseJSONHeadersState)
				{
				case ParseJSONHeadersState.Begin:
					if (!char.IsWhiteSpace(c))
					{
						parseJSONHeadersState = ((c == '{') ? ParseJSONHeadersState.FindKey : ParseJSONHeadersState.Failed);
					}
					break;
				case ParseJSONHeadersState.FindKey:
					if (!char.IsWhiteSpace(c))
					{
						switch (c)
						{
						case '"':
							parseJSONHeadersState = ParseJSONHeadersState.ReadKey;
							num = i + 1;
							break;
						case '}':
							parseJSONHeadersState = ParseJSONHeadersState.Finished;
							break;
						default:
							parseJSONHeadersState = ParseJSONHeadersState.Failed;
							break;
						}
					}
					break;
				case ParseJSONHeadersState.ReadKey:
					if (c == '"' && c2 != '\\')
					{
						header = httpHeaderJson.Substring(num, i - num);
						parseJSONHeadersState = ParseJSONHeadersState.FindColon;
					}
					break;
				case ParseJSONHeadersState.FindColon:
					if (!char.IsWhiteSpace(c))
					{
						parseJSONHeadersState = ((c != ':') ? ParseJSONHeadersState.Failed : ParseJSONHeadersState.FindValue);
					}
					break;
				case ParseJSONHeadersState.FindValue:
					if (!char.IsWhiteSpace(c))
					{
						if (c == '"')
						{
							parseJSONHeadersState = ParseJSONHeadersState.ReadValue;
							num = i + 1;
						}
						else
						{
							parseJSONHeadersState = ParseJSONHeadersState.Failed;
						}
					}
					break;
				case ParseJSONHeadersState.ReadValue:
					if (c == '"' && c2 != '\\')
					{
						text = httpHeaderJson.Substring(num, i - num);
						list.Add(new HTTPHeader(header, text));
						parseJSONHeadersState = ParseJSONHeadersState.FindComma;
					}
					break;
				case ParseJSONHeadersState.FindComma:
					if (!char.IsWhiteSpace(c))
					{
						switch (c)
						{
						case ',':
							parseJSONHeadersState = ParseJSONHeadersState.FindKey;
							break;
						case '}':
							parseJSONHeadersState = ParseJSONHeadersState.Finished;
							break;
						}
					}
					break;
				}
			}
			if (parseJSONHeadersState == ParseJSONHeadersState.Finished)
			{
				return list;
			}
			Debug.LogWarning("Failed to convert HTTP headers from Json, you will need to do this manually.");
			return null;
		}
	}

	[Serializable]
	public class OptionsWindows : PlatformOptions
	{
		public Windows.VideoApi videoApi = Windows.VideoApi.MediaFoundation;

		public bool useHardwareDecoding = true;

		public bool useUnityAudio = false;

		public bool forceAudioResample = true;

		public bool useTextureMips = false;

		public bool hintAlphaChannel = false;

		public bool useLowLatency = false;

		public string forceAudioOutputDeviceName = string.Empty;

		public List<string> preferredFilters = new List<string>();

		public bool enableAudio360 = false;

		public Audio360ChannelMode audio360ChannelMode = Audio360ChannelMode.TBE_8_2;

		public override bool IsModified()
		{
			return base.IsModified() || !useHardwareDecoding || useTextureMips || hintAlphaChannel || useLowLatency || useUnityAudio || videoApi != 0 || !forceAudioResample || enableAudio360 || audio360ChannelMode != 0 || !string.IsNullOrEmpty(forceAudioOutputDeviceName) || preferredFilters.Count != 0;
		}
	}

	[Serializable]
	public class OptionsApple : PlatformOptions, ISerializationCallbackReceiver
	{
		public enum AudioMode
		{
			SystemDirect,
			Unity
		}

		public AudioMode audioMode = AudioMode.SystemDirect;

		public List<HTTPHeader> httpHeaders = new List<HTTPHeader>();

		[SerializeField]
		[Multiline]
		private string httpHeaderJson = null;

		public string keyServerURLOverride = null;

		public string keyServerAuthToken = null;

		[Multiline]
		public string base64EncodedKeyBlob = null;

		public string GetHTTPHeadersAsJSON()
		{
			if (httpHeaders.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int index = 0;
				stringBuilder.Append("{");
				stringBuilder.AppendFormat("\"{0}\":\"{1}\"", PlatformOptions.StringAsJsonString(httpHeaders[index].header), PlatformOptions.StringAsJsonString(httpHeaders[index].value));
				for (index = 1; index < httpHeaders.Count; index++)
				{
					stringBuilder.AppendFormat(",\"{0}\":\"{1}\"", PlatformOptions.StringAsJsonString(httpHeaders[index].header), PlatformOptions.StringAsJsonString(httpHeaders[index].value));
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
			return httpHeaderJson;
		}

		public override bool IsModified()
		{
			return base.IsModified() || audioMode != 0 || (httpHeaders != null && httpHeaders.Count > 0) || !string.IsNullOrEmpty(httpHeaderJson) || !string.IsNullOrEmpty(keyServerURLOverride) || !string.IsNullOrEmpty(keyServerAuthToken) || !string.IsNullOrEmpty(base64EncodedKeyBlob);
		}

		public override string GetKeyServerURL()
		{
			return keyServerURLOverride;
		}

		public override string GetKeyServerAuthToken()
		{
			return keyServerAuthToken;
		}

		public override string GetDecryptionKey()
		{
			return base64EncodedKeyBlob;
		}

		public void OnBeforeSerialize()
		{
			if (httpHeaders != null && httpHeaders.Count > 0 && httpHeaderJson.Length > 0)
			{
				httpHeaderJson = null;
			}
		}

		public void OnAfterDeserialize()
		{
			if (httpHeaderJson != null && httpHeaderJson.Length != 0)
			{
				httpHeaders = PlatformOptions.ParseJsonHTTPHeadersIntoHTTPHeaderList(httpHeaderJson);
				if (httpHeaders != null)
				{
					httpHeaderJson = null;
				}
			}
		}
	}

	[Serializable]
	public class OptionsMacOSX : OptionsApple
	{
	}

	[Serializable]
	public class OptionsIOS : OptionsApple
	{
		public bool useYpCbCr420Textures = true;

		public bool resumePlaybackOnAudioSessionRouteChange = false;

		public override bool IsModified()
		{
			return base.IsModified() || !useYpCbCr420Textures || resumePlaybackOnAudioSessionRouteChange;
		}
	}

	[Serializable]
	public class OptionsTVOS : OptionsIOS
	{
	}

	[Serializable]
	public class OptionsAndroid : PlatformOptions, ISerializationCallbackReceiver
	{
		public Android.VideoApi videoApi = Android.VideoApi.ExoPlayer;

		public bool useFastOesPath = false;

		public bool showPosterFrame = false;

		public bool enableAudio360 = false;

		public Audio360ChannelMode audio360ChannelMode = Audio360ChannelMode.TBE_8_2;

		public bool preferSoftwareDecoder = false;

		public List<HTTPHeader> httpHeaders = new List<HTTPHeader>();

		[SerializeField]
		[Multiline]
		private string httpHeaderJson = null;

		[SerializeField]
		[Tooltip("Byte offset into the file where the media file is located.  This is useful when hiding or packing media files within another file.")]
		public int fileOffset = 0;

		public string GetHTTPHeadersAsJSON()
		{
			if (httpHeaders.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int index = 0;
				stringBuilder.Append("{");
				stringBuilder.AppendFormat("\"{0}\":\"{1}\"", PlatformOptions.StringAsJsonString(httpHeaders[index].header), PlatformOptions.StringAsJsonString(httpHeaders[index].value));
				for (index = 1; index < httpHeaders.Count; index++)
				{
					stringBuilder.AppendFormat(",\"{0}\":\"{1}\"", PlatformOptions.StringAsJsonString(httpHeaders[index].header), PlatformOptions.StringAsJsonString(httpHeaders[index].value));
				}
				stringBuilder.Append("}");
				return stringBuilder.ToString();
			}
			return httpHeaderJson;
		}

		public override bool IsModified()
		{
			return base.IsModified() || fileOffset != 0 || useFastOesPath || showPosterFrame || videoApi != Android.VideoApi.ExoPlayer || (httpHeaders != null && httpHeaders.Count > 0) || enableAudio360 || audio360ChannelMode != 0 || preferSoftwareDecoder;
		}

		public void OnBeforeSerialize()
		{
			if (httpHeaders != null && httpHeaders.Count > 0 && httpHeaderJson.Length > 0)
			{
				httpHeaderJson = null;
			}
		}

		public void OnAfterDeserialize()
		{
			if (httpHeaderJson != null && httpHeaderJson.Length != 0)
			{
				httpHeaders = PlatformOptions.ParseJsonHTTPHeadersIntoHTTPHeaderList(httpHeaderJson);
				if (httpHeaders != null)
				{
					httpHeaderJson = null;
				}
			}
		}
	}

	[Serializable]
	public class OptionsWindowsPhone : PlatformOptions
	{
		public bool useHardwareDecoding = true;

		public bool useUnityAudio = false;

		public bool forceAudioResample = true;

		public bool useTextureMips = false;

		public bool useLowLatency = false;

		public override bool IsModified()
		{
			return base.IsModified() || !useHardwareDecoding || useTextureMips || useLowLatency || useUnityAudio || !forceAudioResample;
		}
	}

	[Serializable]
	public class OptionsWindowsUWP : PlatformOptions
	{
		public bool useHardwareDecoding = true;

		public bool useUnityAudio = false;

		public bool forceAudioResample = true;

		public bool useTextureMips = false;

		public bool useLowLatency = false;

		public override bool IsModified()
		{
			return base.IsModified() || !useHardwareDecoding || useTextureMips || useLowLatency || useUnityAudio || !forceAudioResample;
		}
	}

	[Serializable]
	public class OptionsWebGL : PlatformOptions
	{
		public WebGL.ExternalLibrary externalLibrary = WebGL.ExternalLibrary.None;

		public bool useTextureMips = false;

		public override bool IsModified()
		{
			return base.IsModified() || externalLibrary != 0 || useTextureMips;
		}
	}

	[Serializable]
	public class OptionsPS4 : PlatformOptions
	{
	}

	public delegate void ProcessExtractedFrame(Texture2D extractedFrame);

	public FileLocation m_VideoLocation = FileLocation.RelativeToStreamingAssetsFolder;

	public string m_VideoPath;

	public bool m_AutoOpen = true;

	public bool m_AutoStart = true;

	public bool m_Loop = false;

	[Range(0f, 1f)]
	public float m_Volume = 1f;

	[SerializeField]
	[Range(-1f, 1f)]
	private float m_Balance = 0f;

	public bool m_Muted = false;

	[SerializeField]
	[Range(-4f, 4f)]
	public float m_PlaybackRate = 1f;

	public bool m_Resample = false;

	public Resampler.ResampleMode m_ResampleMode = Resampler.ResampleMode.POINT;

	[Range(3f, 10f)]
	public int m_ResampleBufferSize = 5;

	private Resampler m_Resampler = null;

	[SerializeField]
	private bool m_Persistent = false;

	[SerializeField]
	private VideoMapping m_videoMapping = VideoMapping.Unknown;

	public StereoPacking m_StereoPacking = StereoPacking.None;

	public AlphaPacking m_AlphaPacking = AlphaPacking.None;

	public bool m_DisplayDebugStereoColorTint = false;

	public FilterMode m_FilterMode = FilterMode.Bilinear;

	public TextureWrapMode m_WrapMode = TextureWrapMode.Clamp;

	[Range(0f, 16f)]
	public int m_AnisoLevel = 0;

	[SerializeField]
	private bool m_LoadSubtitles;

	[SerializeField]
	private FileLocation m_SubtitleLocation = FileLocation.RelativeToStreamingAssetsFolder;

	private FileLocation m_queueSubtitleLocation;

	[SerializeField]
	private string m_SubtitlePath;

	private string m_queueSubtitlePath;

	private Coroutine m_loadSubtitlesRoutine;

	[SerializeField]
	private Transform m_AudioHeadTransform;

	[SerializeField]
	private bool m_AudioFocusEnabled;

	[SerializeField]
	private Transform m_AudioFocusTransform;

	[SerializeField]
	[Range(40f, 120f)]
	private float m_AudioFocusWidthDegrees = 90f;

	[SerializeField]
	[Range(-24f, 0f)]
	private float m_AudioFocusOffLevelDB = 0f;

	[SerializeField]
	private MediaPlayerEvent m_events = null;

	[SerializeField]
	private int m_eventMask = -1;

	[SerializeField]
	private FileFormat m_forceFileFormat = FileFormat.Unknown;

	[SerializeField]
	private bool _pauseMediaOnAppPause = true;

	[SerializeField]
	private bool _playMediaOnAppUnpause = true;

	private IMediaControl m_Control;

	private IMediaProducer m_Texture;

	private IMediaInfo m_Info;

	private IMediaPlayer m_Player;

	private IMediaSubtitles m_Subtitles;

	private IDisposable m_Dispose;

	private bool m_VideoOpened = false;

	private bool m_AutoStartTriggered = false;

	private bool m_WasPlayingOnPause = false;

	private Coroutine _renderingCoroutine = null;

	private static bool s_GlobalStartup = false;

	private bool m_EventFired_ReadyToPlay = false;

	private bool m_EventFired_Started = false;

	private bool m_EventFired_FirstFrameReady = false;

	private bool m_EventFired_FinishedPlaying = false;

	private bool m_EventFired_MetaDataReady = false;

	private bool m_EventState_PlaybackStalled = false;

	private bool m_EventState_PlaybackBuffering = false;

	private bool m_EventState_PlaybackSeeking = false;

	private int m_EventState_PreviousWidth = 0;

	private int m_EventState_PreviousHeight = 0;

	private int m_previousSubtitleIndex = -1;

	private static Camera m_DummyCamera = null;

	private bool m_FinishedFrameOpenCheck = false;

	[SerializeField]
	private uint m_sourceSampleRate = 0u;

	[SerializeField]
	private uint m_sourceChannels = 0u;

	[SerializeField]
	private bool m_manuallySetAudioSourceProperties = false;

	[SerializeField]
	private OptionsWindows _optionsWindows = new OptionsWindows();

	[SerializeField]
	private OptionsMacOSX _optionsMacOSX = new OptionsMacOSX();

	[SerializeField]
	private OptionsIOS _optionsIOS = new OptionsIOS();

	[SerializeField]
	private OptionsTVOS _optionsTVOS = new OptionsTVOS();

	[SerializeField]
	private OptionsAndroid _optionsAndroid = new OptionsAndroid();

	[SerializeField]
	private OptionsWindowsPhone _optionsWindowsPhone = new OptionsWindowsPhone();

	[SerializeField]
	private OptionsWindowsUWP _optionsWindowsUWP = new OptionsWindowsUWP();

	[SerializeField]
	private OptionsWebGL _optionsWebGL = new OptionsWebGL();

	[SerializeField]
	private OptionsPS4 _optionsPS4 = new OptionsPS4();

	public Resampler FrameResampler => m_Resampler;

	public bool Persistent
	{
		get
		{
			return m_Persistent;
		}
		set
		{
			m_Persistent = value;
		}
	}

	public VideoMapping VideoLayoutMapping
	{
		get
		{
			return m_videoMapping;
		}
		set
		{
			m_videoMapping = value;
		}
	}

	public virtual IMediaInfo Info => m_Info;

	public virtual IMediaControl Control => m_Control;

	public virtual IMediaPlayer Player => m_Player;

	public virtual IMediaProducer TextureProducer => m_Texture;

	public virtual IMediaSubtitles Subtitles => m_Subtitles;

	public MediaPlayerEvent Events
	{
		get
		{
			if (m_events == null)
			{
				m_events = new MediaPlayerEvent();
			}
			return m_events;
		}
	}

	public bool VideoOpened => m_VideoOpened;

	public bool PauseMediaOnAppPause
	{
		get
		{
			return _pauseMediaOnAppPause;
		}
		set
		{
			_pauseMediaOnAppPause = value;
		}
	}

	public bool PlayMediaOnAppUnpause
	{
		get
		{
			return _playMediaOnAppUnpause;
		}
		set
		{
			_playMediaOnAppUnpause = value;
		}
	}

	public FileFormat ForceFileFormat
	{
		get
		{
			return m_forceFileFormat;
		}
		set
		{
			m_forceFileFormat = value;
		}
	}

	public Transform AudioHeadTransform
	{
		get
		{
			return m_AudioHeadTransform;
		}
		set
		{
			m_AudioHeadTransform = value;
		}
	}

	public bool AudioFocusEnabled
	{
		get
		{
			return m_AudioFocusEnabled;
		}
		set
		{
			m_AudioFocusEnabled = value;
		}
	}

	public float AudioFocusOffLevelDB
	{
		get
		{
			return m_AudioFocusOffLevelDB;
		}
		set
		{
			m_AudioFocusOffLevelDB = value;
		}
	}

	public float AudioFocusWidthDegrees
	{
		get
		{
			return m_AudioFocusWidthDegrees;
		}
		set
		{
			m_AudioFocusWidthDegrees = value;
		}
	}

	public Transform AudioFocusTransform
	{
		get
		{
			return m_AudioFocusTransform;
		}
		set
		{
			m_AudioFocusTransform = value;
		}
	}

	public OptionsWindows PlatformOptionsWindows => _optionsWindows;

	public OptionsMacOSX PlatformOptionsMacOSX => _optionsMacOSX;

	public OptionsIOS PlatformOptionsIOS => _optionsIOS;

	public OptionsTVOS PlatformOptionsTVOS => _optionsTVOS;

	public OptionsAndroid PlatformOptionsAndroid => _optionsAndroid;

	public OptionsWindowsPhone PlatformOptionsWindowsPhone => _optionsWindowsPhone;

	public OptionsWindowsUWP PlatformOptionsWindowsUWP => _optionsWindowsUWP;

	public OptionsWebGL PlatformOptionsWebGL => _optionsWebGL;

	public OptionsPS4 PlatformOptionsPS4 => _optionsPS4;

	public bool SubtitlesEnabled => m_LoadSubtitles;

	public string SubtitlePath => m_SubtitlePath;

	public FileLocation SubtitleLocation => m_SubtitleLocation;

	private void Awake()
	{
		if (m_Persistent)
		{
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	protected void Initialise()
	{
		BaseMediaPlayer baseMediaPlayer = CreatePlatformMediaPlayer();
		if (baseMediaPlayer != null)
		{
			m_Control = baseMediaPlayer;
			m_Texture = baseMediaPlayer;
			m_Info = baseMediaPlayer;
			m_Player = baseMediaPlayer;
			m_Subtitles = baseMediaPlayer;
			m_Dispose = baseMediaPlayer;
			if (!s_GlobalStartup)
			{
				Helper.LogInfo(string.Format("Initialising AVPro Video (script v{0} plugin v{1}) on {2}/{3} (MT {4}) on {5} {6}", "1.11.4", baseMediaPlayer.GetVersion(), SystemInfo.graphicsDeviceName, SystemInfo.graphicsDeviceVersion, SystemInfo.graphicsMultiThreaded, Application.platform, SystemInfo.operatingSystem));
				s_GlobalStartup = true;
			}
		}
	}

	private void Start()
	{
		if (m_Control == null)
		{
			Initialise();
		}
		if (m_Control == null)
		{
			return;
		}
		if (m_AutoOpen)
		{
			OpenVideoFromFile();
			if (m_LoadSubtitles && m_Subtitles != null && !string.IsNullOrEmpty(m_SubtitlePath))
			{
				EnableSubtitles(m_SubtitleLocation, m_SubtitlePath);
			}
		}
		StartRenderCoroutine();
	}

	public bool OpenVideoFromFile(FileLocation location, string path, bool autoPlay = true)
	{
		m_VideoLocation = location;
		m_VideoPath = path;
		m_AutoStart = autoPlay;
		if (m_Control == null)
		{
			m_AutoOpen = false;
			Initialise();
		}
		return OpenVideoFromFile();
	}

	public bool OpenVideoFromBuffer(byte[] buffer, bool autoPlay = true)
	{
		m_VideoLocation = FileLocation.AbsolutePathOrURL;
		m_VideoPath = "buffer";
		m_AutoStart = autoPlay;
		if (m_Control == null)
		{
			Initialise();
		}
		return OpenVideoFromBufferInternal(buffer);
	}

	public bool StartOpenChunkedVideoFromBuffer(ulong length, bool autoPlay = true)
	{
		m_VideoLocation = FileLocation.AbsolutePathOrURL;
		m_VideoPath = "buffer";
		m_AutoStart = autoPlay;
		if (m_Control == null)
		{
			Initialise();
		}
		return StartOpenVideoFromBufferInternal(length);
	}

	public bool AddChunkToVideoBuffer(byte[] chunk, ulong offset, ulong chunkSize)
	{
		return AddChunkToBufferInternal(chunk, offset, chunkSize);
	}

	public bool EndOpenChunkedVideoFromBuffer()
	{
		return EndOpenVideoFromBufferInternal();
	}

	public bool EnableSubtitles(FileLocation fileLocation, string filePath)
	{
		bool result = false;
		if (m_Subtitles != null)
		{
			if (!string.IsNullOrEmpty(filePath))
			{
				string platformFilePath = GetPlatformFilePath(GetPlatform(), ref filePath, ref fileLocation);
				bool flag = true;
				if (platformFilePath.Contains("://"))
				{
					flag = false;
				}
				if (flag && !File.Exists(platformFilePath))
				{
					Debug.LogError("[AVProVideo] Subtitle file not found: " + platformFilePath, this);
				}
				else
				{
					Helper.LogInfo("Opening subtitles " + platformFilePath, this);
					m_previousSubtitleIndex = -1;
					try
					{
						if (platformFilePath.Contains("://"))
						{
							if (m_loadSubtitlesRoutine != null)
							{
								StopCoroutine(m_loadSubtitlesRoutine);
								m_loadSubtitlesRoutine = null;
							}
							m_loadSubtitlesRoutine = StartCoroutine(LoadSubtitlesCoroutine(platformFilePath, fileLocation, filePath));
						}
						else
						{
							string data = File.ReadAllText(platformFilePath);
							if (m_Subtitles.LoadSubtitlesSRT(data))
							{
								m_SubtitleLocation = fileLocation;
								m_SubtitlePath = filePath;
								m_LoadSubtitles = false;
								result = true;
							}
							else
							{
								Debug.LogError("[AVProVideo] Failed to load subtitles" + platformFilePath, this);
							}
						}
					}
					catch (Exception exception)
					{
						Debug.LogError("[AVProVideo] Failed to load subtitles " + platformFilePath, this);
						Debug.LogException(exception, this);
					}
				}
			}
			else
			{
				Debug.LogError("[AVProVideo] No subtitle file path specified", this);
			}
		}
		else
		{
			m_queueSubtitleLocation = fileLocation;
			m_queueSubtitlePath = filePath;
		}
		return result;
	}

	private IEnumerator LoadSubtitlesCoroutine(string url, FileLocation fileLocation, string filePath)
	{
		UnityWebRequest www = UnityWebRequest.Get(url);
		yield return www.SendWebRequest();
		string subtitleData = string.Empty;
		if (!www.isNetworkError)
		{
			subtitleData = www.downloadHandler.text;
		}
		else
		{
			Debug.LogError("[AVProVideo] Error loading subtitles '" + www.error + "' from " + url);
		}
		if (m_Subtitles.LoadSubtitlesSRT(subtitleData))
		{
			m_SubtitleLocation = fileLocation;
			m_SubtitlePath = filePath;
			m_LoadSubtitles = false;
		}
		else
		{
			Debug.LogError("[AVProVideo] Failed to load subtitles" + url, this);
		}
		m_loadSubtitlesRoutine = null;
		www.Dispose();
	}

	public void DisableSubtitles()
	{
		if (m_loadSubtitlesRoutine != null)
		{
			StopCoroutine(m_loadSubtitlesRoutine);
			m_loadSubtitlesRoutine = null;
		}
		if (m_Subtitles != null)
		{
			m_previousSubtitleIndex = -1;
			m_LoadSubtitles = false;
			m_Subtitles.LoadSubtitlesSRT(string.Empty);
		}
		else
		{
			m_queueSubtitlePath = string.Empty;
		}
	}

	private bool OpenVideoFromBufferInternal(byte[] buffer)
	{
		bool result = false;
		if (m_Control != null)
		{
			CloseVideo();
			m_VideoOpened = true;
			m_AutoStartTriggered = !m_AutoStart;
			Helper.LogInfo("Opening buffer of length " + buffer.Length, this);
			if (!m_Control.OpenVideoFromBuffer(buffer))
			{
				Debug.LogError("[AVProVideo] Failed to open buffer", this);
				if (GetCurrentPlatformOptions() != PlatformOptionsWindows || PlatformOptionsWindows.videoApi != Windows.VideoApi.DirectShow)
				{
					Debug.LogError("[AVProVideo] Loading from buffer is currently only supported in Windows when using the DirectShow API");
				}
			}
			else
			{
				SetPlaybackOptions();
				result = true;
				StartRenderCoroutine();
			}
		}
		return result;
	}

	private bool StartOpenVideoFromBufferInternal(ulong length)
	{
		bool result = false;
		if (m_Control != null)
		{
			CloseVideo();
			m_VideoOpened = true;
			m_AutoStartTriggered = !m_AutoStart;
			Helper.LogInfo("Starting Opening buffer of length " + length, this);
			if (!m_Control.StartOpenVideoFromBuffer(length))
			{
				Debug.LogError("[AVProVideo] Failed to start open video from buffer", this);
				if (GetCurrentPlatformOptions() != PlatformOptionsWindows || PlatformOptionsWindows.videoApi != Windows.VideoApi.DirectShow)
				{
					Debug.LogError("[AVProVideo] Loading from buffer is currently only supported in Windows when using the DirectShow API");
				}
			}
			else
			{
				SetPlaybackOptions();
				result = true;
				StartRenderCoroutine();
			}
		}
		return result;
	}

	private bool AddChunkToBufferInternal(byte[] chunk, ulong offset, ulong chunkSize)
	{
		if (Control != null)
		{
			return Control.AddChunkToVideoBuffer(chunk, offset, chunkSize);
		}
		return false;
	}

	private bool EndOpenVideoFromBufferInternal()
	{
		if (Control != null)
		{
			return Control.EndOpenVideoFromBuffer();
		}
		return false;
	}

	private bool OpenVideoFromFile()
	{
		bool result = false;
		if (m_Control != null)
		{
			CloseVideo();
			m_VideoOpened = true;
			m_AutoStartTriggered = !m_AutoStart;
			m_FinishedFrameOpenCheck = true;
			long platformFileOffset = GetPlatformFileOffset();
			string platformFilePath = GetPlatformFilePath(GetPlatform(), ref m_VideoPath, ref m_VideoLocation);
			if (!string.IsNullOrEmpty(m_VideoPath))
			{
				string httpHeaderJson = null;
				bool flag = true;
				if (platformFilePath.Contains("://"))
				{
					flag = false;
					httpHeaderJson = GetPlatformHttpHeaderJson();
				}
				if (flag && !File.Exists(platformFilePath))
				{
					Debug.LogError("[AVProVideo] File not found: " + platformFilePath, this);
				}
				else
				{
					Helper.LogInfo($"Opening {platformFilePath} (offset {platformFileOffset}) with API {GetPlatformVideoApiString()}", this);
					if (_optionsWindows.enableAudio360)
					{
						m_Control.SetAudioChannelMode(_optionsWindows.audio360ChannelMode);
					}
					else
					{
						m_Control.SetAudioChannelMode(Audio360ChannelMode.INVALID);
					}
					if (!m_Control.OpenVideoFromFile(platformFilePath, platformFileOffset, httpHeaderJson, m_manuallySetAudioSourceProperties ? m_sourceSampleRate : 0u, m_manuallySetAudioSourceProperties ? m_sourceChannels : 0u, (int)m_forceFileFormat))
					{
						Debug.LogError("[AVProVideo] Failed to open " + platformFilePath, this);
					}
					else
					{
						SetPlaybackOptions();
						result = true;
						StartRenderCoroutine();
					}
				}
			}
			else
			{
				Debug.LogError("[AVProVideo] No file path specified", this);
			}
		}
		return result;
	}

	private void SetPlaybackOptions()
	{
		if (m_Control != null)
		{
			m_Control.SetLooping(m_Loop);
			m_Control.SetPlaybackRate(m_PlaybackRate);
			m_Control.SetVolume(m_Volume);
			m_Control.SetBalance(m_Balance);
			m_Control.MuteAudio(m_Muted);
			m_Control.SetTextureProperties(m_FilterMode, m_WrapMode, m_AnisoLevel);
			PlatformOptions currentPlatformOptions = GetCurrentPlatformOptions();
			if (currentPlatformOptions != null)
			{
				m_Control.SetKeyServerURL(currentPlatformOptions.GetKeyServerURL());
				m_Control.SetKeyServerAuthToken(currentPlatformOptions.GetKeyServerAuthToken());
				m_Control.SetDecryptionKeyBase64(currentPlatformOptions.GetDecryptionKey());
			}
		}
	}

	public void CloseVideo()
	{
		if (m_Control != null)
		{
			if (m_events != null && m_VideoOpened && m_events.HasListeners() && IsHandleEvent(MediaPlayerEvent.EventType.Closing))
			{
				m_events.Invoke(this, MediaPlayerEvent.EventType.Closing, ErrorCode.None);
			}
			m_AutoStartTriggered = false;
			m_VideoOpened = false;
			m_EventFired_MetaDataReady = false;
			m_EventFired_ReadyToPlay = false;
			m_EventFired_Started = false;
			m_EventFired_FirstFrameReady = false;
			m_EventFired_FinishedPlaying = false;
			m_EventState_PlaybackBuffering = false;
			m_EventState_PlaybackSeeking = false;
			m_EventState_PlaybackStalled = false;
			m_EventState_PreviousWidth = 0;
			m_EventState_PreviousHeight = 0;
			if (m_loadSubtitlesRoutine != null)
			{
				StopCoroutine(m_loadSubtitlesRoutine);
				m_loadSubtitlesRoutine = null;
			}
			m_previousSubtitleIndex = -1;
			m_Control.CloseVideo();
		}
		if (m_Resampler != null)
		{
			m_Resampler.Reset();
		}
		StopRenderCoroutine();
	}

	public void Play()
	{
		if (m_Control != null && m_Control.CanPlay())
		{
			m_Control.Play();
			m_EventFired_ReadyToPlay = true;
		}
		else
		{
			m_AutoStart = true;
			m_AutoStartTriggered = false;
		}
	}

	public void Pause()
	{
		if (m_Control != null && m_Control.IsPlaying())
		{
			m_Control.Pause();
		}
		m_WasPlayingOnPause = false;
	}

	public void Stop()
	{
		if (m_Control != null)
		{
			m_Control.Stop();
		}
	}

	public void Rewind(bool pause)
	{
		if (m_Control != null)
		{
			if (pause)
			{
				Pause();
			}
			m_Control.Rewind();
		}
	}

	protected virtual void Update()
	{
		if (m_Control != null)
		{
			if (m_VideoOpened && m_AutoStart && !m_AutoStartTriggered && m_Control.CanPlay())
			{
				m_AutoStartTriggered = true;
				Play();
			}
			if (_renderingCoroutine == null && m_Control.CanPlay())
			{
				StartRenderCoroutine();
			}
			if (m_Subtitles != null && !string.IsNullOrEmpty(m_queueSubtitlePath))
			{
				EnableSubtitles(m_queueSubtitleLocation, m_queueSubtitlePath);
				m_queueSubtitlePath = string.Empty;
			}
			UpdateAudioHeadTransform();
			UpdateAudioFocus();
			m_Player.Update();
			UpdateErrors();
			UpdateEvents();
		}
	}

	private void LateUpdate()
	{
		UpdateResampler();
	}

	private void UpdateResampler()
	{
		if (m_Resample && m_Resampler == null)
		{
			m_Resampler = new Resampler(this, base.gameObject.name, m_ResampleBufferSize, m_ResampleMode);
		}
		if (m_Resampler != null)
		{
			m_Resampler.Update();
			m_Resampler.UpdateTimestamp();
		}
	}

	private void OnEnable()
	{
		if (m_Control != null && m_WasPlayingOnPause)
		{
			m_AutoStart = true;
			m_AutoStartTriggered = false;
			m_WasPlayingOnPause = false;
		}
		if (m_Player != null)
		{
			m_Player.OnEnable();
		}
		StartRenderCoroutine();
	}

	private void OnDisable()
	{
		if (m_Control != null && m_Control.IsPlaying())
		{
			m_WasPlayingOnPause = true;
			Pause();
		}
		StopRenderCoroutine();
	}

	protected virtual void OnDestroy()
	{
		CloseVideo();
		if (m_Dispose != null)
		{
			m_Dispose.Dispose();
			m_Dispose = null;
		}
		m_Control = null;
		m_Texture = null;
		m_Info = null;
		m_Player = null;
		if (m_Resampler != null)
		{
			m_Resampler.Release();
			m_Resampler = null;
		}
	}

	private void OnApplicationQuit()
	{
		if (!s_GlobalStartup)
		{
			return;
		}
		Helper.LogInfo("Shutdown");
		MediaPlayer[] array = Resources.FindObjectsOfTypeAll<MediaPlayer>();
		if (array != null && array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CloseVideo();
				array[i].OnDestroy();
			}
		}
		WindowsMediaPlayer.DeinitPlatform();
		s_GlobalStartup = false;
	}

	private void StartRenderCoroutine()
	{
		if (_renderingCoroutine == null)
		{
			_renderingCoroutine = StartCoroutine(FinalRenderCapture());
		}
	}

	private void StopRenderCoroutine()
	{
		if (_renderingCoroutine != null)
		{
			StopCoroutine(_renderingCoroutine);
			_renderingCoroutine = null;
		}
	}

	private IEnumerator FinalRenderCapture()
	{
		YieldInstruction wait = new WaitForEndOfFrame();
		while (Application.isPlaying)
		{
			yield return wait;
			if (base.enabled && m_Player != null)
			{
				m_Player.Render();
			}
		}
	}

	public static Platform GetPlatform()
	{
		Platform platform = Platform.Unknown;
		return Platform.Windows;
	}

	public PlatformOptions GetCurrentPlatformOptions()
	{
		PlatformOptions platformOptions = null;
		return _optionsWindows;
	}

	public static string GetPath(FileLocation location)
	{
		string result = string.Empty;
		switch (location)
		{
		case FileLocation.RelativeToDataFolder:
			result = Application.dataPath;
			break;
		case FileLocation.RelativeToPersistentDataFolder:
			result = Application.persistentDataPath;
			break;
		case FileLocation.RelativeToProjectFolder:
		{
			string path = "..";
			result = Path.GetFullPath(Path.Combine(Application.dataPath, path));
			result = result.Replace('\\', '/');
			break;
		}
		case FileLocation.RelativeToStreamingAssetsFolder:
			result = Application.streamingAssetsPath;
			break;
		}
		return result;
	}

	public static string GetFilePath(string path, FileLocation location)
	{
		string result = string.Empty;
		if (!string.IsNullOrEmpty(path))
		{
			switch (location)
			{
			case FileLocation.AbsolutePathOrURL:
				result = path;
				break;
			case FileLocation.RelativeToProjectFolder:
			case FileLocation.RelativeToStreamingAssetsFolder:
			case FileLocation.RelativeToDataFolder:
			case FileLocation.RelativeToPersistentDataFolder:
				result = Path.Combine(GetPath(location), path);
				break;
			}
		}
		return result;
	}

	private string GetPlatformVideoApiString()
	{
		string empty = string.Empty;
		return _optionsWindows.videoApi.ToString();
	}

	private long GetPlatformFileOffset()
	{
		return 0L;
	}

	private string GetPlatformHttpHeaderJson()
	{
		string text = null;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Trim();
		}
		return text;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetShortPathNameW", SetLastError = true)]
	private static extern int GetShortPathName([MarshalAs(UnmanagedType.LPWStr)] string pathName, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder shortName, int cbShortName);

	private string GetPlatformFilePath(Platform platform, ref string filePath, ref FileLocation fileLocation)
	{
		string empty = string.Empty;
		if (platform != Platform.Unknown)
		{
			PlatformOptions currentPlatformOptions = GetCurrentPlatformOptions();
			if (currentPlatformOptions != null && currentPlatformOptions.overridePath)
			{
				filePath = currentPlatformOptions.path;
				fileLocation = currentPlatformOptions.pathLocation;
			}
		}
		empty = GetFilePath(filePath, fileLocation);
		if (empty.Length > 200 && !empty.Contains("://"))
		{
			empty = "\\\\?\\" + empty.Replace("/", "\\");
			int shortPathName = GetShortPathName(empty, null, 0);
			if (shortPathName > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(shortPathName);
				if (GetShortPathName(empty, stringBuilder, shortPathName) != 0)
				{
					empty = stringBuilder.ToString().Replace("\\\\?\\", "");
					Debug.LogWarning("[AVProVideo] Long path detected. Changing to DOS 8.3 format");
				}
			}
		}
		return empty;
	}

	public virtual BaseMediaPlayer CreatePlatformMediaPlayer()
	{
		BaseMediaPlayer baseMediaPlayer = null;
		if (WindowsMediaPlayer.InitialisePlatform())
		{
			baseMediaPlayer = new WindowsMediaPlayer(_optionsWindows.videoApi, _optionsWindows.useHardwareDecoding, _optionsWindows.useTextureMips, _optionsWindows.hintAlphaChannel, _optionsWindows.useLowLatency, _optionsWindows.forceAudioOutputDeviceName, _optionsWindows.useUnityAudio, _optionsWindows.forceAudioResample, _optionsWindows.preferredFilters);
		}
		if (baseMediaPlayer == null)
		{
			Debug.LogError($"[AVProVideo] Not supported on this platform {Application.platform} {SystemInfo.deviceModel} {SystemInfo.processorType} {SystemInfo.operatingSystem}.  Using null media player!");
			baseMediaPlayer = new NullMediaPlayer();
		}
		return baseMediaPlayer;
	}

	private bool ForceWaitForNewFrame(int lastFrameCount, float timeoutMs)
	{
		bool result = false;
		DateTime now = DateTime.Now;
		int num = 0;
		while (Control != null && (DateTime.Now - now).TotalMilliseconds < (double)timeoutMs)
		{
			m_Player.Update();
			if (lastFrameCount != TextureProducer.GetTextureFrameCount())
			{
				result = true;
				break;
			}
			num++;
		}
		m_Player.Render();
		return result;
	}

	private void UpdateAudioFocus()
	{
		m_Control.SetAudioFocusEnabled(m_AudioFocusEnabled);
		m_Control.SetAudioFocusProperties(m_AudioFocusOffLevelDB, m_AudioFocusWidthDegrees);
		m_Control.SetAudioFocusRotation((m_AudioFocusTransform == null) ? Quaternion.identity : m_AudioFocusTransform.rotation);
	}

	private void UpdateAudioHeadTransform()
	{
		if (m_AudioHeadTransform != null)
		{
			m_Control.SetAudioHeadRotation(m_AudioHeadTransform.rotation);
		}
		else
		{
			m_Control.ResetAudioHeadRotation();
		}
	}

	private void UpdateErrors()
	{
		ErrorCode lastError = m_Control.GetLastError();
		if (lastError != 0)
		{
			Debug.LogError("[AVProVideo] Error: " + Helper.GetErrorMessage(lastError));
			if (ErrorCode.LoadFailed == lastError)
			{
			}
			if (m_events != null && m_events.HasListeners() && IsHandleEvent(MediaPlayerEvent.EventType.Error))
			{
				m_events.Invoke(this, MediaPlayerEvent.EventType.Error, lastError);
			}
		}
	}

	private void UpdateEvents()
	{
		if (m_events == null || m_Control == null || !m_events.HasListeners())
		{
			return;
		}
		m_FinishedFrameOpenCheck = false;
		if (IsHandleEvent(MediaPlayerEvent.EventType.FinishedPlaying) && FireEventIfPossible(MediaPlayerEvent.EventType.FinishedPlaying, m_EventFired_FinishedPlaying))
		{
			m_EventFired_FinishedPlaying = !m_FinishedFrameOpenCheck;
		}
		if (m_EventFired_Started && IsHandleEvent(MediaPlayerEvent.EventType.Started) && m_Control != null && !m_Control.IsPlaying() && !m_Control.IsSeeking())
		{
			m_EventFired_Started = false;
		}
		if (m_EventFired_FinishedPlaying && IsHandleEvent(MediaPlayerEvent.EventType.FinishedPlaying) && m_Control != null && m_Control.IsPlaying() && !m_Control.IsFinished())
		{
			bool flag = true;
			flag = false;
			if (m_Info.HasVideo())
			{
				float num = 1000f / m_Info.GetVideoFrameRate();
				if (m_Info.GetDurationMs() - m_Control.GetCurrentTimeMs() > num)
				{
					flag = true;
				}
			}
			else if (m_Control.GetCurrentTimeMs() < m_Info.GetDurationMs())
			{
				flag = true;
			}
			if (flag)
			{
				m_EventFired_FinishedPlaying = false;
			}
		}
		m_EventFired_MetaDataReady = FireEventIfPossible(MediaPlayerEvent.EventType.MetaDataReady, m_EventFired_MetaDataReady);
		m_EventFired_ReadyToPlay = FireEventIfPossible(MediaPlayerEvent.EventType.ReadyToPlay, m_EventFired_ReadyToPlay);
		m_EventFired_Started = FireEventIfPossible(MediaPlayerEvent.EventType.Started, m_EventFired_Started);
		m_EventFired_FirstFrameReady = FireEventIfPossible(MediaPlayerEvent.EventType.FirstFrameReady, m_EventFired_FirstFrameReady);
		if (FireEventIfPossible(MediaPlayerEvent.EventType.SubtitleChange, hasFired: false))
		{
			m_previousSubtitleIndex = m_Subtitles.GetSubtitleIndex();
		}
		if (FireEventIfPossible(MediaPlayerEvent.EventType.ResolutionChanged, hasFired: false))
		{
			m_EventState_PreviousWidth = m_Info.GetVideoWidth();
			m_EventState_PreviousHeight = m_Info.GetVideoHeight();
		}
		if (IsHandleEvent(MediaPlayerEvent.EventType.Stalled))
		{
			bool flag2 = m_Info.IsPlaybackStalled();
			if (flag2 != m_EventState_PlaybackStalled)
			{
				m_EventState_PlaybackStalled = flag2;
				MediaPlayerEvent.EventType eventType = (m_EventState_PlaybackStalled ? MediaPlayerEvent.EventType.Stalled : MediaPlayerEvent.EventType.Unstalled);
				FireEventIfPossible(eventType, hasFired: false);
			}
		}
		if (IsHandleEvent(MediaPlayerEvent.EventType.StartedSeeking))
		{
			bool flag3 = m_Control.IsSeeking();
			if (flag3 != m_EventState_PlaybackSeeking)
			{
				m_EventState_PlaybackSeeking = flag3;
				MediaPlayerEvent.EventType eventType2 = (m_EventState_PlaybackSeeking ? MediaPlayerEvent.EventType.StartedSeeking : MediaPlayerEvent.EventType.FinishedSeeking);
				FireEventIfPossible(eventType2, hasFired: false);
			}
		}
		if (IsHandleEvent(MediaPlayerEvent.EventType.StartedBuffering))
		{
			bool flag4 = m_Control.IsBuffering();
			if (flag4 != m_EventState_PlaybackBuffering)
			{
				m_EventState_PlaybackBuffering = flag4;
				MediaPlayerEvent.EventType eventType3 = (m_EventState_PlaybackBuffering ? MediaPlayerEvent.EventType.StartedBuffering : MediaPlayerEvent.EventType.FinishedBuffering);
				FireEventIfPossible(eventType3, hasFired: false);
			}
		}
	}

	protected bool IsHandleEvent(MediaPlayerEvent.EventType eventType)
	{
		return ((uint)m_eventMask & (1 << (int)eventType)) != 0;
	}

	private bool FireEventIfPossible(MediaPlayerEvent.EventType eventType, bool hasFired)
	{
		if (CanFireEvent(eventType, hasFired))
		{
			hasFired = true;
			m_events.Invoke(this, eventType, ErrorCode.None);
		}
		return hasFired;
	}

	private bool CanFireEvent(MediaPlayerEvent.EventType et, bool hasFired)
	{
		bool result = false;
		if (m_events != null && m_Control != null && !hasFired && IsHandleEvent(et))
		{
			switch (et)
			{
			case MediaPlayerEvent.EventType.FinishedPlaying:
				result = (!m_Control.IsLooping() && m_Control.CanPlay() && m_Control.IsFinished()) || (m_Control.GetCurrentTimeMs() > m_Info.GetDurationMs() && !m_Control.IsLooping());
				break;
			case MediaPlayerEvent.EventType.MetaDataReady:
				result = m_Control.HasMetaData();
				break;
			case MediaPlayerEvent.EventType.FirstFrameReady:
				result = m_Texture != null && m_Control.CanPlay() && m_Control.HasMetaData() && m_Texture.GetTextureFrameCount() > 0;
				break;
			case MediaPlayerEvent.EventType.ReadyToPlay:
				result = !m_Control.IsPlaying() && m_Control.CanPlay() && !m_AutoStart;
				break;
			case MediaPlayerEvent.EventType.Started:
				result = m_Control.IsPlaying();
				break;
			case MediaPlayerEvent.EventType.SubtitleChange:
				result = m_previousSubtitleIndex != m_Subtitles.GetSubtitleIndex();
				break;
			case MediaPlayerEvent.EventType.Stalled:
				result = m_Info.IsPlaybackStalled();
				break;
			case MediaPlayerEvent.EventType.Unstalled:
				result = !m_Info.IsPlaybackStalled();
				break;
			case MediaPlayerEvent.EventType.StartedSeeking:
				result = m_Control.IsSeeking();
				break;
			case MediaPlayerEvent.EventType.FinishedSeeking:
				result = !m_Control.IsSeeking();
				break;
			case MediaPlayerEvent.EventType.StartedBuffering:
				result = m_Control.IsBuffering();
				break;
			case MediaPlayerEvent.EventType.FinishedBuffering:
				result = !m_Control.IsBuffering();
				break;
			case MediaPlayerEvent.EventType.ResolutionChanged:
				result = m_Info != null && (m_EventState_PreviousWidth != m_Info.GetVideoWidth() || m_EventState_PreviousHeight != m_Info.GetVideoHeight());
				break;
			default:
				Debug.LogWarning("[AVProVideo] Unhandled event type");
				break;
			}
		}
		return result;
	}

	private void OnApplicationFocus(bool focusStatus)
	{
	}

	private void OnApplicationPause(bool pauseStatus)
	{
	}

	[ContextMenu("Save Frame To PNG")]
	public void SaveFrameToPng()
	{
		Texture2D texture2D = ExtractFrame(null);
		if (texture2D != null)
		{
			byte[] array = texture2D.EncodeToPNG();
			if (array != null)
			{
				string text = Mathf.FloorToInt(Control.GetCurrentTimeMs()).ToString("D8");
				File.WriteAllBytes("frame-" + text + ".png", array);
			}
			UnityEngine.Object.Destroy(texture2D);
		}
	}

	private static Camera GetDummyCamera()
	{
		if (m_DummyCamera == null)
		{
			GameObject gameObject = GameObject.Find("AVPro Video Dummy Camera");
			if (gameObject == null)
			{
				gameObject = new GameObject("AVPro Video Dummy Camera");
				gameObject.hideFlags = HideFlags.DontSave | HideFlags.HideInHierarchy;
				gameObject.SetActive(value: false);
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				m_DummyCamera = gameObject.AddComponent<Camera>();
				m_DummyCamera.hideFlags = HideFlags.DontSave | HideFlags.HideInInspector;
				m_DummyCamera.cullingMask = 0;
				m_DummyCamera.clearFlags = CameraClearFlags.Nothing;
				m_DummyCamera.enabled = false;
			}
			else
			{
				m_DummyCamera = gameObject.GetComponent<Camera>();
			}
		}
		return m_DummyCamera;
	}

	private IEnumerator ExtractFrameCoroutine(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
	{
		Texture2D result = target;
		Texture frame = null;
		if (m_Control != null)
		{
			if (timeSeconds >= 0f)
			{
				Pause();
				float seekTimeMs = timeSeconds * 1000f;
				if (TextureProducer.GetTexture() != null && Mathf.Abs(m_Control.GetCurrentTimeMs() - seekTimeMs) < (float)timeThresholdMs)
				{
					frame = TextureProducer.GetTexture();
				}
				else
				{
					int preSeekFrameCount = m_Texture.GetTextureFrameCount();
					if (accurateSeek)
					{
						m_Control.Seek(seekTimeMs);
					}
					else
					{
						m_Control.SeekFast(seekTimeMs);
					}
					if (!m_Control.WaitForNextFrame(GetDummyCamera(), preSeekFrameCount))
					{
						int currFc = TextureProducer.GetTextureFrameCount();
						int iterations = 0;
						int maxIterations = 50;
						while (currFc + 1 >= TextureProducer.GetTextureFrameCount() && iterations++ < maxIterations)
						{
							yield return null;
						}
					}
					frame = TextureProducer.GetTexture();
				}
			}
			else
			{
				frame = TextureProducer.GetTexture();
			}
		}
		if (frame != null)
		{
			result = Helper.GetReadableTexture(frame, TextureProducer.RequiresVerticalFlip(), Helper.GetOrientation(Info.GetTextureTransform()), target);
		}
		callback(result);
		yield return null;
	}

	public void ExtractFrameAsync(Texture2D target, ProcessExtractedFrame callback, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
	{
		StartCoroutine(ExtractFrameCoroutine(target, callback, timeSeconds, accurateSeek, timeoutMs, timeThresholdMs));
	}

	public Texture2D ExtractFrame(Texture2D target, float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
	{
		Texture2D result = target;
		Texture texture = ExtractFrame(timeSeconds, accurateSeek, timeoutMs, timeThresholdMs);
		if (texture != null)
		{
			result = Helper.GetReadableTexture(texture, TextureProducer.RequiresVerticalFlip(), Helper.GetOrientation(Info.GetTextureTransform()), target);
		}
		return result;
	}

	private Texture ExtractFrame(float timeSeconds = -1f, bool accurateSeek = true, int timeoutMs = 1000, int timeThresholdMs = 100)
	{
		Texture result = null;
		if (m_Control != null)
		{
			if (timeSeconds >= 0f)
			{
				Pause();
				float num = timeSeconds * 1000f;
				if (TextureProducer.GetTexture() != null && Mathf.Abs(m_Control.GetCurrentTimeMs() - num) < (float)timeThresholdMs)
				{
					result = TextureProducer.GetTexture();
				}
				else
				{
					int textureFrameCount = TextureProducer.GetTextureFrameCount();
					if (accurateSeek)
					{
						m_Control.Seek(num);
					}
					else
					{
						m_Control.SeekFast(num);
					}
					ForceWaitForNewFrame(textureFrameCount, timeoutMs);
					result = TextureProducer.GetTexture();
				}
			}
			else
			{
				result = TextureProducer.GetTexture();
			}
		}
		return result;
	}
}
