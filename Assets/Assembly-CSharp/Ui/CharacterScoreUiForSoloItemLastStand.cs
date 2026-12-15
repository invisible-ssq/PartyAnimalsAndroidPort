using System.Collections.Generic;
using System.Text;
using Character;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterScoreUiForSoloItemLastStand : MonoBehaviour
{
	private const int kMaxRound = 3;

	public RectTransform backgroundImageRectTransform;

	public Image backgroundGoldImage;

	public RectTransform backgroundShadowRectTransform;

	public Text rankText;

	public RectTransform rankTextRectTransform;

	public Image portraitImage;

	public RectTransform portraitImageRectTransform;

	public AutoStrText characterNameText;

	public RectTransform characterNameTextRectTransform;

	public RectTransform characterScoreRectTransform;

	public RectTransform tempScoreRectTransform;

	public bool isSelf = false;

	private int m_ScoreAnimationDes = 0;

	private Queue<int> m_ScoreAnimationData = new Queue<int>();

	public Shadow rankShadow;

	public Shadow playerNameShadow;

	public Shadow scoreShadow;

	public RectTransform[] starRootRectTransformArray = new RectTransform[3];

	public Image[] starImageArray = new Image[3];

	public Image[] normalImageArray = new Image[3];

	public RectTransform[] starImageTransformArray = new RectTransform[3];

	public RectTransform[] normalImageTransformArray = new RectTransform[3];

	private Image[] m_CrownImageArray = new Image[3];

	private float m_FontBaseScale = 0.5f;

	private RectTransform m_SelfRecttransform;

	private MainController m_MainController = null;

	private MainController m_LastShownMainController;

	private CanvasGroup m_CanvasGroup;

	private Sprite m_CrownSprite;

	private int m_ScoreIndex = 0;

	public float fontBaseScale
	{
		get
		{
			return m_FontBaseScale;
		}
		set
		{
			if (m_FontBaseScale != value)
			{
				m_FontBaseScale = value;
			}
		}
	}

	private RectTransform selfRectTransform
	{
		get
		{
			if (m_SelfRecttransform == null)
			{
				m_SelfRecttransform = GetComponent<RectTransform>();
			}
			return m_SelfRecttransform;
		}
	}

	public MainController mainController
	{
		get
		{
			return m_MainController;
		}
		set
		{
			if (m_MainController != value)
			{
				m_MainController = value;
				Debug.LogFormat("[CharacterScoreUIForSoloItem] mainController:{0}", m_MainController);
				if (m_MainController != null && SingletonMonoBehaviour<CharacterListManager>.singleton != null && SingletonMonoBehaviour<CharacterListManager>.singleton.allControlledCharacters.Contains(m_MainController))
				{
					isSelf = true;
				}
				else
				{
					isSelf = false;
				}
			}
		}
	}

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

	private Sprite crownSprite
	{
		get
		{
			if (m_CrownSprite == null && starImageArray.Length != 0)
			{
				Image image = starImageArray[0];
				Transform child = image.transform.GetChild(0);
				if (child != null)
				{
					image = child.GetComponent<Image>();
					m_CrownSprite = image.sprite;
				}
			}
			return m_CrownSprite;
		}
	}

	private void OnEnable()
	{
		if (mainController != null)
		{
			SetRank(SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(mainController.teamIndex));
			SetScoreState(mainController.score);
		}
	}

	public void UpdateLogic()
	{
		if (mainController == null)
		{
			portraitImage.sprite = null;
			characterNameText.text = string.Empty;
		}
		else if (m_LastShownMainController != mainController)
		{
			SkinColorData currentSkinColorData = mainController.GetCurrentSkinColorData();
			if (currentSkinColorData != null)
			{
				portraitImage.sprite = currentSkinColorData.sprite;
			}
			characterNameText.text = HelperUtil.GetDisplayName(mainController);
		}
		Vector3 localScale = new Vector3(fontBaseScale, fontBaseScale, 1f);
		rankTextRectTransform.localScale = localScale;
		characterNameTextRectTransform.localScale = localScale;
		backgroundGoldImage.gameObject.SetActive(isSelf);
		if (m_ScoreAnimationData.Count > 0)
		{
			m_ScoreAnimationDes = m_ScoreAnimationData.Dequeue();
			m_ScoreIndex = m_ScoreAnimationDes - 1;
			if (m_ScoreIndex >= 0 && m_ScoreIndex < 3)
			{
				starRootRectTransformArray[m_ScoreIndex].gameObject.SetActive(value: true);
				normalImageArray[m_ScoreIndex].gameObject.SetActive(value: false);
			}
		}
		m_LastShownMainController = mainController;
	}

	private void OnDisable()
	{
		m_ScoreAnimationData.Clear();
	}

	public void DestroyLogic()
	{
		mainController = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[name:{0}", base.gameObject.name);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	public void SetStateByData(CharacterScoreUiForSolo.ExchangeData exchangeData)
	{
		selfRectTransform.anchoredPosition = exchangeData.rootPosition;
		selfRectTransform.sizeDelta = exchangeData.rootSize;
		backgroundShadowRectTransform.sizeDelta = exchangeData.backgroundShadowSize;
		rankTextRectTransform.localScale = new Vector3(exchangeData.fontBaseScale, exchangeData.fontBaseScale, 1f);
		portraitImageRectTransform.sizeDelta = exchangeData.portraitSize;
		portraitImageRectTransform.anchoredPosition = exchangeData.portraitPosition;
		fontBaseScale = exchangeData.fontBaseScale;
		characterNameTextRectTransform.anchoredPosition = exchangeData.namePosition;
		backgroundImageRectTransform.sizeDelta = exchangeData.backgroundSize;
		characterNameTextRectTransform.sizeDelta = exchangeData.nameSize;
		Color color = backgroundGoldImage.color;
		color.a = exchangeData.goldAlpha;
		backgroundGoldImage.color = color;
		rankText.color = exchangeData.rankColor;
		characterNameText.color = exchangeData.nameColor;
		rankShadow.effectColor = exchangeData.rankShadowColor;
		playerNameShadow.effectColor = exchangeData.nameShadowColor;
		scoreShadow.effectColor = exchangeData.scoreShadowColor;
		for (int i = 0; i < 3; i++)
		{
			Image image = normalImageArray[i];
			image.color = exchangeData.circleColor;
			RectTransform rectTransform = normalImageTransformArray[i];
			rectTransform.localScale = exchangeData.circleSize;
			rectTransform = starImageTransformArray[i];
			rectTransform.localScale = exchangeData.starScale;
		}
		for (int j = 0; j < 3; j++)
		{
			Image crownImage = GetCrownImage(j);
			crownImage.sprite = exchangeData.crownSprite;
		}
	}

	public void FillExchangeData(ref CharacterScoreUiForSolo.ExchangeData exchangeData)
	{
		exchangeData.rootPosition = selfRectTransform.anchoredPosition;
		exchangeData.rootSize = selfRectTransform.sizeDelta;
		exchangeData.backgroundShadowSize = backgroundShadowRectTransform.sizeDelta;
		exchangeData.fontBaseScale = rankTextRectTransform.localScale.x;
		exchangeData.portraitSize = portraitImageRectTransform.sizeDelta;
		exchangeData.portraitPosition = portraitImageRectTransform.anchoredPosition;
		exchangeData.namePosition = characterNameTextRectTransform.anchoredPosition;
		exchangeData.backgroundSize = backgroundImageRectTransform.sizeDelta;
		exchangeData.goldAlpha = backgroundGoldImage.color.a;
		exchangeData.nameSize = characterNameTextRectTransform.sizeDelta;
		exchangeData.rankColor = rankText.color;
		exchangeData.nameColor = characterNameText.color;
		exchangeData.rankShadowColor = rankShadow.effectColor;
		exchangeData.nameShadowColor = playerNameShadow.effectColor;
		exchangeData.scoreShadowColor = scoreShadow.effectColor;
		exchangeData.backgroundGoldColor = backgroundGoldImage.color;
		exchangeData.circleSize = normalImageTransformArray[0].localScale;
		exchangeData.starScale = starImageTransformArray[0].localScale;
		exchangeData.circleColor = normalImageArray[0].color;
		exchangeData.crownSprite = crownSprite;
	}

	public void SetScoreState(int score)
	{
		for (int i = 0; i < 3; i++)
		{
			starRootRectTransformArray[i].gameObject.SetActive(i + 1 <= score);
			normalImageArray[i].gameObject.SetActive(i + 1 > score);
		}
	}

	public void ResetValue()
	{
		canvasGroup.alpha = 0f;
		mainController = null;
		rankText.text = string.Empty;
		portraitImage.sprite = null;
		characterNameText.text = string.Empty;
		for (int i = 0; i < 3; i++)
		{
			starRootRectTransformArray[i].gameObject.SetActive(value: false);
			normalImageArray[i].gameObject.SetActive(value: true);
		}
	}

	private Image GetCrownImage(int index)
	{
		if (m_CrownImageArray[index] == null)
		{
			Image image = starImageArray[index];
			Transform child = image.transform.GetChild(0);
			if (child != null)
			{
				m_CrownImageArray[index] = child.GetComponent<Image>();
			}
		}
		return m_CrownImageArray[index];
	}

	public void GetNewScoreData()
	{
		if (mainController != null && mainController.teamIndex != 0)
		{
			int teamScore = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamScore(mainController.teamIndex);
			if (teamScore > 0)
			{
				m_ScoreAnimationData.Enqueue(teamScore);
			}
		}
	}

	public void SetRank(int rank)
	{
		if (rankText != null)
		{
			rankText.text = rank.ToString();
		}
	}
}
