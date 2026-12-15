using DG.Tweening.Core.Easing;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterScoreUiForSoloItemDeathMatch : CharacterScoreUiForSoloItem
{
	public Text characterScore;

	public Text tempScoreText;

	public Image cutOffLineImage;

	public RectTransform cutOffLineRectTransform;

	public override void UpdateLogic()
	{
		if (base.mainController == null)
		{
			portraitImage.sprite = null;
			characterNameText.text = string.Empty;
			if (characterScore.text != string.Empty)
			{
				characterScore.text = string.Empty;
				Debug.LogFormat("[CharacterScoreUIForSoloItem] UpdateLogic string.Empty");
			}
		}
		else
		{
			SkinColorData currentSkinColorData = base.mainController.GetCurrentSkinColorData();
			if (currentSkinColorData != null)
			{
				portraitImage.sprite = currentSkinColorData.sprite;
			}
			characterNameText.text = HelperUtil.GetDisplayName(base.mainController);
		}
		Vector3 localScale = new Vector3(base.fontBaseScale, base.fontBaseScale, 1f);
		rankTextRectTransform.localScale = localScale;
		characterNameTextRectTransform.localScale = localScale;
		if (isSelf)
		{
			backgroundGoldImage.gameObject.SetActive(value: true);
			characterScoreRectTransform.localScale = new Vector3(base.fontBaseScale * base.scoreScaleFactor, base.fontBaseScale * base.scoreScaleFactor, 1f);
		}
		else
		{
			backgroundGoldImage.gameObject.SetActive(value: false);
			characterScoreRectTransform.localScale = localScale;
			if (tempScoreRectTransform != null)
			{
				tempScoreRectTransform.localScale = localScale;
			}
		}
		if (m_ScoreAnimationData.Count > 0 && !m_ScoreAnimationRuning)
		{
			m_ScoreAnimationRuning = true;
			m_ScoreAnimationDes = m_ScoreAnimationData.Dequeue();
			InitScoreAnimationState();
		}
		if (m_ScoreAnimationRuning)
		{
			if (isSelf)
			{
				UpdateSelfAnimation(ref m_ScoreAnimationTime);
			}
			else
			{
				UpdateNonSelfAnimation(ref m_ScoreAnimationTime);
			}
		}
	}

	protected override void UpdateSelfAnimation(ref float scoreAnimationTime)
	{
		scoreAnimationTime += Time.unscaledDeltaTime;
		if (scoreAnimationTime <= characterScoreUiForSolo.selfScoreAnimationDuration)
		{
			if (scoreAnimationTime >= characterScoreUiForSolo.scoreTextChangeTime && characterScore.text != m_ScoreAnimationDes.ToString())
			{
				characterScore.text = m_ScoreAnimationDes.ToString();
				Debug.LogFormat("[CharacterScoreUIForSoloItem] UpdateSelfAnimation self:{0}", m_ScoreAnimationDes);
			}
			float time = scoreAnimationTime / characterScoreUiForSolo.selfScoreAnimationDuration;
			float num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.flareScaleCurve.Evaluate(time);
			flareRectTransform.localScale = new Vector3(num, num, 1f);
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.flareAlphaCurve.Evaluate(time);
			flareCanvasGroup.alpha = num;
			base.scoreScaleFactor = SingletonMonoBehaviour<UiAnimationConfig>.singleton.valueScaleCurve.Evaluate(time);
			num = SingletonMonoBehaviour<UiAnimationConfig>.singleton.rootScaleCurve.Evaluate(time);
			base.transform.localScale = new Vector3(num, num, 1f);
		}
		else
		{
			m_ScoreAnimationRuning = false;
			m_ScoreAnimationTime = 0f;
		}
		m_ScoreAnimationLastTime = scoreAnimationTime;
	}

	protected override void UpdateNonSelfAnimation(ref float scoreAnimationTime)
	{
		scoreAnimationTime += Time.unscaledDeltaTime;
		if (scoreAnimationTime <= characterScoreUiForSolo.nonSelfScoreAnimationDuration)
		{
			float num = EaseManager.Evaluate(characterScoreUiForSolo.nonSelfScoreAnimationEase, null, scoreAnimationTime, characterScoreUiForSolo.nonSelfScoreAnimationDuration, 0f, 0f);
			characterScoreRectTransform.anchoredPosition = characterScoreUiForSolo.nonSelfScoreAnimationDesPosition + characterScoreUiForSolo.nonSelfScoreAnimationPositionOffset * num;
			if (tempScoreRectTransform != null)
			{
				tempScoreRectTransform.anchoredPosition = characterScoreUiForSolo.nonSelfScoreAnimationOriPosition + characterScoreUiForSolo.nonSelfScoreAnimationPositionOffset * num;
			}
		}
		else
		{
			m_ScoreAnimationRuning = false;
			m_ScoreAnimationTime = 0f;
			if (characterScore.text != m_ScoreAnimationDes.ToString())
			{
				characterScore.text = m_ScoreAnimationDes.ToString();
				Debug.LogFormat("[CharacterScoreUIForSoloItem] UpdateNonSelfAnimation non self:{0}", m_ScoreAnimationDes);
			}
			characterScoreRectTransform.anchoredPosition = characterScoreUiForSolo.nonSelfScoreAnimationDesPosition;
			if (tempScoreRectTransform != null)
			{
				tempScoreRectTransform.anchoredPosition = characterScoreUiForSolo.nonSelfScoreAnimationOriPosition;
			}
		}
		m_ScoreAnimationLastTime = scoreAnimationTime;
	}

	public override void SetStateByData(CharacterScoreUiForSolo.ExchangeData exchangeData)
	{
		base.SetStateByData(exchangeData);
		characterScore.color = exchangeData.scoreColor;
		cutOffLineRectTransform.sizeDelta = exchangeData.cutOffLineSize;
		cutOffLineImage.color = exchangeData.cutOffLineColor;
	}

	public override void TweenPos(CharacterScoreUiForSolo.ExchangeData oriExchangeData, CharacterScoreUiForSolo.ExchangeData desExchangeData, float curveValue)
	{
		base.TweenPos(oriExchangeData, desExchangeData, curveValue);
		characterScore.color = HelperUtil.Lerp(oriExchangeData.scoreColor, desExchangeData.scoreColor, curveValue);
		cutOffLineRectTransform.sizeDelta = oriExchangeData.cutOffLineSize + (desExchangeData.cutOffLineSize - oriExchangeData.cutOffLineSize) * curveValue;
		cutOffLineImage.color = HelperUtil.Lerp(oriExchangeData.cutOffLineColor, desExchangeData.cutOffLineColor, curveValue);
	}

	public override void FillExchangeData(ref CharacterScoreUiForSolo.ExchangeData exchangeData)
	{
		base.FillExchangeData(ref exchangeData);
		exchangeData.scoreColor = characterScore.color;
		exchangeData.cutOffLineSize = cutOffLineRectTransform.sizeDelta;
		exchangeData.cutOffLineColor = cutOffLineImage.color;
	}

	public override void SetScoreState(int score)
	{
		characterScore.text = score.ToString();
	}

	public override void ResetValue()
	{
		base.ResetValue();
		characterScore.text = string.Empty;
		if (tempScoreText != null)
		{
			tempScoreText.text = string.Empty;
		}
	}

	private void InitScoreAnimationState()
	{
		m_ScoreAnimationTime = 0f;
		if (tempScoreText != null)
		{
			tempScoreText.text = m_ScoreAnimationDes.ToString();
		}
	}
}
