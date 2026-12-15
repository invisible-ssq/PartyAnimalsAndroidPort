using System;
using AssetBundles;
using FMODUnity;
using I2.Loc;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class LogoVideoCanvas : MonoBehaviour
{
	public enum LoginFailedType
	{
		LoginFailed,
		InvalidVersion,
		SteamOffline
	}

	public RawImage rawImage;

	public MediaPlayerCtrl mediaPlayerCtrl;

	public Image loadingImage;

	public GameObject loginFailedRoot;

	public GameObject reconnectButtonRoot;

	public GameObject invalidVersionButtonRoot;

	public SpriteButton localGameButton;

	public SpriteButton reconnectButton;

	public SpriteButton localGameButtonForInvalid;

	public SpriteButton exitGameButton;

	public Text tipText;

	public RectTransform queueRootRectTransform;

	public RectTransform queueTitleRectTransform;

	public RectTransform queuePosRectTransform;

	public RectTransform queueTimeRectTransform;

	[Header("Queue")]
	public GameObject queueGo;

	public Text queuePosText;

	public Text queueTimeText;

	public SpriteButton queueStopButton;

	[Header("Notice")]
	public GameObject noticeGo;

	public SpriteButton noticeOkButton;

	public Text noticeText;

	[BankRef]
	public string logoBank;

	public string logoInSoundId;

	public string logoOutSoundId;

	public Action reconnectButtonClickedAction;

	private bool m_VideoStartPlayed = false;

	private const float kPauseTime = 3000f;

	private const float kVideoDuration = 5f;

	private float m_LoadFadeInTime = 1f;

	private const float kChangeSpriteIntervalQuick = 0.035f;

	private const float kChangeSpriteIntervalNormal = 0.5f;

	private float m_ChangeSpriteInterval = 0.1f;

	private bool m_HasPaused = false;

	private bool m_HasEnded = false;

	private bool m_IsVideoPaused = false;

	private float m_CurrentElapsedTime = 0f;

	private Sprite[] m_LoadingSprites;

	private int m_CurrentSpriteIndex = 0;

	private float m_CurrentTimeForChangeSprite = 0f;

	private bool m_IsLoadingStart = false;

	private int m_LoadingImageState = 0;

	public bool videoEnded { get; private set; }

	public bool loadingFirstStateDone { get; private set; }

	public bool noticeOkClicked { get; private set; }

	private void Awake()
	{
		m_LoadingSprites = AssetBundleManager.LoadSubAssets<Sprite>("logovideo", "Logo_Loading");
		loginFailedRoot.gameObject.SetActive(value: false);
		SpriteButton spriteButton = localGameButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnLocalGameButtonClicked));
		SpriteButton spriteButton2 = reconnectButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnReconnectButtonClicked));
		SpriteButton spriteButton3 = localGameButtonForInvalid;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnLocalGameButtonClicked));
		SpriteButton spriteButton4 = exitGameButton;
		spriteButton4.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton4.onButtonClicked, new Action<bool>(OnExitGameButtonClicked));
		SpriteButton spriteButton5 = noticeOkButton;
		spriteButton5.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton5.onButtonClicked, new Action<bool>(OnNoticeOkClicked));
		SpriteButton spriteButton6 = queueStopButton;
		spriteButton6.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton6.onButtonClicked, new Action<bool>(OnQueueStopClicked));
		loadingImage.gameObject.SetActive(value: false);
		noticeGo.SetActive(value: false);
		mediaPlayerCtrl.fullDecode = true;
		try
		{
			rawImage.gameObject.SetActive(value: true);
			mediaPlayerCtrl.Load("recreate.mp4");
			MediaPlayerCtrl obj = mediaPlayerCtrl;
			obj.OnEnd = (MediaPlayerCtrl.VideoEnd)Delegate.Combine(obj.OnEnd, new MediaPlayerCtrl.VideoEnd(OnPlayEnd));
			float num = (float)Screen.height * 2.3888888f;
			float x = num / (float)Screen.width;
			rawImage.transform.localScale = new Vector3(x, 1f, 1f);
			m_VideoStartPlayed = true;
			SingletonMonoBehaviour<SoundManager>.singleton.PlayLogoSound(Guid.Parse(logoInSoundId));
		}
		catch (Exception ex)
		{
			Debug.LogFormat("[LogoVideoCanvas] play video exception:{0}", ex);
		}
	}

	private void Update()
	{
		if (!m_VideoStartPlayed)
		{
			return;
		}
		if (!m_IsVideoPaused)
		{
			m_CurrentElapsedTime += Time.deltaTime;
		}
		if (!m_HasPaused && ((float)mediaPlayerCtrl.GetSeekPosition() >= 3000f || m_CurrentElapsedTime >= 6000f))
		{
			Debug.LogFormat("[LogoVideoCanvas] videoIsPaused");
			try
			{
				mediaPlayerCtrl.Pause();
			}
			catch (Exception ex)
			{
				Debug.LogFormat("[LogoVideoCanvas] pause video exception:{0}", ex);
			}
			m_IsLoadingStart = true;
			m_LoadingImageState = 1;
			m_CurrentSpriteIndex = 0;
			m_CurrentTimeForChangeSprite = 0f;
			loadingImage.gameObject.SetActive(value: true);
			loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
			m_IsVideoPaused = true;
			m_HasPaused = true;
		}
		if (!m_HasEnded && m_CurrentElapsedTime >= 10f)
		{
			Debug.LogFormat("[LogoVideoCanvas] OnPlayEnd");
			videoEnded = true;
			m_HasEnded = true;
		}
		if (!m_IsLoadingStart || m_LoadingSprites == null || m_LoadingSprites.Length == 0)
		{
			return;
		}
		m_CurrentTimeForChangeSprite += Time.deltaTime;
		if (!(m_CurrentTimeForChangeSprite > m_ChangeSpriteInterval))
		{
			return;
		}
		m_CurrentTimeForChangeSprite = 0f;
		m_CurrentSpriteIndex++;
		if (m_LoadingImageState == 1)
		{
			if (m_CurrentSpriteIndex == 17)
			{
				m_LoadingImageState = 2;
				loadingFirstStateDone = true;
			}
		}
		else if (m_LoadingImageState == 2)
		{
			if (m_CurrentSpriteIndex == 20)
			{
				m_CurrentSpriteIndex = 17;
			}
		}
		else if (m_LoadingImageState == 3 && m_CurrentSpriteIndex == m_LoadingSprites.Length)
		{
			m_CurrentSpriteIndex = m_LoadingSprites.Length - 1;
			loadingImage.gameObject.SetActive(value: false);
			m_IsLoadingStart = false;
			try
			{
				SingletonMonoBehaviour<SoundManager>.singleton.PlayLogoSound(Guid.Parse(logoOutSoundId));
				mediaPlayerCtrl.Play();
			}
			catch (Exception ex2)
			{
				Debug.LogFormat("[LogoVideoCanvas] play video exception:{0}", ex2);
			}
			m_IsVideoPaused = false;
		}
		loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
		if (m_CurrentSpriteIndex == 17 || m_CurrentSpriteIndex == 18 || m_CurrentSpriteIndex == 19)
		{
			m_ChangeSpriteInterval = 0.5f;
		}
		else
		{
			m_ChangeSpriteInterval = 0.035f;
		}
	}

	private void OnDestroy()
	{
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.UnloadBank(logoBank);
		}
	}

	public void ContinueVideo()
	{
		Debug.LogFormat("[LogoVideoCanvas] ContinueVideo");
		m_LoadingImageState = 3;
	}

	private void OnPlayEnd()
	{
		Debug.LogFormat("[LogoVideoCanvas] OnPlayEnd");
		videoEnded = true;
		m_HasEnded = true;
	}

	public void ShowReconnectButton(LoginFailedType loginFailedType)
	{
		Debug.Log($"[LogoVideoCanvas] ShowReconnectButton loginFailedType:{loginFailedType}");
		m_IsLoadingStart = false;
		loadingImage.gameObject.SetActive(value: false);
		loginFailedRoot.gameObject.SetActive(value: true);
		reconnectButtonRoot.gameObject.SetActive(loginFailedType == LoginFailedType.LoginFailed);
		invalidVersionButtonRoot.gameObject.SetActive(loginFailedType == LoginFailedType.InvalidVersion || loginFailedType == LoginFailedType.SteamOffline);
		string text = string.Empty;
		switch (loginFailedType)
		{
		case LoginFailedType.LoginFailed:
			text = ScriptLocalization.MessageBox.Failed_to_login;
			break;
		case LoginFailedType.InvalidVersion:
			text = ScriptLocalization.MessageBox.Version_too_old;
			break;
		case LoginFailedType.SteamOffline:
		{
			localGameButtonForInvalid.gameObject.SetActive(value: false);
			RectTransform component = exitGameButton.GetComponent<RectTransform>();
			if (component != null)
			{
				component.anchoredPosition = new Vector2(0f, component.anchoredPosition.y);
			}
			text = ScriptLocalization.Tips.YOUR_STEAM_IS_OFFLINE;
			break;
		}
		}
		tipText.text = text;
	}

	private void OnLocalGameButtonClicked(bool isSelected)
	{
		Debug.Log("[LogoVideoCanvas] OnLocalGameButtonClicked");
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode = true;
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isWanValid = false;
		m_IsLoadingStart = true;
		m_LoadingImageState = 3;
		m_CurrentSpriteIndex = 6;
		m_CurrentTimeForChangeSprite = 0f;
		loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
		loadingImage.gameObject.SetActive(value: true);
		loginFailedRoot.gameObject.SetActive(value: false);
	}

	private void OnReconnectButtonClicked(bool isSelected)
	{
		Debug.Log("[LogoVideoCanvas] OnReconnectButtonClicked");
		reconnectButtonClickedAction?.Invoke();
		m_IsLoadingStart = true;
		m_LoadingImageState = 1;
		m_CurrentSpriteIndex = 0;
		m_CurrentTimeForChangeSprite = 0f;
		loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
		loadingImage.gameObject.SetActive(value: true);
		loginFailedRoot.gameObject.SetActive(value: false);
	}

	private static void OnExitGameButtonClicked(bool isSelected)
	{
		Debug.Log("[LogoVideoCanvas] OnExitGameButtonClicked");
		Application.Quit();
	}

	private void OnNoticeOkClicked(bool isSelected)
	{
		Debug.Log("[LogoVideoCanvas] OnNoticeOkClicked");
		loadingImage.gameObject.SetActive(value: true);
		noticeGo.SetActive(value: false);
		noticeOkClicked = true;
	}

	public void ShowNotice(string notice)
	{
		Debug.Log("[LogoVideoCanvas] ShowNotice notice:" + notice);
		loadingImage.gameObject.SetActive(value: false);
		noticeGo.SetActive(value: true);
		noticeText.text = notice;
	}

	public void ShowQueue(bool show)
	{
		loadingImage.gameObject.SetActive(!show);
		queueGo.SetActive(show);
	}

	private void OnQueueStopClicked(bool isSelected)
	{
		AccountManager.singleton.StopServerQueueCheck();
		SingletonMonoBehaviour<StaticGameInfo>.singleton.isLocalGameMode = true;
		ShowQueue(show: false);
	}

	public void UpdateQueueInfo(long resultNumberInLine, long resultTimeInLine)
	{
		string postion = ScriptLocalization.Queuing.Postion;
		queuePosText.text = string.Format(postion, resultNumberInLine);
		string estimated = ScriptLocalization.Queuing.Estimated;
		if (resultTimeInLine <= 0)
		{
			string calculating___ = ScriptLocalization.Queuing.Calculating___;
			queueTimeText.text = string.Format(estimated, calculating___);
		}
		else if (resultTimeInLine < 60)
		{
			string less_than = ScriptLocalization.Queuing.Less_than;
			queueTimeText.text = string.Format(estimated, less_than + " 1 m");
		}
		else if (resultTimeInLine < 3600)
		{
			int num = Mathf.FloorToInt(resultTimeInLine / 60);
			queueTimeText.text = string.Format(estimated, $"{num} m");
		}
		else if (resultTimeInLine < 86400)
		{
			int num2 = Mathf.FloorToInt(resultTimeInLine / 60);
			int num3 = Mathf.FloorToInt(num2 / 60);
			int num4 = num2 - num3 * 60;
			queueTimeText.text = string.Format(estimated, $"{num3} h {num4} m");
		}
		else
		{
			string more_than = ScriptLocalization.Queuing.More_than;
			queueTimeText.text = string.Format(estimated, more_than + " 24 h");
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(queueTitleRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(queuePosRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(queueTimeRectTransform);
		LayoutRebuilder.ForceRebuildLayoutImmediate(queueRootRectTransform);
	}
}
