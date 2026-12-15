using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HeoScrollRect : ScrollRect
{
	public float heoScrollVelocityY;

	private bool m_IsAllowDragging = true;

	private float m_ContentValue;

	private ScrollViewTemplate m_ScrollView;

	private Sequence m_ContentScrollingSequence;

	private Sequence m_ContentSuspendSequence;

	private float m_AnimationTime = 0.5f;

	private int m_TargetScrollRowNum;

	private HeoScrollbar m_HeoScrollbar;

	private bool m_NeedSnap;

	private bool m_IsScrolling;

	private bool m_IsOutOfBound;

	protected override void Awake()
	{
		m_ScrollView = GetComponent<ScrollViewTemplate>();
		m_HeoScrollbar = m_ScrollView.scrollbar.GetComponent<HeoScrollbar>();
	}

	private void Update()
	{
		if (m_IsScrolling)
		{
			if (m_ContentScrollingSequence != null && m_ContentScrollingSequence.active)
			{
				m_ContentScrollingSequence.Kill();
				m_ContentScrollingSequence = null;
				m_IsOutOfBound = false;
			}
			if (!(base.velocity.y < 0f))
			{
				heoScrollVelocityY = 1f;
			}
			else
			{
				heoScrollVelocityY = -1f;
			}
		}
		if (m_NeedSnap && Mathf.Abs(base.velocity.y) < m_ScrollView.velocityDelta)
		{
			if (m_ScrollView.Contentrect.childCount == 0)
			{
				return;
			}
			bool flag = base.velocity.y < 0f;
			int num = -(int)(base.velocity.y / (float)m_ScrollView.velocityRowRadio);
			if (!flag && !m_ScrollView.IsScrollViewOnTheTop())
			{
				num--;
			}
			base.velocity = new Vector2(0f, 0f);
			float firstItemAlpha = m_ScrollView.GetFirstItemAlpha();
			float num2 = ((Math.Abs(firstItemAlpha) < 0.01f) ? 1f : firstItemAlpha);
			float time = (m_IsOutOfBound ? (m_AnimationTime / 2f) : (m_AnimationTime + m_AnimationTime / 2f * num2));
			AnimateToTargetRow(flag, num, time, isDragging: true);
			m_NeedSnap = false;
			m_IsOutOfBound = false;
		}
		if (m_IsOutOfBound)
		{
			base.velocity = new Vector2(0f, 0f);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_ContentScrollingSequence);
		HelperUtil.KillTween(m_ContentSuspendSequence);
	}

	private void UpdateAnchoredPosition(float newAnchoredPositionY)
	{
		base.content.DOAnchorPosY(newAnchoredPositionY, m_AnimationTime / 2f).SetEase(Ease.OutQuart).OnComplete(delegate
		{
			m_IsOutOfBound = false;
			heoScrollVelocityY = 0f;
		});
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (m_IsAllowDragging)
		{
			base.OnBeginDrag(eventData);
		}
		m_NeedSnap = false;
		m_IsScrolling = true;
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (m_IsAllowDragging)
		{
			base.OnDrag(eventData);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		if (m_IsAllowDragging)
		{
			base.OnEndDrag(eventData);
		}
		m_NeedSnap = true;
		m_IsScrolling = false;
	}

	public override void OnScroll(PointerEventData data)
	{
		if (m_IsOutOfBound)
		{
			return;
		}
		if (m_HeoScrollbar.GetContentValue() >= -0.01f && m_HeoScrollbar.GetContentValue() <= 1.01f)
		{
			if (m_HeoScrollbar.value <= 0.01f && data.scrollDelta.y > 0f)
			{
				UpdateAnchoredPosition(base.content.anchoredPosition.y - data.scrollDelta.y * m_ScrollView.bounceOffset);
				m_IsOutOfBound = true;
				return;
			}
			if (m_HeoScrollbar.value >= 0.99f && data.scrollDelta.y < 0f)
			{
				UpdateAnchoredPosition(base.content.anchoredPosition.y - data.scrollDelta.y * m_ScrollView.bounceOffset);
				m_IsOutOfBound = true;
				return;
			}
		}
		bool isUp = data.scrollDelta.y > 0f;
		int targetRowDelta = (int)data.scrollDelta.y;
		AnimateToTargetRow(isUp, targetRowDelta, m_AnimationTime, isDragging: false);
	}

	private void AnimateToTargetRow(bool isUp, int targetRowDelta, float time, bool isDragging)
	{
		if (m_ContentScrollingSequence == null)
		{
			m_TargetScrollRowNum = m_ScrollView.GetCurrentRowIndex();
		}
		m_TargetScrollRowNum = Mathf.Max(0, m_TargetScrollRowNum - targetRowDelta);
		float num = m_TargetScrollRowNum;
		if (!isUp)
		{
			heoScrollVelocityY = 1f;
		}
		else
		{
			heoScrollVelocityY = -1f;
		}
		if (m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() != m_ScrollView.listViewVisibleCount)
		{
			num /= (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount);
		}
		else if (isDragging)
		{
			num = 0f;
		}
		num = Mathf.Clamp(num, 0f, 1f);
		m_HeoScrollbar.StopDragCoroutine();
		if (m_ContentScrollingSequence != null && m_ContentScrollingSequence.active)
		{
			m_ContentScrollingSequence.Kill();
			m_ContentScrollingSequence = null;
		}
		if (!isDragging && m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() == m_ScrollView.listViewVisibleCount)
		{
			time /= 2f;
		}
		m_ContentScrollingSequence = DOTween.Sequence();
		m_ContentScrollingSequence.Append(base.content.DOAnchorPosY(num * (base.content.rect.height - m_ScrollView.scrollbarOffset) - base.content.rect.height / 2f + m_ScrollView.contentOffset, time, snapping: true).SetEase(Ease.OutQuart));
		m_ContentScrollingSequence.SetDelay(Time.deltaTime);
		m_ContentScrollingSequence.OnComplete(delegate
		{
			if (isDragging)
			{
				heoScrollVelocityY = 0f;
				base.velocity = new Vector2(0f, 0f);
				m_ContentScrollingSequence = null;
			}
			else if (m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() == m_ScrollView.listViewVisibleCount)
			{
				m_ContentScrollingSequence.Append(base.content.DOAnchorPosY((0f - base.content.rect.height) / 2f + m_ScrollView.contentOffset, time, snapping: true).SetEase(Ease.OutQuart)).OnComplete(delegate
				{
					heoScrollVelocityY = 0f;
					base.velocity = new Vector2(0f, 0f);
					m_ContentScrollingSequence = null;
				});
			}
			else
			{
				heoScrollVelocityY = 0f;
				base.velocity = new Vector2(0f, 0f);
				m_ContentScrollingSequence = null;
			}
		});
	}

	public void SuspendContentSequence()
	{
		if (m_ContentScrollingSequence != null)
		{
			m_ContentValue = Mathf.Clamp((m_ScrollView.Contentrect.rect.height / 2f + m_ScrollView.Contentrect.anchoredPosition.y) / (m_ScrollView.Contentrect.rect.height - m_ScrollView.scrollbarOffset), 0f, 1f);
			float f = m_ContentValue * (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount);
			f = ((heoScrollVelocityY != 1f) ? Mathf.Floor(f) : Mathf.Ceil(f));
			f = ((m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() == m_ScrollView.listViewVisibleCount) ? 0f : (f / (float)(m_ScrollView.m_ScrollViewDataSupplier.GetItemNum() - m_ScrollView.listViewVisibleCount)));
			f = Mathf.Clamp(f, 0f, 1f);
			if (m_ContentScrollingSequence != null && m_ContentScrollingSequence.active)
			{
				m_ContentScrollingSequence.Kill();
			}
			heoScrollVelocityY = 0f;
			m_ContentScrollingSequence = null;
			m_ContentSuspendSequence = DOTween.Sequence();
			m_ContentSuspendSequence.Append(base.content.DOAnchorPosY(f * (base.content.rect.height - m_ScrollView.scrollbarOffset) - base.content.rect.height / 2f + m_ScrollView.contentOffset, m_AnimationTime));
			m_ContentSuspendSequence.SetDelay(Time.deltaTime);
			m_ContentSuspendSequence.OnComplete(delegate
			{
				heoScrollVelocityY = 0f;
				m_ContentSuspendSequence = null;
			});
		}
	}

	public bool IsAllSequenceAnimationDone()
	{
		if (m_ContentScrollingSequence == null && m_ContentSuspendSequence == null)
		{
			return true;
		}
		return false;
	}
}
