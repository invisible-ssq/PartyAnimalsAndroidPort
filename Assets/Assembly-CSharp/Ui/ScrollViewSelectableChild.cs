using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

[RequireComponent(typeof(Selectable))]
public class ScrollViewSelectableChild : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public RectOffset extraPadding = new RectOffset();

	public RectTransform targetRectTransform;

	protected ScrollRect m_ScrollRect;

	protected RectTransform m_ContentRectTransform;

	protected RectTransform m_ViewportRectTransform;

	private RectTransform m_RectTransform;

	private VerticalLayoutGroup m_ContentLayoutGroup;

	protected RectOffset m_PaddingOffset = new RectOffset();

	protected float m_Space;

	protected float m_PaddedViewRectDeltaSize = 0f;

	protected virtual void Start()
	{
		m_ScrollRect = GetComponentInParent<ScrollRect>();
		if (m_ScrollRect != null)
		{
			if (m_ScrollRect.content != null)
			{
				m_ContentRectTransform = m_ScrollRect.content.transform as RectTransform;
				m_ContentLayoutGroup = m_ScrollRect.content.GetComponent<VerticalLayoutGroup>();
				if (m_ContentLayoutGroup != null)
				{
					RectOffset padding = m_ContentLayoutGroup.padding;
					if (padding != null)
					{
						m_PaddingOffset.top = padding.top;
						m_PaddingOffset.bottom = padding.bottom;
						m_PaddingOffset.left = padding.left;
						m_PaddingOffset.right = padding.right;
					}
					m_Space = m_ContentLayoutGroup.spacing;
				}
			}
			if (m_ScrollRect.viewport != null)
			{
				m_ViewportRectTransform = m_ScrollRect.viewport.transform as RectTransform;
			}
		}
		if (targetRectTransform != null)
		{
			m_RectTransform = targetRectTransform;
		}
		else
		{
			m_RectTransform = base.transform as RectTransform;
		}
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
		if (eventData is AxisEventData)
		{
			RecalculateOnSelected();
		}
	}

	public void RecalculateOnSelected()
	{
		if (m_ScrollRect == null)
		{
			return;
		}
		Rect child = HelperUtil.RectTransform(m_RectTransform.rect, m_RectTransform, m_ViewportRectTransform);
		Rect rect = m_ViewportRectTransform.rect;
		Rect container = rect;
		Rect rect2 = HelperUtil.RectTransform(m_RectTransform.rect, m_RectTransform, m_ContentRectTransform);
		if (Mathf.Abs(rect2.yMax - m_ContentRectTransform.rect.yMax) > rect2.height / 2f + (float)m_PaddingOffset.top)
		{
			container.yMax -= child.height + m_Space + (float)extraPadding.top;
		}
		if (Mathf.Abs(rect2.yMin - m_ContentRectTransform.rect.yMin) > rect2.height / 2f + (float)m_PaddingOffset.bottom + m_PaddedViewRectDeltaSize)
		{
			container.yMin += child.height + m_Space + (float)extraPadding.bottom;
		}
		container.yMax -= m_PaddingOffset.top;
		container.yMin += (float)m_PaddingOffset.bottom - m_PaddedViewRectDeltaSize;
		if (!HelperUtil.RectContains(container, child))
		{
			float num = 0f;
			if (container.yMin > child.yMin)
			{
				num = container.yMin - child.yMin;
			}
			else if (container.yMax < child.yMax)
			{
				num = container.yMax - child.yMax;
			}
			Vector2 anchoredPosition = m_ContentRectTransform.anchoredPosition;
			anchoredPosition.y += num;
			m_ContentRectTransform.anchoredPosition = anchoredPosition;
		}
	}
}
