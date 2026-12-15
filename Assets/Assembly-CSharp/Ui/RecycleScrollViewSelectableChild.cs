using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class RecycleScrollViewSelectableChild : ScrollViewSelectableChild
{
	private ScrollViewTemplate m_ScrollViewTemplate;

	protected override void Start()
	{
		base.Start();
		if (m_ScrollRect != null)
		{
			m_ScrollViewTemplate = m_ScrollRect.GetComponent<ScrollViewTemplate>();
			if (m_ScrollViewTemplate != null)
			{
				m_PaddingOffset.top += (int)m_ScrollViewTemplate.m_EdgeSizeY;
				m_PaddingOffset.bottom += (int)m_ScrollViewTemplate.m_PaddingInBottom + (int)m_ScrollViewTemplate.m_EdgeSizeY;
				m_Space = m_ScrollViewTemplate.m_ItemSpacing.y;
			}
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		if (m_ScrollViewTemplate == null)
		{
			return;
		}
		if (m_ScrollViewTemplate.m_ScrollViewDataSupplier.GetItemNum() == m_ScrollViewTemplate.listViewVisibleCount)
		{
			if (m_ContentRectTransform != null && m_ViewportRectTransform != null)
			{
				m_PaddedViewRectDeltaSize = m_ContentRectTransform.rect.height - m_ViewportRectTransform.rect.height + m_ScrollViewTemplate.m_ItemSpacing.y;
			}
		}
		else
		{
			m_PaddedViewRectDeltaSize = m_ScrollViewTemplate.m_ItemSpacing.y;
		}
		bool flag = false;
		bool flag2 = false;
		Transform child = m_ContentRectTransform.GetChild(0);
		if (child != null && this == child.GetComponentInChildren<RecycleScrollViewSelectableChild>())
		{
			flag2 = true;
		}
		else
		{
			Transform child2 = m_ContentRectTransform.GetChild(m_ScrollViewTemplate.listViewVisibleCount - 1);
			if (child2 != null && this == child2.GetComponentInChildren<RecycleScrollViewSelectableChild>())
			{
				flag = true;
			}
		}
		base.OnSelect(eventData);
		if (eventData is AxisEventData { moveDir: var moveDirection })
		{
			if (moveDirection == MoveDirection.Down && flag2)
			{
				moveDirection = MoveDirection.Up;
			}
			else if (moveDirection == MoveDirection.Up && flag)
			{
				moveDirection = MoveDirection.Down;
			}
			m_ScrollViewTemplate.OnNavigationMove(moveDirection);
		}
	}
}
