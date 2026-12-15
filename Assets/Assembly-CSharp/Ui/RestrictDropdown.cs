using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class RestrictDropdown : Dropdown
{
	private IFindSelectable m_RestrictSelectable;

	protected override void Awake()
	{
		base.Awake();
		m_RestrictSelectable = new RestrictSelectable(this);
	}

	public override void OnCancel(BaseEventData eventData)
	{
		Hide();
		eventData.Use();
	}

	public override Selectable FindSelectableOnLeft()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnLeft() : base.FindSelectableOnLeft();
	}

	public override Selectable FindSelectableOnRight()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnRight() : base.FindSelectableOnRight();
	}

	public override Selectable FindSelectableOnUp()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnUp() : base.FindSelectableOnUp();
	}

	public override Selectable FindSelectableOnDown()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnDown() : base.FindSelectableOnDown();
	}
}
