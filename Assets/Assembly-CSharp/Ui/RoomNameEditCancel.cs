using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RoomNameEditCancel : Button3DAnimation
{
	public Image icon;

	public RoomNameEdit roomNameEdit;

	private Color m_NormalMeshColor;

	private Color m_FadeMeshColor;

	private Color m_NormalHoverColor;

	private Color m_FadeHoverColor;

	private Color m_NormalShadowColor;

	private Color m_FadeShadowColor;

	private Sequence m_Fade;

	private Image m_Image;

	protected override void Awake()
	{
		base.Awake();
		m_Image = GetComponent<Image>();
		Color color = (m_NormalMeshColor = mesh.material.color);
		m_FadeMeshColor = new Color(color.r, color.g, color.b, 0f);
		color = (m_NormalHoverColor = m_HoverMeshLeft.material.color);
		m_FadeHoverColor = new Color(color.r, color.g, color.b, 0f);
		if (m_ShadowMesh != null)
		{
			color = (m_NormalShadowColor = m_ShadowMesh.material.color);
			m_FadeShadowColor = new Color(color.r, color.g, color.b, 0f);
		}
		if (m_ShadowImage != null)
		{
			color = (m_NormalShadowColor = m_ShadowImage.color);
			m_FadeShadowColor = new Color(color.r, color.g, color.b, 0f);
		}
		FadeOut(0f);
		AddButtonSubmittedAction(OnSubmit);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_Fade);
	}

	protected override void OnButtonUp(bool isSelected)
	{
		Action onComplete = null;
		if (!m_SpriteButton.isHovering)
		{
			KillAllHoverAnim();
			NarrowHoverMesh(0f);
			FadeInHoverMesh(0f);
		}
		else
		{
			onComplete = delegate
			{
				roomNameEdit.EditDone(isAccept: false);
			};
		}
		PressUpAnim(onComplete);
	}

	private void OnSubmit(bool isSelected)
	{
		PressUpAnim(delegate
		{
			roomNameEdit.EditDone(isAccept: false);
		});
	}

	protected override void OnButtonExited(bool isSelected)
	{
		if (m_Image.raycastTarget)
		{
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
	}

	public void FadeIn(float time)
	{
		HelperUtil.KillTween(m_Fade);
		m_Fade = DOTween.Sequence();
		m_Fade.Append(mesh.material.DOColor(m_NormalMeshColor, time));
		m_Fade.Join(icon.DOFade(1f, time));
		m_Fade.Join(m_HoverMeshLeft.material.DOColor(m_NormalHoverColor, time));
		m_Fade.Join(m_HoverMeshMiddle.material.DOColor(m_NormalHoverColor, time));
		m_Fade.Join(m_HoverMeshRight.material.DOColor(m_NormalHoverColor, time));
		if (m_ShadowMesh != null)
		{
			m_Fade.Join(m_ShadowMesh.material.DOColor(m_NormalShadowColor, time));
		}
		if (m_ShadowImage != null)
		{
			m_Fade.Join(m_ShadowImage.DOColor(m_NormalShadowColor, time));
		}
		m_Fade.OnComplete(delegate
		{
			m_Image.raycastTarget = true;
		});
	}

	public void FadeOut(float time)
	{
		m_Image.raycastTarget = false;
		HelperUtil.KillTween(m_Fade);
		m_Fade = DOTween.Sequence();
		m_Fade.Append(mesh.material.DOColor(m_FadeMeshColor, time));
		m_Fade.Join(icon.DOFade(0f, time));
		m_Fade.Join(m_HoverMeshLeft.material.DOColor(m_FadeHoverColor, time));
		m_Fade.Join(m_HoverMeshMiddle.material.DOColor(m_FadeHoverColor, time));
		m_Fade.Join(m_HoverMeshRight.material.DOColor(m_FadeHoverColor, time));
		if (m_ShadowMesh != null)
		{
			m_Fade.Join(m_ShadowMesh.material.DOColor(m_FadeShadowColor, time));
		}
		if (m_ShadowImage != null)
		{
			m_Fade.Join(m_ShadowImage.DOColor(m_FadeShadowColor, time));
		}
		NarrowHoverMesh(0f);
	}
}
