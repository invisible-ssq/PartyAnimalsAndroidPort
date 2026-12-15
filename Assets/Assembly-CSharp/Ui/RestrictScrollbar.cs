using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class RestrictScrollbar : Scrollbar
{
	private enum Axis
	{
		Horizontal,
		Vertical
	}

	public bool useScrollOnMoveEvent;

	private ScrollRect m_ScrollRect;

	private PointerEventData m_ScrollEventData;

	private IFindSelectable m_RestrictSelectable;

	private Vector2 m_ScrollDelta = new Vector2(8f, 8f);

	private Axis axis => (base.direction != 0 && base.direction != Direction.RightToLeft) ? Axis.Vertical : Axis.Horizontal;

	protected override void Awake()
	{
		base.Awake();
		m_RestrictSelectable = new RestrictSelectable(this);
		m_ScrollRect = GetComponentInParent<ScrollRect>();
		m_ScrollEventData = new PointerEventData(null);
		m_ScrollEventData.scrollDelta = new Vector2(30f, 30f);
	}

	public override void OnMove(AxisEventData eventData)
	{
		if (useScrollOnMoveEvent && m_ScrollRect != null)
		{
			m_ScrollEventData.scrollDelta = Vector2.zero;
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				if (base.direction == Direction.LeftToRight)
				{
					SetNegativeScrollData();
				}
				else if (base.direction == Direction.RightToLeft)
				{
					SetPositiveScrollData();
				}
				break;
			case MoveDirection.Right:
				if (base.direction == Direction.LeftToRight)
				{
					SetPositiveScrollData();
				}
				else if (base.direction == Direction.RightToLeft)
				{
					SetNegativeScrollData();
				}
				break;
			case MoveDirection.Up:
				if (base.direction == Direction.TopToBottom)
				{
					SetNegativeScrollData();
				}
				else if (base.direction == Direction.BottomToTop)
				{
					SetPositiveScrollData();
				}
				break;
			case MoveDirection.Down:
				if (base.direction == Direction.TopToBottom)
				{
					SetPositiveScrollData();
				}
				else if (base.direction == Direction.BottomToTop)
				{
					SetNegativeScrollData();
				}
				break;
			}
			m_ScrollRect.OnScroll(m_ScrollEventData);
		}
		else
		{
			base.OnMove(eventData);
		}
	}

	private void SetNegativeScrollData()
	{
		if (!(base.value < 0.001f))
		{
			m_ScrollEventData.scrollDelta = -m_ScrollDelta;
		}
	}

	private void SetPositiveScrollData()
	{
		if (!(base.value > 0.999f))
		{
			m_ScrollEventData.scrollDelta = m_ScrollDelta;
		}
	}

	public override Selectable FindSelectableOnLeft()
	{
		if (base.navigation.mode == Navigation.Mode.Automatic && axis == Axis.Horizontal)
		{
			return null;
		}
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnLeft() : base.FindSelectableOnLeft();
	}

	public override Selectable FindSelectableOnRight()
	{
		if (base.navigation.mode == Navigation.Mode.Automatic && axis == Axis.Horizontal)
		{
			return null;
		}
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnRight() : base.FindSelectableOnRight();
	}

	public override Selectable FindSelectableOnUp()
	{
		if (base.navigation.mode == Navigation.Mode.Automatic && axis == Axis.Vertical)
		{
			return null;
		}
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnUp() : base.FindSelectableOnUp();
	}

	public override Selectable FindSelectableOnDown()
	{
		if (base.navigation.mode == Navigation.Mode.Automatic && axis == Axis.Vertical)
		{
			return null;
		}
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnDown() : base.FindSelectableOnDown();
	}
}
