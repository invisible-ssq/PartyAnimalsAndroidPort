using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class Button3DAnimation : SbBehaviour
{
	public float hoverLeftMeshOffset;

	public bool needHoverMesh;

	public Color normalColor;

	public Color pressedColor;

	public float pressedScaleZ;

	public MeshRenderer mesh;

	public float hoverBrightness;

	public float hoverEdgeRadioX;

	public float hoverEdgeRadioY;

	public Transform hoverMeshLeft;

	public Transform hoverMeshMiddle;

	public Transform hoverMeshRight;

	public Transform shadowTrans;

	public float shadowPressedAlpha;

	public float shadowNormalAlpha;

	protected MeshRenderer m_ShadowMesh;

	protected Image m_ShadowImage;

	protected MeshRenderer m_HoverMeshLeft;

	protected MeshRenderer m_HoverMeshMiddle;

	protected MeshRenderer m_HoverMeshRight;

	private Sequence m_HoverLeftSequence;

	private Sequence m_HoverMiddleSequence;

	private Sequence m_HoverRightSequence;

	private Sequence m_HoverFadeSequence;

	protected Sequence m_PressedSequence;

	private Vector3 m_OriginHoverMeshLeftScale;

	private Vector3 m_OriginHoverMeshMiddleScale;

	private Vector3 m_OriginHoverMeshRightScale;

	private Vector3 m_NewMaxHoverMeshLeftScale;

	private Vector3 m_NewMaxHoverMeshMiddleScale;

	private Vector3 m_NewMaxHoverMeshRightScale;

	private Vector3 m_NewMinHoverMeshLeftScale;

	private Vector3 m_NewMinHoverMeshMiddleScale;

	private Vector3 m_NewMinHoverMeshRightScale;

	protected float m_FadeInOutTime = 0.4f;

	private float m_BreathInTime = 0.8f;

	private float m_BreathOutTime = 1f;

	private float m_MinRadio = 0.7f;

	protected float m_HoverMeshLeftPosX;

	protected const float kAnimationTime = 0.15f;

	protected override void Awake()
	{
		base.Awake();
		if (needHoverMesh)
		{
			m_HoverMeshLeft = hoverMeshLeft.GetComponent<MeshRenderer>();
			m_HoverMeshMiddle = hoverMeshMiddle.GetComponent<MeshRenderer>();
			m_HoverMeshRight = hoverMeshRight.GetComponent<MeshRenderer>();
			m_OriginHoverMeshLeftScale = hoverMeshLeft.localScale;
			m_OriginHoverMeshMiddleScale = hoverMeshMiddle.localScale;
			m_OriginHoverMeshRightScale = hoverMeshRight.localScale;
			m_NewMaxHoverMeshLeftScale = new Vector3(m_OriginHoverMeshLeftScale.x * hoverEdgeRadioX, m_OriginHoverMeshLeftScale.y * hoverEdgeRadioY, m_OriginHoverMeshLeftScale.z);
			m_NewMaxHoverMeshMiddleScale = new Vector3(m_OriginHoverMeshMiddleScale.x, m_OriginHoverMeshMiddleScale.y * hoverEdgeRadioY, m_OriginHoverMeshMiddleScale.z);
			m_NewMaxHoverMeshRightScale = new Vector3(m_OriginHoverMeshRightScale.x * hoverEdgeRadioX, m_OriginHoverMeshRightScale.y * hoverEdgeRadioY, m_OriginHoverMeshRightScale.z);
			m_NewMinHoverMeshLeftScale = new Vector3(m_OriginHoverMeshLeftScale.x * (1f + (hoverEdgeRadioX - 1f) * m_MinRadio), m_OriginHoverMeshLeftScale.y * (1f + (hoverEdgeRadioY - 1f) * m_MinRadio), m_OriginHoverMeshLeftScale.z);
			m_NewMinHoverMeshMiddleScale = new Vector3(m_OriginHoverMeshMiddleScale.x, m_OriginHoverMeshMiddleScale.y * (1f + (hoverEdgeRadioY - 1f) * m_MinRadio), m_OriginHoverMeshMiddleScale.z);
			m_NewMinHoverMeshRightScale = new Vector3(m_OriginHoverMeshRightScale.x * (1f + (hoverEdgeRadioX - 1f) * m_MinRadio), m_OriginHoverMeshRightScale.y * (1f + (hoverEdgeRadioY - 1f) * m_MinRadio), m_OriginHoverMeshRightScale.z);
			m_HoverMeshLeftPosX = hoverMeshLeft.transform.localPosition.x;
		}
		if (shadowTrans != null)
		{
			m_ShadowMesh = shadowTrans.GetComponent<MeshRenderer>();
			m_ShadowImage = shadowTrans.GetComponent<Image>();
		}
	}

	protected virtual void OnDestroy()
	{
		HelperUtil.KillTween(m_HoverLeftSequence);
		HelperUtil.KillTween(m_HoverMiddleSequence);
		HelperUtil.KillTween(m_HoverRightSequence);
		HelperUtil.KillTween(m_HoverFadeSequence);
		HelperUtil.KillTween(m_PressedSequence);
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		PressDownAnim();
		PauseAllHoverAnim();
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		PressUpAnim();
		if (!m_SpriteButton.isHovering)
		{
			KillAllHoverAnim();
			NarrowHoverMesh(0f);
			FadeInHoverMesh(0f);
		}
		else
		{
			PlayAllHoverAnim();
		}
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		if (m_SpriteButton.isPressing)
		{
			FadeInHoverMesh(0.15f);
			PressDownAnim();
		}
		else
		{
			FadeInHoverMesh(0f);
			ExpandHoverMesh();
		}
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		PressUpAnim();
		if (m_SpriteButton.isPressing)
		{
			FadeOutHoverMesh(0.15f);
		}
		else
		{
			NarrowHoverMesh(m_FadeInOutTime);
		}
	}

	protected void ExpandHoverMesh()
	{
		if (needHoverMesh)
		{
			KillAllHoverAnim();
			m_HoverLeftSequence = DOTween.Sequence();
			m_HoverLeftSequence.Append(hoverMeshLeft.DOScale(m_NewMaxHoverMeshLeftScale, m_FadeInOutTime));
			m_HoverLeftSequence.Join(hoverMeshMiddle.DOScale(m_NewMaxHoverMeshMiddleScale, m_FadeInOutTime));
			m_HoverLeftSequence.Join(hoverMeshRight.DOScale(m_NewMaxHoverMeshRightScale, m_FadeInOutTime));
			m_HoverLeftSequence.SetEase(Ease.OutQuart);
			m_HoverLeftSequence.OnComplete(delegate
			{
				m_HoverLeftSequence = DOTween.Sequence();
				m_HoverLeftSequence.Append(hoverMeshLeft.DOScale(m_NewMinHoverMeshLeftScale, m_BreathOutTime));
				m_HoverLeftSequence.Append(hoverMeshLeft.DOScale(m_NewMaxHoverMeshLeftScale, m_BreathInTime));
				m_HoverLeftSequence.SetEase(Ease.InOutQuad);
				m_HoverLeftSequence.SetLoops(-1);
				m_HoverMiddleSequence = DOTween.Sequence();
				m_HoverMiddleSequence.Append(hoverMeshMiddle.DOScale(m_NewMinHoverMeshMiddleScale, m_BreathOutTime));
				m_HoverMiddleSequence.Append(hoverMeshMiddle.DOScale(m_NewMaxHoverMeshMiddleScale, m_BreathInTime));
				m_HoverMiddleSequence.SetEase(Ease.InOutQuad);
				m_HoverMiddleSequence.SetLoops(-1);
				m_HoverRightSequence = DOTween.Sequence();
				m_HoverRightSequence.Append(hoverMeshRight.DOScale(m_NewMinHoverMeshRightScale, m_BreathOutTime));
				m_HoverRightSequence.Append(hoverMeshRight.DOScale(m_NewMaxHoverMeshRightScale, m_BreathInTime));
				m_HoverRightSequence.SetEase(Ease.InOutQuad);
				m_HoverRightSequence.SetLoops(-1);
			});
		}
	}

	protected void NarrowHoverMesh(float time)
	{
		if (needHoverMesh)
		{
			KillAllHoverAnim();
			m_HoverLeftSequence = DOTween.Sequence();
			m_HoverLeftSequence.Append(hoverMeshLeft.DOScale(m_OriginHoverMeshLeftScale, time));
			m_HoverLeftSequence.Join(hoverMeshMiddle.DOScale(m_OriginHoverMeshMiddleScale, time));
			m_HoverLeftSequence.Join(hoverMeshRight.DOScale(m_OriginHoverMeshRightScale, time));
			m_HoverLeftSequence.SetEase(Ease.OutQuart);
		}
	}

	protected void FadeInHoverMesh(float time)
	{
		FadeHoverMesh(1f, time);
	}

	protected void FadeOutHoverMesh(float time)
	{
		FadeHoverMesh(0f, time);
	}

	private void FadeHoverMesh(float alpha, float time)
	{
		if (needHoverMesh)
		{
			HelperUtil.KillTween(m_HoverFadeSequence);
			m_HoverFadeSequence = DOTween.Sequence();
			m_HoverFadeSequence.Append(m_HoverMeshLeft.material.DOFade(alpha, time));
			m_HoverFadeSequence.Join(m_HoverMeshMiddle.material.DOFade(alpha, time));
			m_HoverFadeSequence.Join(m_HoverMeshRight.material.DOFade(alpha, time));
		}
	}

	protected void PauseAllHoverAnim()
	{
		if (needHoverMesh)
		{
			if (m_HoverLeftSequence != null && m_HoverLeftSequence.active)
			{
				m_HoverLeftSequence.Pause();
			}
			if (m_HoverMiddleSequence != null && m_HoverMiddleSequence.active)
			{
				m_HoverMiddleSequence.Pause();
			}
			if (m_HoverRightSequence != null && m_HoverRightSequence.active)
			{
				m_HoverRightSequence.Pause();
			}
		}
	}

	protected void PlayAllHoverAnim()
	{
		if (needHoverMesh)
		{
			if (m_HoverLeftSequence != null && m_HoverLeftSequence.active)
			{
				m_HoverLeftSequence.Play();
			}
			if (m_HoverMiddleSequence != null && m_HoverMiddleSequence.active)
			{
				m_HoverMiddleSequence.Play();
			}
			if (m_HoverRightSequence != null && m_HoverRightSequence.active)
			{
				m_HoverRightSequence.Play();
			}
		}
	}

	protected void KillAllHoverAnim()
	{
		if (needHoverMesh)
		{
			HelperUtil.KillTween(m_HoverLeftSequence);
			HelperUtil.KillTween(m_HoverMiddleSequence);
			HelperUtil.KillTween(m_HoverRightSequence);
		}
	}

	protected void PressDownAnim()
	{
		PressAnim(pressedScaleZ, pressedColor, isPressDown: true);
	}

	protected void PressUpAnim(Action onComplete = null, float animTime = 0.15f)
	{
		PressAnim(1f, normalColor, isPressDown: false, onComplete, animTime);
	}

	protected virtual void PressAnim(float scaleValue, Color color, bool isPressDown, Action onComplete = null, float animTime = 0.15f)
	{
		HelperUtil.KillTween(m_PressedSequence);
		m_PressedSequence = DOTween.Sequence();
		m_PressedSequence.Append(base.transform.DOScaleZ(scaleValue, animTime));
		m_PressedSequence.Join(mesh.material.DOColor(color, animTime));
		if (isPressDown)
		{
			if (hoverLeftMeshOffset > 0f)
			{
				m_PressedSequence.Join(hoverMeshLeft.DOLocalMoveX(m_HoverMeshLeftPosX + hoverLeftMeshOffset, animTime));
			}
			if (m_ShadowMesh != null)
			{
				m_PressedSequence.Join(m_ShadowMesh.material.DOFade(shadowPressedAlpha, animTime));
			}
			if (m_ShadowImage != null)
			{
				m_PressedSequence.Join(m_ShadowImage.DOFade(shadowPressedAlpha, animTime));
			}
		}
		else
		{
			if (hoverLeftMeshOffset > 0f)
			{
				m_PressedSequence.Join(hoverMeshLeft.DOLocalMoveX(m_HoverMeshLeftPosX, animTime));
			}
			if (m_ShadowMesh != null)
			{
				m_PressedSequence.Join(m_ShadowMesh.material.DOFade(shadowNormalAlpha, animTime));
			}
			if (m_ShadowImage != null)
			{
				m_PressedSequence.Join(m_ShadowImage.DOFade(shadowNormalAlpha, animTime));
			}
		}
		m_PressedSequence.OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	public void ButtonUpAnim()
	{
		OnButtonUp(isSelected: false);
	}

	public void ButtonDownAnim()
	{
		OnButtonDown(isSelected: false);
	}
}
