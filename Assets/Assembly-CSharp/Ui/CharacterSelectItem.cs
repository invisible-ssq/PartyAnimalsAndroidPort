using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class CharacterSelectItem : SbBehaviour
{
	public Vector3 normalHoverScale = new Vector3(0.85f, 0.85f, 0.85f);

	public Vector3 maxHoverScale = new Vector3(1.02f, 1.02f, 1.02f);

	public Vector3 minHoverScale = new Vector3(0.98f, 0.98f, 0.98f);

	public Vector3 freezeHoverScale = Vector3.one;

	public AnimationCurve scaleDownAnimCurve;

	public AnimationCurve scaleUpAnimCurve;

	public GameObject lockIcon;

	public Transform hoverImageTrans;

	public Vector3 pressDownScale;

	public Vector3 pressUpScale;

	public Image iconImage;

	public float animationTime;

	public Vector2 scaleUpSizeDelta;

	public List<CanvasGroup> playerIndicators;

	public List<Image> indicatorReadyIcons;

	public List<Text> indicatorTexts;

	public Color readyColor;

	public Color unreadyColor;

	private List<Tweener> m_FadeTweeners;

	private List<Sequence> m_ReadySequences;

	private PlayerIndicatorState m_PlayerIndicatorState;

	private Vector2 m_OriSizeDelta;

	private Image m_HoverImage;

	private Sequence m_HoverSequence;

	private Sequence m_PressSequence;

	private Tweener m_HoverFade;

	private float m_FadeInOutTime = 0.4f;

	private float m_BreathInTime = 0.8f;

	private float m_BreathOutTime = 1f;

	public bool owned = true;

	public Image raycastTargetImage { get; set; }

	public CharacterSelectRoot characterSelectRoot { get; set; }

	protected override void Awake()
	{
		base.Awake();
		m_OriSizeDelta = ((RectTransform)base.transform).sizeDelta;
		raycastTargetImage = GetComponent<Image>();
		m_HoverImage = hoverImageTrans.GetComponent<Image>();
		m_FadeTweeners = new List<Tweener>();
		m_ReadySequences = new List<Sequence>();
		FadeOutAllIndicatorsInstant();
		FadeOutAllIndicatorReadyIconsInstant();
		m_PlayerIndicatorState.ResetPlayerIndicator();
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_HoverSequence);
		HelperUtil.KillTween(m_PressSequence);
		HelperUtil.KillTween(m_HoverFade);
		foreach (Tweener fadeTweener in m_FadeTweeners)
		{
			HelperUtil.KillTween(fadeTweener);
		}
		foreach (Sequence readySequence in m_ReadySequences)
		{
			HelperUtil.KillTween(readySequence);
		}
	}

	private void ExpandHover()
	{
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(hoverImageTrans.DOScale(maxHoverScale, m_FadeInOutTime).SetEase(Ease.OutQuart)).OnComplete(delegate
		{
			m_HoverSequence = DOTween.Sequence();
			m_HoverSequence.Append(hoverImageTrans.DOScale(minHoverScale, m_BreathOutTime).SetEase(Ease.InOutQuad));
			m_HoverSequence.Append(hoverImageTrans.DOScale(maxHoverScale, m_BreathInTime).SetEase(Ease.InOutQuad));
			m_HoverSequence.SetLoops(-1);
		});
	}

	private void NarrowHover()
	{
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(hoverImageTrans.DOScale(normalHoverScale, m_FadeInOutTime).SetEase(Ease.OutQuart));
	}

	private void FreezeHover()
	{
		HelperUtil.KillTween(m_HoverSequence);
		m_HoverSequence = DOTween.Sequence();
		m_HoverSequence.Append(hoverImageTrans.DOScale(freezeHoverScale, m_FadeInOutTime).SetEase(Ease.OutQuart));
	}

	private void FadeOutHover(float time)
	{
		FadeHover(0f, time);
	}

	private void FadeInHover(float time)
	{
		FadeHover(1f, time);
	}

	private void FadeHover(float alpha, float time)
	{
		HelperUtil.KillTween(m_HoverFade);
		m_HoverFade = m_HoverImage.DOFade(alpha, time);
	}

	private void ScaleAnim(Vector3 targetScale, bool isScaleUp)
	{
		if (!(base.transform == null))
		{
			HelperUtil.KillTween(m_PressSequence);
			AnimationCurve animCurve;
			Vector2 oriSizeDelta;
			if (isScaleUp)
			{
				animCurve = scaleUpAnimCurve;
				oriSizeDelta = scaleUpSizeDelta;
			}
			else
			{
				animCurve = scaleDownAnimCurve;
				oriSizeDelta = m_OriSizeDelta;
			}
			m_PressSequence = DOTween.Sequence();
			m_PressSequence.Append(base.transform.DOScale(targetScale, animationTime).SetEase(animCurve));
			m_PressSequence.Join((base.transform as RectTransform).DOSizeDelta(oriSizeDelta, animationTime).SetEase(animCurve));
		}
	}

	public void UpdatePlayerIndicator(int localIndex, bool isReady)
	{
		if (characterSelectRoot.isMultiLocalPlayer)
		{
			FadeReadyIcon(localIndex, isReady);
		}
	}

	public void UpdateState(int localIndex, bool selected)
	{
		if (characterSelectRoot.isMultiLocalPlayer)
		{
			if (selected)
			{
				m_PlayerIndicatorState[(int)Mathf.Pow(2f, localIndex - 1)] = true;
				FadeInPlayerIndicator(localIndex);
				SetSelected(selected);
				if (m_SpriteButton.isHovering)
				{
					ExpandHover();
				}
				else
				{
					FreezeHover();
				}
				ScaleAnim(pressUpScale, isScaleUp: true);
				return;
			}
			m_PlayerIndicatorState[(int)Mathf.Pow(2f, localIndex - 1)] = false;
			FadeOutPlayerIndicator(localIndex);
			if (GetSelected())
			{
				if (!m_PlayerIndicatorState.isAnyPlayerIndicatorShow())
				{
					SetSelected(selected);
					NarrowHover();
					ScaleAnim(Vector3.one, isScaleUp: false);
				}
			}
			else
			{
				NarrowHover();
				ScaleAnim(Vector3.one, isScaleUp: false);
			}
			return;
		}
		SetSelected(selected);
		if (selected)
		{
			if (m_SpriteButton.isHovering)
			{
				ExpandHover();
			}
			else
			{
				FreezeHover();
			}
			ScaleAnim(pressUpScale, isScaleUp: true);
		}
		else
		{
			NarrowHover();
			ScaleAnim(Vector3.one, isScaleUp: false);
		}
	}

	private void FadeOutAllIndicatorReadyIconsInstant()
	{
		m_ReadySequences.Clear();
		for (int i = 0; i < indicatorReadyIcons.Count; i++)
		{
			Image target = indicatorReadyIcons[i];
			Text target2 = indicatorTexts[i];
			Sequence sequence = DOTween.Sequence();
			sequence.Append(target.DOFade(0f, 0f));
			sequence.Join(target2.DOColor(unreadyColor, 0f));
			m_ReadySequences.Add(sequence);
		}
	}

	private void FadeReadyIcon(int localIndex, bool isReady)
	{
		if (localIndex - 1 >= 0 && localIndex - 1 < indicatorReadyIcons.Count)
		{
			Image target = indicatorReadyIcons[localIndex - 1];
			Text target2 = indicatorTexts[localIndex - 1];
			Sequence sequence = m_ReadySequences[localIndex - 1];
			HelperUtil.KillTween(sequence);
			sequence.Append(target.DOFade(isReady ? 1 : 0, animationTime / 3f));
			sequence.Join(target2.DOColor(isReady ? readyColor : unreadyColor, animationTime / 3f));
		}
	}

	private void FadeOutAllIndicatorsInstant()
	{
		m_FadeTweeners.Clear();
		for (int i = 0; i < playerIndicators.Count; i++)
		{
			CanvasGroup target = playerIndicators[i];
			TweenerCore<float, float, FloatOptions> item = target.DOFade(0f, 0f);
			m_FadeTweeners.Add(item);
		}
	}

	private void FadeInPlayerIndicator(int localIndex)
	{
		if (localIndex - 1 >= 0 && localIndex - 1 < playerIndicators.Count)
		{
			CanvasGroup target = playerIndicators[localIndex - 1];
			Tweener tween = m_FadeTweeners[localIndex - 1];
			HelperUtil.KillTween(tween);
			tween = target.DOFade(1f, animationTime / 3f);
		}
	}

	private void FadeOutPlayerIndicator(int localIndex)
	{
		if (localIndex - 1 >= 0 && localIndex - 1 < playerIndicators.Count)
		{
			CanvasGroup target = playerIndicators[localIndex - 1];
			Tweener tween = m_FadeTweeners[localIndex - 1];
			HelperUtil.KillTween(tween);
			tween = target.DOFade(0f, animationTime / 3f);
		}
	}

	public void ShowLockIcon(bool isShow)
	{
		lockIcon.SetActive(isShow);
	}
}
