using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using AssetBundles;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace Ui;

public class NextRound : MonoBehaviour
{
	public Image readyImage;

	public Image goImage;

	public Image blastImage;

	[Header("黄色、灰色圆膨胀")]
	public RectTransform yellowRectTransform;

	public RectTransform greyRectTransform;

	public AnimationCurve circleExpandCurve;

	public float yellowCircleBorderWidthDuration = 0.4f;

	public float greyCircleBorderWidthDuration = 0.4f;

	public float greyCircleBorderWidthDelay = 0.1f;

	[Header("ROUND X")]
	public float interval_1_3 = 0.5f;

	public RectTransform roundXRectTransform;

	public CanvasGroup roundXCanvasGroup;

	public Image tensImage;

	public Image onesImage;

	public AnimationCurve positionCurve;

	public float positionDuration = 0.5f;

	public float fadeInDuration = 0.1f;

	[Header("遮罩、黄色圆、灰色圆、ROUND X收缩")]
	public float interval_3_4 = 1.2f;

	public AnimationCurve circleShrinkCurve;

	public float circleShrinkDuration = 0.5f;

	public float yellowCircleShrinkDelay = 0.1f;

	public AnimationCurve roundXShrinkCurve;

	public float roundXShrinkDuration = 0.25f;

	public float roundXFadeOutDuration = 0.1f;

	[Header("READY")]
	public float interval_4_7 = 0.25f;

	public AnimationCurve readyShrinkCurve;

	public float readyShrinkDuration = 0.3f;

	public float readyFadeInDuration = 0.1f;

	public float readyStayTime = 1f;

	[Header("Go")]
	public float interval_7_8 = 1f;

	public float goStayTime = 1f;

	[Header("Blast")]
	public float blastDuration = 0.4f;

	public float selfImageFadeOutDuration = 0.1f;

	[Header("间隔")]
	public float interval_8_9 = 0.95f;

	[Header("Sound")]
	public string circleWipeInSoundId;

	public string roundTitleSoundId;

	public string circleWipeOutSoundId;

	public string readySoundId;

	public string goSoundId;

	public string titlePopSoundId;

	private Vector2 m_CanvasSize;

	private Canvas m_Canvas;

	private RectTransform m_ReadyRectTransform;

	private ProceduralImage m_YellowProceduralImage;

	private ProceduralImage m_GreyProceduralImage;

	private Sprite[] m_BlastSpriteArray;

	private int m_CurrentSpriteIndex = 0;

	private List<Sprite> m_RoundIndexSpriteList = new List<Sprite>();

	private float m_RoundXOriPosX;

	private float m_MaxWidthHeight;

	private float m_CurrentTime;

	private float m_LastTime;

	private bool m_IsDestroyed = false;

	private Vector2 canvasSize
	{
		get
		{
			return m_CanvasSize;
		}
		set
		{
			if (m_CanvasSize != value)
			{
				m_CanvasSize = value;
			}
		}
	}

	private void Awake()
	{
		m_Canvas = GetComponentInParent<Canvas>();
		canvasSize = m_Canvas.GetComponent<RectTransform>().sizeDelta;
		m_MaxWidthHeight = (float)Math.Sqrt(canvasSize.x * canvasSize.x + canvasSize.y * canvasSize.y) + 100f;
		yellowRectTransform.sizeDelta = new Vector2(m_MaxWidthHeight, m_MaxWidthHeight);
		greyRectTransform.sizeDelta = new Vector2(m_MaxWidthHeight, m_MaxWidthHeight);
		m_YellowProceduralImage = yellowRectTransform.GetComponent<ProceduralImage>();
		m_GreyProceduralImage = greyRectTransform.GetComponent<ProceduralImage>();
		m_YellowProceduralImage.BorderWidth = 1f;
		m_GreyProceduralImage.BorderWidth = 1f;
		m_RoundXOriPosX = roundXRectTransform.anchoredPosition.x;
		m_ReadyRectTransform = readyImage.GetComponent<RectTransform>();
		roundXCanvasGroup.alpha = 0f;
		m_BlastSpriteArray = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Transition_Blast");
		Sprite[] array = AssetBundleManager.LoadSubAssets<Sprite>("ui", "Transition_ReadyGo");
		foreach (Sprite sprite in array)
		{
			if (Regex.IsMatch(sprite.name, "_\\d"))
			{
				m_RoundIndexSpriteList.Add(sprite);
			}
		}
		int num = SingletonMonoBehaviour<GameStateManager>.singleton.currentRoundIndex + 1;
		int index = num % 10;
		onesImage.sprite = m_RoundIndexSpriteList[index];
		int num2 = num / 10;
		if (num2 > 0)
		{
			tensImage.gameObject.SetActive(value: true);
			tensImage.sprite = m_RoundIndexSpriteList[num2];
		}
		else
		{
			tensImage.gameObject.SetActive(value: false);
		}
	}

	private void Start()
	{
		if (!(circleWipeInSoundId == ""))
		{
			float fadeTime = Mathf.Max(yellowCircleBorderWidthDuration, greyCircleBorderWidthDelay + greyCircleBorderWidthDuration);
			SingletonMonoBehaviour<SoundManager>.singleton.FadeCharacterAndSFXGroupsGain(fadeTime, 0f);
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(circleWipeInSoundId);
		}
	}

