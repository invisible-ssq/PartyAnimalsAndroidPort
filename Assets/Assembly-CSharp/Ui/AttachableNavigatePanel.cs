using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AttachableNavigatePanel : NavigatePanel
{
	public AutoNavigatePanel attachingNavigatePanel;

	public Selectable moveInSelectable;

	private GameObject m_LastSelectedOfOtherPanel;

	protected override void OnEnable()
	{
		base.OnEnable();
		DefaultSelectable.AddAttachableNavigate(this);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DefaultSelectable.RemoveAttachableNavigate(this);
	}

	public override NavigatePanel GetNavigatePanel()
	{
		if (attachingNavigatePanel != null)
		{
			return attachingNavigatePanel;
		}
		return this;
	}

	public GameObject OnAttachablePanelMoveIn(GameObject lastSelected)
	{
		if (attachingNavigatePanel == null || moveInSelectable == null)
		{
			return null;
		}
		m_LastSelectedOfOtherPanel = lastSelected;
		return moveInSelectable.gameObject;
	}

	public GameObject OnAttachablePanelMoveOut()
	{
		return m_LastSelectedOfOtherPanel;
	}
}
