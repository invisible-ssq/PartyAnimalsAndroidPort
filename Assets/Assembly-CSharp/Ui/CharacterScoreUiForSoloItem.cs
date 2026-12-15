using System.Collections.Generic;
using System.Text;
using Character;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterScoreUiForSoloItem : MonoBehaviour, TeamScoreManager.ITeamScoreChangedCallbacks
{
	public CharacterScoreUiForSolo characterScoreUiForSolo;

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

	public RectTransform flareRectTransform;

	public CanvasGroup flareCanvasGroup;

	public RectTransform tempScoreRectTransform;

	public bool isSelf = false;

	protected bool m_ScoreAnimationRuning = false;

	protected int m_ScoreAnimationDes = 0;

	protected float m_ScoreAnimationTime = 0f;

	protected float m_ScoreAnimationLastTime = 0f;

	protected Queue<int> m_ScoreAnimationData = new Queue<int>();

	private Color m_BackgroundInitColor = Color.white;

	public Shadow rankShadow;

	public Shadow playerNameShadow;

	public Shadow scoreShadow;

	private float m_FontBaseScale = 0.5f;

	private RectTransform m_SelfRecttransform;

	private MainController m_MainController = null;

	private CanvasGroup m_CanvasGroup;

	public float scoreScaleFactor { get; set; }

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

	public RectTransform selfRectTransform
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

	private void OnEnable()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.AddTeamScoreChangedCallbacks(this);
		}
		if (mainController != null)
		{
			rankText.text = SingletonMonoBehaviour<TeamScoreManager>.singleton.GetTeamRank(mainController.teamIndex).ToString();
			SetScoreState(mainController.score);
		}
	}

	private void OnDisable()
	{
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreChangedCallbacks(this);
		}
		m_ScoreAnimationData.Clear();
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[name:{0}", base.gameObject.name);
		stringBuilder.AppendFormat(", InstanceID:{0}.]", GetInstanceID());
		return stringBuilder.ToString();
	}

	public void StartLogic()
	{
		scoreScaleFactor = 1f;
	}

	public virtual void UpdateLogic()
	{
	}

	public void DestroyLogic()
	{
		mainController = null;
		if (SingletonMonoBehaviour<TeamScoreManager>.singleton != null)
		{
			SingletonMonoBehaviour<TeamScoreManager>.singleton.RemoveTeamScoreChangedCallbacks(this);
		}
	}

	protected virtual void UpdateSelfAnimation(ref float scoreAnimationTime)
	{
	}

	protected virtual void UpdateNonSelfAnimation(ref float scoreAnimationTime)
	{
	}

	public virtual void SetStateByData(CharacterScoreUiForSolo.ExchangeData exchangeData)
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
	}

	public virtual void TweenPos(CharacterScoreUiForSolo.ExchangeData oriExchangeData, CharacterScoreUiForSolo.ExchangeData desExchangeData, float curveValue)
	{
		selfRectTransform.anchoredPosition = oriExchangeData.rootPosition + (desExchangeData.rootPosition - oriExchangeData.rootPosition) * curveValue;
		selfRectTransform.sizeDelta = oriExchangeData.rootSize + (desExchangeData.rootSize - oriExchangeData.rootSize) * curveValue;
		backgroundShadowRectTransform.sizeDelta = oriExchangeData.backgroundShadowSize + (desExchangeData.backgroundShadowSize - oriExchangeData.backgroundShadowSize) * curveValue;
		fontBaseScale = oriExchangeData.fontBaseScale + (desExchangeData.fontBaseScale - oriExchangeData.fontBaseScale) * curveValue;
		portraitImageRectTransform.sizeDelta = oriExchangeData.portraitSize + (desExchangeData.portraitSize - oriExchangeData.portraitSize) * curveValue;
		portraitImageRectTransform.anchoredPosition = oriExchangeData.portraitPosition + (desExchangeData.portraitPosition - oriExchangeData.portraitPosition) * curveValue;
		characterNameTextRectTransform.anchoredPosition = oriExchangeData.namePosition + (desExchangeData.namePosition - oriExchangeData.namePosition) * curveValue;
		backgroundImageRectTransform.sizeDelta = oriExchangeData.backgroundSize + (desExchangeData.backgroundSize - oriExchangeData.backgroundSize) * curveValue;
		characterNameTextRectTransform.sizeDelta = desExchangeData.nameSize;
		Color color = backgroundGoldImage.color;
		color.a = oriExchangeData.goldAlpha + (desExchangeData.goldAlpha - oriExchangeData.goldAlpha) * curveValue;
		backgroundGoldImage.color = color;
		rankText.color = HelperUtil.Lerp(oriExchangeData.rankColor, desExchangeData.rankColor, curveValue);
		characterNameText.color = HelperUtil.Lerp(oriExchangeData.nameColor, desExchangeData.nameColor, curveValue);
		rankShadow.effectColor = HelperUtil.Lerp(oriExchangeData.rankShadowColor, desExchangeData.rankShadowColor, curveValue);
		playerNameShadow.effectColor = HelperUtil.Lerp(oriExchangeData.nameShadowColor, desExchangeData.nameShadowColor, curveValue);
		scoreShadow.effectColor = HelperUtil.Lerp(oriExchangeData.scoreShadowColor, desExchangeData.scoreShadowColor, curveValue);
	}

	public virtual void FillExchangeData(ref CharacterScoreUiForSolo.ExchangeData exchangeData)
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
	}

	void TeamScoreManager.ITeamScoreChangedCallbacks.OnTeamScoreChangedCallback(int teamIndex, int score)
	{
		if (mainController != null && mainController.teamIndex == teamIndex)
		{
			m_ScoreAnimationData.Enqueue(score);
			Debug.LogFormat("[CharacterScoreUIForSoloItem] OnTeamScoreChangedCallback teamIndex:{0}, score:{1}", teamIndex, score);
		}
	}

	public virtual void SetScoreState(int score)
	{
	}

	public virtual void ResetValue()
	{
		canvasGroup.alpha = 0f;
		mainController = null;
		rankText.text = string.Empty;
		portraitImage.sprite = null;
		characterNameText.text = string.Empty;
	}
}
