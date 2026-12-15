using System;
using DG.Tweening;
using UnityEngine;

namespace Ui;

public class RoomItemScript : MonoBehaviour
{
	public CanvasGroup displayPanel;

	public MeshRenderer roomItemList;

	public MeshRenderer roomItemShadow;

	public MeshRenderer[] roomItemHovers;

	public RoomUiItem roomUiItem;

	public RoomItem3DAnimation roomItem3DAnimation;

	private bool m_NeedFade;

	private Sequence m_Sequence;

	private float m_AnimationTime = 0.15f;

	public bool needFade
	{
		get
		{
			return m_NeedFade;
		}
		set
		{
			if (m_NeedFade != value)
			{
				m_NeedFade = value;
				if (!m_NeedFade)
				{
					HelperUtil.KillTween(m_Sequence);
					SetDisplayItemsAlpha(0f);
				}
			}
		}
	}

	private void Awake()
	{
		m_AnimationTime = SingletonMonoBehaviour<UiAnimationConfig>.singleton.roomItemFadeTime;
		SetDisplayItemsAlpha(0f);
		needFade = true;
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Sequence);
	}

	public void SetDisplayItemsAlpha(float alpha, float hoverAlpha = 0f)
	{
		if (displayPanel != null)
		{
			displayPanel.alpha = alpha;
		}
		Color white = Color.white;
		if (roomItemList != null)
		{
			Material material = roomItemList.material;
			white = material.color;
			material.color = new Color(white.r, white.g, white.b, alpha);
		}
		if (roomItemShadow != null)
		{
			Material material2 = roomItemShadow.material;
			white = material2.color;
			material2.color = new Color(white.r, white.g, white.b, alpha);
		}
		for (int i = 0; i < roomItemHovers.Length; i++)
		{
			MeshRenderer meshRenderer = roomItemHovers[i];
			if (meshRenderer != null)
			{
				Material material3 = meshRenderer.material;
				white = material3.color;
				material3.color = new Color(white.r, white.g, white.b, hoverAlpha);
			}
		}
	}

	public float GetRoomItemAlpha()
	{
		return roomItemList.material.color.a;
	}

	public void FadeIn()
	{
		if (needFade)
		{
			HelperUtil.KillTween(m_Sequence);
			m_Sequence = DOTween.Sequence();
			m_Sequence.Append(displayPanel.DOFade(1f, m_AnimationTime));
			m_Sequence.Join(roomItemList.material.DOFade(1f, m_AnimationTime));
			m_Sequence.Join(roomItemShadow.material.DOFade(1f, m_AnimationTime));
			for (int i = 0; i < roomItemHovers.Length; i++)
			{
				MeshRenderer meshRenderer = roomItemHovers[i];
				m_Sequence.Insert(m_AnimationTime * 0.75f, meshRenderer.material.DOFade(1f, m_AnimationTime * 0.25f));
			}
		}
	}

	public void FadeOut(Action onComplete = null)
	{
		if (!needFade)
		{
			return;
		}
		HelperUtil.KillTween(m_Sequence);
		m_Sequence = DOTween.Sequence();
		m_Sequence.Append(displayPanel.DOFade(0f, m_AnimationTime));
		m_Sequence.Join(roomItemList.material.DOFade(0f, m_AnimationTime));
		m_Sequence.Join(roomItemShadow.material.DOFade(0f, m_AnimationTime));
		for (int i = 0; i < roomItemHovers.Length; i++)
		{
			MeshRenderer meshRenderer = roomItemHovers[i];
			m_Sequence.Join(meshRenderer.material.DOFade(0f, m_AnimationTime * 0.25f));
		}
		m_Sequence.OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}
}
