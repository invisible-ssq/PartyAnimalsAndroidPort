using AssetBundles;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class DisplayTime : MonoBehaviour
{
	public Text timeText;

	public Image frameImage2;

	public Image frameImage3;

	public Image backgroundImage2;

	public Image backgroundImage3;

	public Text tenText;

	public Text oneText;

	public Text oneBackupText;

	public float positioinForSolo = -380f;

	public float positionForFoloSpectator = -85f;

	public float positionForTeam = -280f;

	public Color backgroundOriColor;

	public Color backgroundNormalColor;

	public string zeroTimeStr = "0:00";

	public AnimationCurve scaleCurve;

	[Header("Normal")]
	public float fadeTime = 0.25f;

	[Header("Start")]
	public float fadeInDuration2 = 0.5f;

	public float scaleDelay2 = 1f;

	public float scaleDuration2 = 0.5f;

	public float spriteDelay2 = 1f;

	public float spriteDuration2 = 0.5f;

	public float changeColorDelay2 = 1.5f;

	public float changeColorDuration2 = 0.5f;

	public Vector3 backgroundOriScale2 = new Vector3(2f, 2f, 1f);

	public float stayTimeBeforeFadeOut = 2f;

	[Header("10秒")]
	public float fadeInDuration3 = 0.5f;

	public float scaleDelay3 = 1f;

	public float scaleDuration3 = 0.5f;

	public float spriteDelay3 = 1f;

	public float spriteDuration3 = 0.5f;

	public float changeColorDelay3 = 1.5f;

	public float changeColorDuration3 = 0.5f;

	public Vector3 backgroundOriScale3 = new Vector3(2f, 2f, 1f);

	public AnimationCurve countDownScaleAnimationCurve;

	public float countDownFadeInDuration = 0.25f;

	public float countDownFadeOutDuration = 0.25f;

	public float countDownScaleDuration = 0.5f;

	private CanvasGroup m_CanvasGroup;

	private RectTransform m_SelfRectTransform;

	private RectTransform m_BackgroundRectTransform2;

	private RectTransform m_BackgroundRectTransform3;

	private bool m_IsLessThenTen = false;

	private bool m_IsLessThenTenFading = false;

	private float m_LessThenTenFadingTime = 0f;

	private Text m_BackupOneText;

	private Text m_CurrentOneText;

	private RectTransform m_CurrentOneRectTransform;

	private int m_CurrentTextValue = 10;

	private int m_LastTextValue = 10;

	private float m_TextOriScale = 0.5f;

	private int m_FadeInType = 0;

	private bool m_IsFading = false;

	private float m_FadeInOutTime = 0f;

	private Sprite[] m_SpriteArray2;

	private int m_CurrentSpriteIndex2 = 0;

	private Sprite[] m_SpriteArray3;

	private int m_CurrentSpriteIndex3 = 0;

	private bool m_IsShow = false;

	private bool m_IsDestroyed = false;

	public CanvasGroup canvasGroup
	{
		get
		{
			if (m_CanvasGroup == null)
			{
				m_CanvasGroup = GetComponent<CanvasGroup>();
			}
			return m_CanvasGroup;
		}
	}

	public MainCanvas mainCanvas { get; set; }

	public bool isAutoFadeOut => m_IsShow && m_FadeInType == 2;

	private void Awake()
	{
		m_SelfRectTransform = GetComponent<RectTransform>();
		m_BackgroundRectTransform2 = backgroundImage2.GetComponent<RectTransform>();
		m_BackgroundRectTransform3 = backgroundImage3.GetComponent<RectTransform>();
		m_CurrentOneText = oneBackupText;
		m_CurrentOneRectTransform = m_CurrentOneText.GetComponent<RectTransform>();
		m_BackupOneText = oneText;
		Color color = m_CurrentOneText.color;
		color.a = 0f;
		m_CurrentOneText.color = color;
		color = m_BackupOneText.color;
		color.a = 0f;
		m_BackupOneText.color = color;
		m_TextOriScale = m_CurrentOneRectTransform.localScale.x;
		m_SpriteArray2 = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Transition_Time_Minute");
		m_SpriteArray3 = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Transition_Time_Second");
	}

	private void Update()
	{
		if (m_IsDestroyed)
		{
			return;
		}
		float num = 0f;
		if (SingletonMonoBehaviour<BaseGameController>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton != null && SingletonMonoBehaviour<GameStateManager>.singleton.currentGameState == GameStateManager.GameState.Ongoing)
		{
			num = SingletonMonoBehaviour<BaseGameController>.singleton.gameTimeCountingDown;
		}
		timeText.text = CurremtTimeToString(num);
		if (mainCanvas != null && mainCanvas.characterUiRoot != null)
		{
			Vector2 anchoredPosition = m_SelfRectTransform.anchoredPosition;
			if (mainCanvas.characterUiRoot.characterScoreUIForSolo != null)
			{
				anchoredPosition.y = positioinForSolo;
			}
			else if (mainCanvas.characterUiRoot.characterScoreUIForTeam != null)
			{
				anchoredPosition.y = positionForTeam;
			}
			else
			{
				anchoredPosition.y = positionForFoloSpectator;
			}
			m_SelfRectTransform.anchoredPosition = anchoredPosition;
		}
		if (m_IsFading)
		{
			m_FadeInOutTime += Time.unscaledDeltaTime;
			if (m_IsShow)
			{
				if (m_FadeInType == 1)
				{
					float fadeInOutTime = m_FadeInOutTime;
					if (fadeInOutTime > 0f && fadeInOutTime <= fadeTime)
					{
						float t = fadeInOutTime / fadeTime;
						float alpha = Mathf.Lerp(0f, 1f, t);
						canvasGroup.alpha = alpha;
					}
				}
				else if (m_FadeInType == 2)
				{
					float fadeInOutTime = m_FadeInOutTime;
					if (fadeInOutTime > 0f && fadeInOutTime <= fadeInDuration2)
					{
						float t = fadeInOutTime / fadeInDuration2;
						float alpha = Mathf.Lerp(0f, 1f, t);
						canvasGroup.alpha = alpha;
					}
					fadeInOutTime = m_FadeInOutTime - scaleDelay2;
					if (fadeInOutTime > 0f && fadeInOutTime <= scaleDuration2)
					{
						float t = fadeInOutTime / scaleDuration2;
						float alpha = scaleCurve.Evaluate(t);
						Vector3 localScale = Vector3.Lerp(backgroundOriScale2, Vector3.one, alpha);
						m_BackgroundRectTransform2.localScale = localScale;
					}
					fadeInOutTime = m_FadeInOutTime - spriteDelay2;
					if (fadeInOutTime > 0f)
					{
						if (fadeInOutTime <= spriteDuration2)
						{
							float t = fadeInOutTime / spriteDuration2;
							int value = Mathf.RoundToInt(t * (float)m_SpriteArray2.Length);
							value = Mathf.Clamp(value, 0, m_SpriteArray2.Length - 1);
							frameImage2.sprite = m_SpriteArray2[value];
						}
						else
						{
							frameImage2.gameObject.SetActive(value: false);
						}
					}
					fadeInOutTime = m_FadeInOutTime - changeColorDelay2;
					if (fadeInOutTime > 0f && fadeInOutTime <= changeColorDuration2)
					{
						float t = fadeInOutTime / changeColorDuration2;
						Color color = Color.Lerp(backgroundOriColor, backgroundNormalColor, t);
						backgroundImage2.color = color;
					}
					if (fadeInOutTime > stayTimeBeforeFadeOut)
					{
						FadeOut();
					}
				}
				else if (m_FadeInType == 3)
				{
					float fadeInOutTime = m_FadeInOutTime;
					if (fadeInOutTime > 0f && fadeInOutTime <= fadeInDuration3)
					{
						float t = fadeInOutTime / fadeInDuration3;
						float alpha = Mathf.Lerp(0f, 1f, t);
						Color color2 = backgroundOriColor;
						color2.a = alpha;
						backgroundImage3.color = color2;
					}
					fadeInOutTime = m_FadeInOutTime - scaleDelay3;
					if (fadeInOutTime > 0f && fadeInOutTime <= scaleDuration3)
					{
						float t = fadeInOutTime / scaleDuration3;
						float alpha = scaleCurve.Evaluate(t);
						Vector3 localScale2 = Vector3.Lerp(backgroundOriScale3, Vector3.one, alpha);
						m_BackgroundRectTransform3.localScale = localScale2;
					}
					fadeInOutTime = m_FadeInOutTime - spriteDelay3;
					if (fadeInOutTime > 0f)
					{
						if (fadeInOutTime <= spriteDuration3)
						{
							float t = fadeInOutTime / spriteDuration3;
							int value2 = Mathf.RoundToInt(t * (float)m_SpriteArray3.Length);
							value2 = Mathf.Clamp(value2, 0, m_SpriteArray3.Length - 1);
							frameImage3.sprite = m_SpriteArray3[value2];
						}
						else
						{
							frameImage3.gameObject.SetActive(value: false);
						}
					}
					fadeInOutTime = m_FadeInOutTime - changeColorDelay3;
					if (fadeInOutTime > 0f && fadeInOutTime <= changeColorDuration3)
					{
						float t = fadeInOutTime / changeColorDuration3;
						Color color3 = Color.Lerp(backgroundOriColor, backgroundNormalColor, t);
						backgroundImage3.color = color3;
					}
					if (fadeInOutTime > changeColorDuration3)
					{
						m_IsFading = false;
					}
				}
			}
			else
			{
				float fadeInOutTime = m_FadeInOutTime;
				if (fadeInOutTime > 0f)
				{
					if (fadeInOutTime <= fadeTime)
					{
						float t = fadeInOutTime / fadeTime;
						float alpha = Mathf.Lerp(1f, 0f, t);
						canvasGroup.alpha = alpha;
					}
					else
					{
						DestroySelf();
					}
				}
			}
		}
		if (!m_IsLessThenTen)
		{
			return;
		}
		m_CurrentTextValue = Mathf.RoundToInt(num);
		if (m_CurrentTextValue != m_LastTextValue)
		{
			m_IsLessThenTenFading = true;
			m_LessThenTenFadingTime = 0f;
			Text backupOneText = m_BackupOneText;
			m_BackupOneText = m_CurrentOneText;
			m_CurrentOneText = backupOneText;
			m_CurrentOneRectTransform = m_CurrentOneText.GetComponent<RectTransform>();
			m_CurrentOneText.text = m_CurrentTextValue.ToString();
			if (!SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.PlayCountingDownLessThanTen(m_CurrentTextValue);
			}
		}
		if (m_IsLessThenTenFading)
		{
			m_LessThenTenFadingTime += Time.unscaledDeltaTime;
			Text text = (tenText ? tenText : m_BackupOneText);
			Color color4 = text.color;
			if (m_LessThenTenFadingTime <= countDownFadeOutDuration)
			{
				float num2 = m_LessThenTenFadingTime / countDownFadeOutDuration;
				color4.a = 1f - num2;
				text.color = color4;
			}
			else
			{
				color4.a = 0f;
				text.color = color4;
				if (tenText != null)
				{
					Object.Destroy(tenText.gameObject);
				}
			}
			if (m_LessThenTenFadingTime <= countDownFadeInDuration)
			{
				float a = m_LessThenTenFadingTime / countDownFadeInDuration;
				Color color5 = m_CurrentOneText.color;
				color5.a = a;
				m_CurrentOneText.color = color5;
			}
			if (m_LessThenTenFadingTime <= countDownScaleDuration)
			{
				float time = m_LessThenTenFadingTime / countDownScaleDuration;
				float num3 = countDownScaleAnimationCurve.Evaluate(time);
				Vector3 localScale3 = new Vector3(num3 * m_TextOriScale, num3 * m_TextOriScale, 1f);
				m_CurrentOneRectTransform.localScale = localScale3;
			}
			if (m_LessThenTenFadingTime > countDownFadeInDuration && m_LessThenTenFadingTime > countDownFadeOutDuration && m_LessThenTenFadingTime > countDownScaleDuration)
			{
				m_IsLessThenTenFading = false;
			}
		}
		m_LastTextValue = m_CurrentTextValue;
	}

	public void FadeIn(int fadeInType)
	{
		if (!m_IsShow)
		{
			Debug.Log($"[DisplayTime] FadeIn fadeInType:{fadeInType}");
			m_IsShow = true;
			m_IsFading = true;
			m_FadeInOutTime = 0f;
			m_FadeInType = fadeInType;
			frameImage2.gameObject.SetActive(fadeInType == 2);
			m_IsLessThenTen = fadeInType == 3;
			if (m_FadeInType == 1)
			{
				canvasGroup.alpha = 1f;
				backgroundImage2.gameObject.SetActive(value: true);
				m_BackgroundRectTransform2.localScale = Vector3.one;
				backgroundImage2.color = backgroundNormalColor;
				backgroundImage3.gameObject.SetActive(value: false);
				canvasGroup.alpha = 0f;
			}
			else if (m_FadeInType == 2)
			{
				canvasGroup.alpha = 0f;
				m_BackgroundRectTransform2.localScale = backgroundOriScale2;
				backgroundImage2.gameObject.SetActive(value: true);
				backgroundImage2.color = backgroundOriColor;
				backgroundImage3.gameObject.SetActive(value: false);
			}
			else if (m_FadeInType == 3)
			{
				canvasGroup.alpha = 1f;
				backgroundImage2.gameObject.SetActive(value: false);
				m_BackgroundRectTransform3.localScale = backgroundOriScale3;
				backgroundImage3.gameObject.SetActive(value: true);
				Color color = backgroundOriColor;
				color.a = 0f;
				backgroundImage3.color = color;
			}
		}
	}

	public void FadeOut()
	{
		if (m_IsShow)
		{
			Debug.Log("[DisplayTime] FadeOut");
			m_IsShow = false;
			m_IsFading = true;
			m_FadeInOutTime = 0f;
		}
	}

	private void DestroySelf()
	{
		m_IsDestroyed = true;
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private string CurremtTimeToString(float timeLeft)
	{
		if (timeLeft <= 0f)
		{
			return zeroTimeStr;
		}
		string text = ((int)timeLeft / 60).ToString();
		string text2 = ((int)timeLeft % 60).ToString();
		if (text2.Length == 1)
		{
			text2 = "0" + text2;
		}
		return text + ":" + text2;
	}
}
