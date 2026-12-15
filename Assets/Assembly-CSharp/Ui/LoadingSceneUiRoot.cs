using System.Collections.Generic;
using System.IO;
using System.Linq;
using AssetBundles;
using Character;
using DG.Tweening;
using DG.Tweening.Core.Easing;
using I2.Loc;
using Network;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Ui;

public class LoadingSceneUiRoot : MonoBehaviour
{
	private LoadingScene.IsCompleted m_IsCompleted;

	public Image backgroundImage;

	public Image loadingImage;

	public RawImage loadingRawImage;

	public RectTransform joystickGuideRectTransform;

	public RectTransform keyboardGuideRectTransform;

	public GameObject nextMapInfoRootGo;

	public Image nextMapImage;

	public Image tipsImage;

	public Image mapNameImage;

	public Image weaponImage;

	private float m_BackgroundInTweenTime = 0.8f;

	private Ease m_SlideInEase = Ease.OutQuart;

	private float m_ImageInTweenTime = 2.5f;

	private float m_ImageInDelayTime = 0.6f;

	private Ease m_SlideOutEase = Ease.InQuart;

	private float m_BackgroundOutTweenTime = 0.6f;

	private const float kGuidePosRatio = 0.25f;

	private MediaPlayerCtrl m_MediaPlayerCtrl;

	private string m_MapName;

	private bool m_IsEventDone = true;

	private Sprite[] m_IconSprites;

	private Sprite[] m_LoadingSprites;

	private int m_CurrentSpriteIndex = 0;

	private float m_ChangeSpriteInterval = 0.0271f;

	private float m_CurrentTimeForChangeSprite = 0f;

	private RectTransform m_RootRectTransform;

	private RectTransform m_BackgroundRectTransform;

	private RectTransform m_ImageRectTransform;

	private RectTransform m_RawImageRectTransform;

	private RectTransform m_NextMapRootRectTransform;

	private float m_CurrentSlideInAnimationTime = 0f;

	private float m_ImageSlideInDesPosX = 0f;

	private bool m_SlideInAnimationComplete = false;

	private bool m_IsSlideOutAnimationOnGoing = false;

	private float m_CurrentSlideOutAnimationTime = 0f;

	private Vector2 m_SlideOutAnchorMinDes = new Vector2(1f, 0f);

	private Vector2 m_SlideOutAnchorMinOri;

	private Localize m_NextMapNameLocalize;

	private Localize m_TipsLocalize;

	private bool m_IsVideo = false;

	public Vector2 canvasSize { get; set; }

	public string mapName
	{
		get
		{
			return m_MapName;
		}
		set
		{
			if (m_MapName != value)
			{
				m_MapName = value;
				Debug.LogFormat("[LoadingSceneUiRoot] new mapName:{0}", m_MapName);
			}
		}
	}

	public bool isEventDone
	{
		get
		{
			return m_IsEventDone;
		}
		private set
		{
			if (m_IsEventDone != value)
			{
				m_IsEventDone = value;
			}
		}
	}

