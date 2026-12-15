using Character;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterInGameStatusUiRoot : MonoBehaviour, CamTargetManager.ICamTargetChangeCallBacks, MainController.IMaxPowerMultiByDrinkChangedCallback
{
	private static readonly Vector2 kSpriteWidthRatio = new Vector2(20f, 20f);

	public Image skinImage;

	public Image backgroundImage;

	public Image powerImage;

	public Image realPowerImage;

	public Image powerFullImage;

	public Image powerBlinkImage;

	public float powerFullDuration = 0.2f;

	public float powerNotEnoughDuration = 0.2f;

	public float thresholdToAnimate = 0.1f;

	public float stayDuration = 1f;

	public float tweenSpeed = 0.1f;

	[Header("Real power tween")]
	public float realPowerTweenSpeed = 0.05f;

	public float thresholdToTweenRealPower = 0.1f;

	public float thresholdForFullAnimation = 0.9f;

	public AnimationCurve powerFullCurve;

	public AnimationCurve powerFullScaleCurve;

	public AnimationCurve powerNotEnoughCurve;

	private SkinParameterData m_SkinParameterData = null;

	private MainController m_ObservingMainController;

	public float speed = 1f;

	public float beginDecreaseValue = 0.98f;

	public Shader greyShader;

	private float m_LerpValue = 0f;

	private float m_OriRatio = 1f;

	private float m_DesRatio = 1f;

	private float m_PowerForFullUi = 200f;

	private Sprite m_SkinSprite;

	private Sprite m_GreySkinSprite;

	private Material m_GreyMaterial;

	private bool m_IsExhaustion = false;

	private bool m_IsFullAnimationAvailable = false;

	private float m_PowerUiValueInLastFrame = 0f;

	private bool m_IsPowerFullAnimating = false;

	private float m_PowerFullCurrentTime = 0f;

	private Color m_PowerFullImageOriColor = Color.white;

	private float m_PowerNotEnoughCurrentTime = 0f;

	private Color m_PowerBlinkOriColor = Color.white;

	private bool m_IsTweening = false;

	private float m_TweenCurrentTime = 0f;

	private RectTransform m_BackgroundRectTransform;

	private RectTransform m_PowerBlinkRectTransform;

	private RectTransform m_PowerRedRectTransform;

	private RectTransform m_PowerRectTransform;

	private RectTransform m_PowerFullRectTransform;

	private Vector2 m_BackgroundOriSize;

	private Vector2 m_PowerBlinkOriSize;

	private Vector2 m_PowerRedOriSize;

	private Vector2 m_PowerOriSize;

	private Vector2 m_PowerFullOriSize;

	public MainController selfCharacter { get; set; }

	public CamTargetManager camTargetManager { get; set; }

	public SkinParameterData skinParameterData
	{
		get
		{
			return m_SkinParameterData;
		}
		set
		{
			if (m_SkinParameterData != value)
			{
				m_SkinParameterData = value;
				if (m_SkinParameterData != null)
				{
					m_PowerForFullUi *= (float)m_SkinParameterData.maxPower / 100f;
				}
			}
		}
	}

	private MainController observingMainController
	{
		get
		{
			return m_ObservingMainController;
		}
		set
		{
			if (!(m_ObservingMainController != value))
			{
				return;
			}
			if (observingMainController != null)
			{
				observingMainController.RemoveMaxPowerMultiByDrinkChangedCallback(this);
			}
			m_ObservingMainController = value;
			if (m_ObservingMainController != null)
			{
				base.gameObject.SetActive(value: true);
				m_SkinSprite = m_ObservingMainController.GetPortarit();
				if (m_SkinSprite != null)
				{
					int width = m_SkinSprite.texture.width;
					int height = m_SkinSprite.texture.height;
					RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0);
					Material material = Object.Instantiate(m_GreyMaterial);
					material.SetFloat("_BlendRatio", 1f);
					Graphics.Blit(m_SkinSprite.texture, temporary, material);
					RenderTexture.active = temporary;
					Texture2D texture2D = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false);
					texture2D.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
					texture2D.Apply();
					RenderTexture.ReleaseTemporary(temporary);
					RenderTexture.active = null;
					m_GreySkinSprite = Sprite.Create(texture2D, new Rect(0f, 0f, width, height), Vector2.zero);
				}
				SetWidthByMaxPower(m_ObservingMainController.maxPowerMultiByDrink);
				m_ObservingMainController.AddMaxPowerMultiByDrinkChangedCallback(this);
			}
		}
	}

	private void Awake()
	{
		m_BackgroundRectTransform = backgroundImage.GetComponent<RectTransform>();
		m_PowerBlinkRectTransform = powerBlinkImage.GetComponent<RectTransform>();
		m_PowerRedRectTransform = powerImage.GetComponent<RectTransform>();
		m_PowerRectTransform = realPowerImage.GetComponent<RectTransform>();
		m_PowerFullRectTransform = powerFullImage.GetComponent<RectTransform>();
		m_BackgroundOriSize = m_BackgroundRectTransform.sizeDelta;
		m_PowerBlinkOriSize = m_PowerBlinkRectTransform.sizeDelta;
		m_PowerRedOriSize = m_PowerRedRectTransform.sizeDelta;
		m_PowerOriSize = m_PowerRectTransform.sizeDelta;
		m_PowerFullOriSize = m_PowerFullRectTransform.sizeDelta;
		m_GreyMaterial = new Material(greyShader);
	}

	private void OnEnable()
	{
		if (observingMainController != null)
		{
			powerImage.fillAmount = (float)observingMainController.powerForDisplay / m_PowerForFullUi;
			realPowerImage.fillAmount = (float)observingMainController.powerForDisplay / m_PowerForFullUi;
		}
	}

	private void Start()
	{
		camTargetManager.AddCamCallbacks(this);
		observingMainController = (SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode ? null : selfCharacter);
		m_PowerFullImageOriColor = powerFullImage.color;
		powerFullImage.gameObject.SetActive(value: false);
		m_PowerBlinkOriColor = powerBlinkImage.color;
	}

	private void Update()
	{
		if (observingMainController == null)
		{
			base.gameObject.SetActive(value: false);
			return;
		}
		float num = observingMainController.powerForDisplay;
		if (observingMainController.GetIsCharacterDead())
		{
			realPowerImage.fillAmount = 0f;
			powerImage.fillAmount = 0f;
			skinImage.sprite = m_GreySkinSprite;
			return;
		}
		float num2 = num / m_PowerForFullUi;
		if (num2 < realPowerImage.fillAmount && Mathf.Abs(num2 - realPowerImage.fillAmount) < thresholdToTweenRealPower)
		{
			realPowerImage.fillAmount = Mathf.Max(num2, realPowerImage.fillAmount - Time.unscaledDeltaTime * realPowerTweenSpeed);
		}
		else
		{
			realPowerImage.fillAmount = num2;
		}
		float fillAmount = powerImage.fillAmount;
		if (num2 < fillAmount && Mathf.Abs(fillAmount - num2) >= thresholdToAnimate)
		{
			if (!m_IsTweening)
			{
				m_IsTweening = true;
				m_TweenCurrentTime = 0f;
			}
		}
		else
		{
			powerImage.fillAmount = num2;
		}
		if (m_IsTweening)
		{
			m_TweenCurrentTime += Time.unscaledDeltaTime;
			if (m_TweenCurrentTime >= stayDuration)
			{
				float num3 = Time.unscaledDeltaTime * tweenSpeed;
				fillAmount -= num3;
				if (fillAmount <= num2)
				{
					powerImage.fillAmount = num2;
					m_IsTweening = false;
				}
				else
				{
					powerImage.fillAmount = fillAmount;
				}
			}
		}
		if (realPowerImage.fillAmount <= 0f)
		{
			m_IsExhaustion = true;
			m_PowerNotEnoughCurrentTime = 0f;
		}
		if (realPowerImage.fillAmount < thresholdForFullAnimation)
		{
			m_IsFullAnimationAvailable = true;
		}
		if (m_PowerUiValueInLastFrame < 1f && realPowerImage.fillAmount >= 1f)
		{
			if (m_IsFullAnimationAvailable)
			{
				m_IsPowerFullAnimating = true;
				m_PowerFullCurrentTime = 0f;
				powerFullImage.gameObject.SetActive(value: true);
			}
			Color powerBlinkOriColor = m_PowerBlinkOriColor;
			powerBlinkOriColor.a = 0f;
			powerBlinkImage.color = powerBlinkOriColor;
			m_IsExhaustion = false;
		}
		if (m_IsPowerFullAnimating)
		{
			m_PowerFullCurrentTime += Time.unscaledDeltaTime;
			if (m_PowerFullCurrentTime < powerFullDuration)
			{
				float time = m_PowerFullCurrentTime / powerFullDuration;
				float a = powerFullCurve.Evaluate(time);
				Color powerFullImageOriColor = m_PowerFullImageOriColor;
				powerFullImageOriColor.a = a;
				powerFullImage.color = powerFullImageOriColor;
				a = powerFullScaleCurve.Evaluate(time);
				m_PowerRectTransform.localScale = new Vector3(a, a, 1f);
				m_PowerFullRectTransform.localScale = new Vector3(a, a, 1f);
			}
			else
			{
				m_IsPowerFullAnimating = false;
				m_IsFullAnimationAvailable = false;
				Color powerFullImageOriColor2 = m_PowerFullImageOriColor;
				powerFullImageOriColor2.a = 1f;
				powerFullImage.color = powerFullImageOriColor2;
				powerFullImage.gameObject.SetActive(value: false);
				m_PowerRectTransform.localScale = Vector3.one;
				m_PowerFullRectTransform.localScale = Vector3.one;
			}
		}
		m_PowerUiValueInLastFrame = realPowerImage.fillAmount;
		if (m_IsExhaustion)
		{
			m_PowerNotEnoughCurrentTime += Time.unscaledDeltaTime;
			if (m_PowerNotEnoughCurrentTime < powerNotEnoughDuration)
			{
				float time2 = m_PowerNotEnoughCurrentTime / powerNotEnoughDuration;
				float a2 = powerNotEnoughCurve.Evaluate(time2);
				Color powerBlinkOriColor2 = m_PowerBlinkOriColor;
				powerBlinkOriColor2.a = a2;
				powerBlinkImage.color = powerBlinkOriColor2;
			}
			else
			{
				m_PowerNotEnoughCurrentTime -= powerNotEnoughDuration;
			}
		}
		skinImage.sprite = m_SkinSprite;
	}

	private void OnDestroy()
	{
		if (camTargetManager != null)
		{
			camTargetManager.RemoveCamCallback(this);
		}
		observingMainController = null;
	}

	private void SetWidthByMaxPower(float maxPowerRatio)
	{
		Vector2 vector = (maxPowerRatio - 1f) * kSpriteWidthRatio;
		m_BackgroundRectTransform.sizeDelta = m_BackgroundOriSize + vector;
		m_PowerBlinkRectTransform.sizeDelta = m_PowerBlinkOriSize + vector;
		m_PowerRedRectTransform.sizeDelta = m_PowerRedOriSize + vector;
		m_PowerRectTransform.sizeDelta = m_PowerOriSize + vector;
		m_PowerFullRectTransform.sizeDelta = m_PowerFullOriSize + vector;
		m_PowerForFullUi = maxPowerRatio * 200f;
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnIsObservingChange(bool isObserving)
	{
		if (!isObserving && !SingletonMonoBehaviour<CharacterListManager>.singleton.isObserverMode)
		{
			observingMainController = selfCharacter;
		}
	}

	void CamTargetManager.ICamTargetChangeCallBacks.OnObserveTargetChange(MainController newTarget)
	{
		observingMainController = newTarget;
	}

	void MainController.IMaxPowerMultiByDrinkChangedCallback.OnMaxPowerMultiByDrinkChanged(float maxPowerMultiByDrink)
	{
		SetWidthByMaxPower(maxPowerMultiByDrink);
	}
}
