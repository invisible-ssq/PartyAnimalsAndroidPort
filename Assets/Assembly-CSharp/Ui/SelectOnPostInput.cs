using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SelectOnPostInput : BasePostInput
{
	public Selectable target;

	private float m_LastSubmitTime;

	private UiHighlightScale m_UiHighlightScale;

	private ControllerButton m_ActionButton;

	protected override void Start()
	{
		base.Start();
		m_UiHighlightScale = GetComponent<UiHighlightScale>();
	}

	protected override void OnPostInputProcess()
	{
		if (m_ActionButton == null)
		{
			m_ActionButton = new ControllerButton(actionName);
		}
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_ActionButton) && !(Time.unscaledTime - m_LastSubmitTime < cooldown))
		{
			SelectTarget();
			m_LastSubmitTime = Time.unscaledTime;
		}
	}

	private void SelectTarget()
	{
		if (m_NavigatePanel == null)
		{
			return;
		}
		AutoNavigatePanel autoNavigatePanel = m_NavigatePanel.GetNavigatePanel() as AutoNavigatePanel;
		if (!(autoNavigatePanel == null))
		{
			if (target == null)
			{
				autoNavigatePanel.NavigateTo(base.gameObject, needSelectedSound: true);
			}
			else
			{
				autoNavigatePanel.NavigateTo(target.gameObject, needSelectedSound: true);
			}
			if (m_UiHighlightScale != null)
			{
				m_UiHighlightScale.StartAnimation();
			}
		}
	}
}