	private void Start()
	{
		SceneManager.activeSceneChanged += OnActiveSceneChanged;
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.isAnimationComplete = false;
		}
		m_RootRectTransform = GetComponent<RectTransform>();
		m_ImageRectTransform = loadingImage.GetComponent<RectTransform>();
		m_RawImageRectTransform = loadingRawImage.GetComponent<RectTransform>();
		m_NextMapRootRectTransform = nextMapInfoRootGo.GetComponent<RectTransform>();
		m_BackgroundRectTransform = backgroundImage.GetComponent<RectTransform>();
		float num = (float)backgroundImage.sprite.texture.width / (float)backgroundImage.sprite.texture.height;
		float num2 = canvasSize.x / canvasSize.y;
		if (num2 >= num)
		{
			float y = canvasSize.x / num;
			m_BackgroundRectTransform.sizeDelta = new Vector2(canvasSize.x, y);
		}
		else
		{
			float x = canvasSize.y * num;
			m_BackgroundRectTransform.sizeDelta = new Vector2(x, canvasSize.y);
		}
		m_NextMapNameLocalize = mapNameImage.GetComponent<Localize>();
		m_TipsLocalize = tipsImage.GetComponent<Localize>();
		if (BoltNetwork.isServer)
		{
			loadingImage.gameObject.SetActive(value: false);
			loadingRawImage.gameObject.SetActive(value: false);
			return;
		}
		m_RootRectTransform.anchorMax = new Vector2(0f, 1f);
		if (HelperUtil.IsGameScene(mapName))
		{
			nextMapInfoRootGo.SetActive(value: true);
			joystickGuideRectTransform.gameObject.SetActive(value: false);
			keyboardGuideRectTransform.gameObject.SetActive(value: false);
			m_NextMapNameLocalize.SetTerm("LoadingMaps/LoadingMaps_" + mapName);
			if (SingletonMonoBehaviour<AssetLoader>.singleton != null)
			{
				Sprite sprite = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Sprite>("loadingscene", mapName + "_Background");
				if (sprite != null)
				{
					nextMapImage.sprite = sprite;
				}
			}
			if (SingletonMonoBehaviour<LoadingScene>.singleton != null && SingletonMonoBehaviour<LoadingScene>.singleton.LoadingSceneConfig != null)
			{
				string randomTipsTermName = SingletonMonoBehaviour<LoadingScene>.singleton.LoadingSceneConfig.GetRandomTipsTermName(mapName);
				m_TipsLocalize.SetTerm(randomTipsTermName);
			}
			Sprite[] array = AssetBundleManager.LoadSubAssets<Sprite>("loadingscene", "LoadingScene_Icons");
			if (array != null && array.Length != 0)
			{
				List<Sprite> list = new List<Sprite>();
				foreach (Sprite sprite2 in array)
				{
					if (sprite2 != null)
					{
						string text = sprite2.name;
						if (text.Contains("General") || text.Contains(mapName))
						{
							list.Add(sprite2);
						}
					}
				}
				int index = Random.Range(0, list.Count);
				weaponImage.sprite = list[index];
			}
		}
		else
		{
			nextMapInfoRootGo.SetActive(value: false);
			joystickGuideRectTransform.gameObject.SetActive(value: true);
			keyboardGuideRectTransform.gameObject.SetActive(value: true);
		}
		float num3 = 1f;
		m_IsVideo = false;
		string text2 = mapName;
		if (!(text2 == "101_LollipopFactory"))
		{
			if (text2 == "102_SteamTrainRush")
			{
				m_IsVideo = true;
				num3 = 6.3703704f;
			}
		}
		else
		{
			m_IsVideo = true;
			num3 = 6.88f;
		}
		loadingRawImage.gameObject.SetActive(m_IsVideo);
		loadingImage.gameObject.SetActive(!m_IsVideo);
		if (m_IsVideo && SingletonMonoBehaviour<AssetLoader>.singleton != null)
		{
			Texture source = SingletonMonoBehaviour<AssetLoader>.singleton.LoadStaticAsset<Texture2D>("loadingscene", mapName + "_FirstFrame");
			Graphics.Blit(source, loadingRawImage.texture as RenderTexture);
		}
		m_RawImageRectTransform.anchorMin = Vector2.zero;
		m_RawImageRectTransform.anchorMax = Vector2.zero;
		m_ImageRectTransform.anchorMin = Vector2.zero;
		m_ImageRectTransform.anchorMax = Vector2.zero;
		m_BackgroundRectTransform.anchorMin = new Vector2(0f, 0.5f);
		m_BackgroundRectTransform.anchorMax = new Vector2(0f, 0.5f);
		m_BackgroundRectTransform.anchoredPosition = new Vector2(0.5f * canvasSize.x, 0f);
		m_NextMapRootRectTransform.anchorMin = new Vector2(0f, 0.5f);
		m_NextMapRootRectTransform.anchorMax = new Vector2(0f, 0.5f);
		m_NextMapRootRectTransform.anchoredPosition = new Vector2(0.5f * canvasSize.x, m_NextMapRootRectTransform.anchoredPosition.y);
		joystickGuideRectTransform.anchorMin = new Vector2(0f, 0.5f);
		joystickGuideRectTransform.anchorMax = new Vector2(0f, 0.5f);
		joystickGuideRectTransform.anchoredPosition = new Vector2(0.25f * canvasSize.x, joystickGuideRectTransform.anchoredPosition.y);
		keyboardGuideRectTransform.anchorMin = new Vector2(0f, 0.5f);
		keyboardGuideRectTransform.anchorMax = new Vector2(0f, 0.5f);
		keyboardGuideRectTransform.anchoredPosition = new Vector2(0.75f * canvasSize.x, keyboardGuideRectTransform.anchoredPosition.y);
		if (m_IsVideo)
		{
			m_MediaPlayerCtrl = base.gameObject.GetComponent<MediaPlayerCtrl>();
			m_MediaPlayerCtrl.Load("Loading_" + mapName + ".webm");
			m_RawImageRectTransform.pivot = new Vector2(0.5f, 0f);
			m_RawImageRectTransform.anchoredPosition = new Vector2(canvasSize.x * 0.5f, canvasSize.y * 0.03f);
			float num4 = canvasSize.y / 2880f * 1000f;
			float x2 = num3 * num4;
			m_RawImageRectTransform.sizeDelta = new Vector2(x2, num4);
		}
		else
		{
			Vector2 anchoredPosition = m_ImageRectTransform.anchoredPosition;
			Vector2 anchoredPosition2 = anchoredPosition;
			anchoredPosition2.x = 0f;
			m_ImageSlideInDesPosX = anchoredPosition.x;
			m_ImageRectTransform.anchoredPosition = anchoredPosition2;
			m_LoadingSprites = AssetBundleManager.LoadSubAssets<Sprite>("loadingui04", "loading_20Frames");
			m_CurrentSpriteIndex = m_LoadingSprites.Length - 1;
			loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
			m_CurrentTimeForChangeSprite = 0f;
		}
	}

	private void Update()
	{
		if (!m_SlideInAnimationComplete)
		{
			m_CurrentSlideInAnimationTime += Time.unscaledDeltaTime;
			if (m_CurrentSlideInAnimationTime <= m_BackgroundInTweenTime)
			{
				float x = EaseManager.Evaluate(m_SlideInEase, null, m_CurrentSlideInAnimationTime, m_BackgroundInTweenTime, 0f, 0f);
				m_RootRectTransform.anchorMax = new Vector2(x, 1f);
			}
			else
			{
				m_RootRectTransform.anchorMax = Vector2.one;
			}
			float animationTime = m_CurrentSlideInAnimationTime - m_ImageInDelayTime;
			if (m_IsVideo)
			{
				UpdateVideoSlideIn(animationTime);
			}
			else
			{
				UpdateImageSlideIn(animationTime);
			}
		}
		if (m_IsSlideOutAnimationOnGoing)
		{
			m_CurrentSlideOutAnimationTime += Time.unscaledDeltaTime;
			if (m_CurrentSlideOutAnimationTime <= m_BackgroundOutTweenTime)
			{
				float num = EaseManager.Evaluate(m_SlideOutEase, null, m_CurrentSlideOutAnimationTime, m_BackgroundOutTweenTime, 0f, 0f);
				m_RootRectTransform.anchorMin = m_SlideOutAnchorMinOri + num * (m_SlideOutAnchorMinDes - m_SlideOutAnchorMinOri);
			}
			else
			{
				AnimationEndDestroy();
				Object.Destroy(base.transform.parent.gameObject);
				m_IsSlideOutAnimationOnGoing = false;
			}
		}
		if (m_IsCompleted == null || m_IsCompleted())
		{
			isEventDone = true;
		}
		else
		{
			isEventDone = false;
		}
		if (!m_IsVideo && m_LoadingSprites != null && m_LoadingSprites.Length != 0)
		{
			m_CurrentTimeForChangeSprite += Time.unscaledDeltaTime;
			float num2 = m_ChangeSpriteInterval * (float)m_LoadingSprites.Length;
			while (m_CurrentTimeForChangeSprite > num2)
			{
				m_CurrentTimeForChangeSprite -= num2;
			}
			m_CurrentSpriteIndex = Mathf.FloorToInt(m_CurrentTimeForChangeSprite / m_ChangeSpriteInterval);
			if (m_CurrentSpriteIndex >= 0 && m_CurrentSpriteIndex < m_LoadingSprites.Length)
			{
				loadingImage.sprite = m_LoadingSprites[m_CurrentSpriteIndex];
			}
		}
	}

	private void OnDestroy()
	{
		SceneManager.activeSceneChanged -= OnActiveSceneChanged;
	}

	private void OnActiveSceneChanged(Scene oriScene, Scene newScene)
	{
		if (newScene.name == "VoteScene" || newScene.name == "NetworkDefaultScene")
		{
			SetIsCompletedChecker(() => false);
		}
		else if (newScene.name == "HallScene")
		{
			SetIsCompletedChecker(null);
		}
		else if (newScene.name == "RoomScene")
		{
			SetIsCompletedChecker(() => SingletonMonoBehaviour<WaitingCharacterManager>.singleton.allPlayersList.Count > 0);
		}
		else if (newScene.name == "000_Tutorial")
		{
			SetIsCompletedChecker(() => SingletonMonoBehaviour<TutorialLevelManager>.singleton.isSpawnCharacterComplete);
		}
		else
		{
			SetIsCompletedChecker(IsGameEventDone);
		}
	}

	private void SetIsCompletedChecker(LoadingScene.IsCompleted isCompleted)
	{
		Debug.LogFormat("[LoadingSceneUiRoot] SetIsCompletedChecker");
		m_IsCompleted = isCompleted;
	}

	private void AnimationComplete()
	{
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.AnimationComplete();
		}
	}

	private void AnimationBeginDestroy()
	{
		Debug.LogFormat("[LoadingSceneUiRoot] AnimationBeginDestroy");
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.AnimationBeginDestroy();
		}
	}

	private void AnimationEndDestroy()
	{
		Debug.LogFormat("[LoadingSceneUiRoot] AnimationEndDestroy");
		if (SingletonMonoBehaviour<LoadingScene>.singleton != null)
		{
			SingletonMonoBehaviour<LoadingScene>.singleton.AnimationEndDestroy();
		}
	}

	public void SlideOutAndDestroy()
	{
		Debug.LogFormat("[LoadingSceneUiRoot] SlideOutAndDestroy");
		AnimationBeginDestroy();
		float width = m_BackgroundRectTransform.rect.width;
		if (m_IsVideo)
		{
			m_RawImageRectTransform.anchorMin = new Vector2(1f, 0f);
			m_RawImageRectTransform.anchorMax = new Vector2(1f, 0f);
			m_RawImageRectTransform.anchoredPosition = new Vector2(-1f * canvasSize.x * 0.5f, m_RawImageRectTransform.anchoredPosition.y);
		}
		else
		{
			Vector2 anchoredPosition = m_ImageRectTransform.anchoredPosition;
			m_ImageRectTransform.anchorMin = new Vector2(1f, 0f);
			m_ImageRectTransform.anchorMax = new Vector2(1f, 0f);
			m_ImageRectTransform.anchoredPosition = new Vector2(anchoredPosition.x - width, anchoredPosition.y);
		}
		m_BackgroundRectTransform.anchorMin = new Vector2(1f, 0.5f);
		m_BackgroundRectTransform.anchorMax = new Vector2(1f, 0.5f);
		m_BackgroundRectTransform.anchoredPosition = new Vector2(-0.5f * canvasSize.x, 0f);
		m_NextMapRootRectTransform.anchorMin = new Vector2(1f, 0.5f);
		m_NextMapRootRectTransform.anchorMax = new Vector2(1f, 0.5f);
		m_NextMapRootRectTransform.anchoredPosition = new Vector2(-0.5f * canvasSize.x, m_NextMapRootRectTransform.anchoredPosition.y);
		joystickGuideRectTransform.anchorMin = new Vector2(1f, 0.5f);
		joystickGuideRectTransform.anchorMax = new Vector2(1f, 0.5f);
		joystickGuideRectTransform.anchoredPosition = new Vector2(-0.75f * canvasSize.x, joystickGuideRectTransform.anchoredPosition.y);
		keyboardGuideRectTransform.anchorMin = new Vector2(1f, 0.5f);
		keyboardGuideRectTransform.anchorMax = new Vector2(1f, 0.5f);
		keyboardGuideRectTransform.anchoredPosition = new Vector2(-0.25f * canvasSize.x, keyboardGuideRectTransform.anchoredPosition.y);
		m_IsSlideOutAnimationOnGoing = true;
		m_CurrentSlideOutAnimationTime = 0f;
		m_SlideOutAnchorMinOri = m_RootRectTransform.anchorMin;
	}

	private void UpdateVideoSlideIn(float animationTime)
	{
		if (animationTime >= 0f && animationTime > (float)m_MediaPlayerCtrl.GetDuration() / 1000f)
		{
			m_SlideInAnimationComplete = true;
			AnimationComplete();
		}
	}

	private void UpdateImageSlideIn(float animationTime)
	{
		if (animationTime >= 0f)
		{
			if (animationTime <= m_ImageInTweenTime)
			{
				float num = EaseManager.Evaluate(m_SlideInEase, null, animationTime, m_ImageInTweenTime, 0f, 0f);
				m_ImageRectTransform.anchoredPosition = new Vector2(num * m_ImageSlideInDesPosX, m_ImageRectTransform.anchoredPosition.y);
			}
			else
			{
				m_ImageRectTransform.anchoredPosition = new Vector2(m_ImageSlideInDesPosX, m_ImageRectTransform.anchoredPosition.y);
				m_SlideInAnimationComplete = true;
				AnimationComplete();
			}
		}
	}

	private static bool IsGameEventDone()
	{
		if (SingletonMonoBehaviour<CharacterListManager>.singleton != null)
		{
			if (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
			{
				if (SingletonMonoBehaviour<MapsLoopController>.singleton != null)
				{
					return SingletonMonoBehaviour<CharacterListManager>.singleton.allPlayersList.Any((MainController mainController) => mainController.skinSource == (AccountInfoInGame.SkinSourceType)((!SingletonMonoBehaviour<MapsLoopController>.singleton.isSkipLobby) ? 1 : 2));
				}
			}
			else if (SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Count > 0)
			{
				MainController mainController2 = SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters[0];
				if (mainController2 != null && mainController2.skinSource != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnVideoFirstFrameReady()
	{
		Texture mainTexture = loadingRawImage.mainTexture;
		RenderTexture renderTexture = new RenderTexture(mainTexture.width, mainTexture.height, 32);
		Graphics.Blit(mainTexture, renderTexture);
		RenderTexture.active = renderTexture;
		Texture2D texture2D = new Texture2D(RenderTexture.active.width, RenderTexture.active.height, TextureFormat.RGBA32, mipChain: false);
		texture2D.ReadPixels(new Rect(0f, 0f, RenderTexture.active.width, RenderTexture.active.height), 0, 0);
		RenderTexture.active = null;
		byte[] bytes = texture2D.EncodeToPNG();
		File.WriteAllBytes(Application.streamingAssetsPath + "/" + mapName + "_FirstFrame.png", bytes);
	}
}
