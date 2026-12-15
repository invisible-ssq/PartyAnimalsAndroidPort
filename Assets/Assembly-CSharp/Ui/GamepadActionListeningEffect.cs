using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class GamepadActionListeningEffect : MonoBehaviour
{
	public string floatSoundId;

	public string dropSoundId;

	public float firstExpandTime = 0.4f;

	public float expandTime = 1f;

	public float shrinkTime = 0.8f;

	public float lastShrinkTime = 0.4f;

	public float listeningScaleMax = 1.02f;

	public float listeningScaleMin = 0.98f;

	[Header("Hover")]
	public Image listeningHoverImage;

	[Header("Shadow")]
	public Image shadowImage;

	public float shadowScaleMax = 1f;

	public float shadowScaleMin = 1f;

	public Vector3 shadowScaleMaxPositionOffset;

	public Vector3 shadowScaleMinPositionOffset;

	public float shadowScaleMaxAlpha = 1f;

	public float shadowScaleMinAlpha = 1f;

	[Header("Mask")]
	public Image maskImage;

	private Sequence m_PopupSequence;

	private RectTransform m_RectTransform;

	private Vector3 m_OriScale;

	private RectTransform m_ShadowRectTransform;

	private Vector3 m_OriShadowPosition;

	private Vector3 m_OriShadowScale;

	private float m_OriShadowAlpha;

	private OptionsControlRoot m_OptionsControlRoot;

	private Tweener m_MaskTweener;

	private void Awake()
	{
		m_RectTransform = GetComponent<RectTransform>();
		m_OriScale = m_RectTransform.localScale;
		if (shadowImage != null)
		{
			m_ShadowRectTransform = shadowImage.rectTransform;
			m_OriShadowPosition = m_ShadowRectTransform.localPosition;
			m_OriShadowScale = m_ShadowRectTransform.localScale;
			m_OriShadowAlpha = shadowImage.color.a;
		}
		m_OptionsControlRoot = GetComponentInParent<OptionsControlRoot>();
		m_OptionsControlRoot.AddListeningEffect(this);
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_PopupSequence);
		HelperUtil.KillTween(m_MaskTweener);
	}

	public void OnListeningStart()
	{
		PlaySound(floatSoundId);
		HelperUtil.KillTween(m_PopupSequence);
		m_PopupSequence = DOTween.Sequence();
		m_PopupSequence.Append(m_RectTransform.DOScale(m_OriScale * listeningScaleMax, firstExpandTime));
		if (listeningHoverImage != null)
		{
			m_PopupSequence.Join(listeningHoverImage.DOFade(1f, firstExpandTime));
		}
		if (m_ShadowRectTransform != null)
		{
			m_PopupSequence.Join(m_ShadowRectTransform.DOLocalMove(m_OriShadowPosition + shadowScaleMaxPositionOffset, firstExpandTime));
			m_PopupSequence.Join(m_ShadowRectTransform.DOScale(m_OriShadowScale * shadowScaleMax, firstExpandTime));
			m_PopupSequence.Join(shadowImage.DOFade(shadowScaleMaxAlpha, firstExpandTime));
		}
		m_PopupSequence.SetEase(Ease.OutQuart);
		m_PopupSequence.OnComplete(delegate
		{
			m_PopupSequence = DOTween.Sequence();
			m_PopupSequence.Append(m_RectTransform.DOScale(m_OriScale * listeningScaleMin, shrinkTime));
			if (m_ShadowRectTransform != null)
			{
				m_PopupSequence.Join(m_ShadowRectTransform.DOLocalMove(m_OriShadowPosition + shadowScaleMinPositionOffset, shrinkTime));
				m_PopupSequence.Join(m_ShadowRectTransform.DOScale(m_OriShadowScale * shadowScaleMin, shrinkTime));
				m_PopupSequence.Join(shadowImage.DOFade(shadowScaleMinAlpha, shrinkTime));
			}
			m_PopupSequence.Append(m_RectTransform.DOScale(m_OriScale * listeningScaleMax, expandTime));
			if (m_ShadowRectTransform != null)
			{
				m_PopupSequence.Join(m_ShadowRectTransform.DOLocalMove(m_OriShadowPosition + shadowScaleMaxPositionOffset, expandTime));
				m_PopupSequence.Join(m_ShadowRectTransform.DOScale(m_OriShadowScale * shadowScaleMax, expandTime));
				m_PopupSequence.Join(shadowImage.DOFade(shadowScaleMaxAlpha, expandTime));
			}
			m_PopupSequence.SetEase(Ease.InOutQuad);
			m_PopupSequence.SetLoops(-1);
		});
		m_OptionsControlRoot.ShowItemMask(this);
	}

	public void OnListeningStop()
	{
		PlaySound(dropSoundId);
		HelperUtil.KillTween(m_PopupSequence);
		m_PopupSequence = DOTween.Sequence();
		m_PopupSequence.Append(m_RectTransform.DOScale(m_OriScale, lastShrinkTime));
		if (listeningHoverImage != null)
		{
			m_PopupSequence.Join(listeningHoverImage.DOFade(0f, lastShrinkTime));
		}
		if (m_ShadowRectTransform != null)
		{
			m_PopupSequence.Join(m_ShadowRectTransform.DOLocalMove(m_OriShadowPosition, lastShrinkTime));
			m_PopupSequence.Join(m_ShadowRectTransform.DOScale(m_OriShadowScale, lastShrinkTime));
			m_PopupSequence.Join(shadowImage.DOFade(m_OriShadowAlpha, lastShrinkTime));
		}
		m_PopupSequence.SetEase(Ease.OutQuart);
		m_PopupSequence.OnComplete(delegate
		{
			m_PopupSequence = null;
		});
		m_OptionsControlRoot.HideAllItemMask();
	}

	public void FadeInMask()
	{
		m_MaskTweener?.Kill();
		if (maskImage != null)
		{
			m_MaskTweener = maskImage.DOFade(0.16f, 0.15f);
		}
	}

	public void FadeOutMask()
	{
		m_MaskTweener?.Kill();
		if (maskImage != null)
		{
			m_MaskTweener = maskImage.DOFade(0f, 0.1f);
		}
	}

	private void PlaySound(string soundId)
	{
		if (!(soundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(soundId);
		}
	}
}