	private void Update()
	{
		if (m_IsDestroyed)
		{
			return;
		}
		m_CurrentTime += Time.unscaledDeltaTime;
		float currentTime = m_CurrentTime;
		UpdateCircleBorderWidth(currentTime, yellowCircleBorderWidthDuration, m_YellowProceduralImage);
		if (currentTime > greyCircleBorderWidthDelay)
		{
			UpdateCircleBorderWidth(currentTime - greyCircleBorderWidthDelay, greyCircleBorderWidthDuration, m_GreyProceduralImage);
		}
		else
		{
			m_GreyProceduralImage.BorderWidth = 1f;
		}
		currentTime -= interval_1_3;
		if (currentTime > 0f)
		{
			if (m_CurrentTime > interval_1_3 && m_LastTime <= interval_1_3 && roundTitleSoundId != "")
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(roundTitleSoundId);
			}
			float time = currentTime / positionDuration;
			float num = positionCurve.Evaluate(time);
			float x = (1f - num) * m_RoundXOriPosX;
			roundXRectTransform.anchoredPosition = new Vector2(x, 0f);
			float alpha = Mathf.Lerp(0f, 1f, currentTime / fadeInDuration);
			roundXCanvasGroup.alpha = alpha;
		}
		currentTime -= interval_3_4;
		if (currentTime > 0f)
		{
			if (m_CurrentTime > interval_1_3 + interval_3_4 && m_LastTime <= interval_1_3 + interval_3_4 && circleWipeOutSoundId != "")
			{
				SingletonMonoBehaviour<SoundManager>.singleton.FadeCharacterAndSFXGroupsGain(circleShrinkDuration + yellowCircleShrinkDelay, 1f);
				SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(circleWipeOutSoundId);
			}
			UpdateCircleShrink(currentTime, circleShrinkDuration, greyRectTransform);
			if (currentTime > yellowCircleShrinkDelay)
			{
				UpdateCircleShrink(currentTime - yellowCircleShrinkDelay, circleShrinkDuration, yellowRectTransform);
			}
			float time2 = currentTime / roundXShrinkDuration;
			float num2 = roundXShrinkCurve.Evaluate(time2);
			roundXRectTransform.localScale = new Vector3(num2, num2, 1f);
			time2 = currentTime / roundXFadeOutDuration;
			float alpha2 = Mathf.Lerp(1f, 0f, time2);
			roundXCanvasGroup.alpha = alpha2;
		}
		currentTime -= interval_4_7;
		readyImage.gameObject.SetActive(currentTime > 0f && currentTime <= readyStayTime);
		if (m_CurrentTime > interval_1_3 + interval_3_4 + interval_4_7 && m_LastTime <= interval_1_3 + interval_3_4 + interval_4_7 && readySoundId != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(readySoundId);
		}
		if (currentTime > 0f)
		{
			float time3 = currentTime / readyShrinkDuration;
			float num3 = readyShrinkCurve.Evaluate(time3);
			m_ReadyRectTransform.localScale = new Vector3(num3, num3, 1f);
			time3 = currentTime / readyFadeInDuration;
			float a = Mathf.Lerp(0f, 1f, time3);
			Color color = readyImage.color;
			color.a = a;
			readyImage.color = color;
		}
		currentTime -= interval_7_8;
		goImage.gameObject.SetActive(currentTime > 0f && currentTime <= goStayTime);
		if (m_CurrentTime > interval_1_3 + interval_3_4 + interval_4_7 + interval_7_8 && m_LastTime <= interval_1_3 + interval_3_4 + interval_4_7 + interval_7_8 && goSoundId != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(goSoundId);
		}
		currentTime -= interval_8_9;
		blastImage.gameObject.SetActive(currentTime > 0f && currentTime <= blastDuration);
		if (m_CurrentTime > interval_1_3 + interval_3_4 + interval_4_7 + interval_7_8 + interval_8_9 && m_LastTime <= interval_1_3 + interval_3_4 + interval_4_7 + interval_7_8 + interval_8_9 && titlePopSoundId != "")
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(titlePopSoundId);
		}
		if (currentTime > 0f)
		{
			float num4 = currentTime / blastDuration;
			int value = Mathf.RoundToInt(num4 * (float)m_BlastSpriteArray.Length);
			value = Mathf.Clamp(value, 0, m_BlastSpriteArray.Length - 1);
			blastImage.sprite = m_BlastSpriteArray[value];
			if (currentTime > blastDuration)
			{
				m_IsDestroyed = true;
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
			}
		}
		m_LastTime = m_CurrentTime;
	}

	private void UpdateCircleBorderWidth(float currentTime, float duration, ProceduralImage proceduralImage)
	{
		if (currentTime <= duration)
		{
			float time = currentTime / duration;
			float t = circleExpandCurve.Evaluate(time);
			float borderWidth = Mathf.Lerp(1f, m_MaxWidthHeight * 0.5f, t);
			proceduralImage.BorderWidth = borderWidth;
		}
		else
		{
			proceduralImage.BorderWidth = m_MaxWidthHeight * 0.5f;
		}
	}

	private void UpdateCircleShrink(float currentTime, float duration, RectTransform rectTransform)
	{
		if (currentTime <= duration)
		{
			float time = currentTime / duration;
			float t = circleShrinkCurve.Evaluate(time);
			float num = Mathf.Lerp(m_MaxWidthHeight, 0f, t);
			rectTransform.sizeDelta = new Vector2(num, num);
		}
		else
		{
			rectTransform.sizeDelta = Vector2.zero;
		}
	}
}
