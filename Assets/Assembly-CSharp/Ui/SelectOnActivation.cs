using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SelectOnActivation : MonoBehaviour
{
	public Selectable m_TargetSelectable;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private bool m_IsStarted;

	private CanvasGroup m_CanvasGroup;

	private void Awake()
	{
		m_AutoNavigatePanel = GetComponentInParent<AutoNavigatePanel>();
		m_CanvasGroup = GetComponentInParent<CanvasGroup>();
	}

	private void OnCanvasGroupChanged()
	{
		if (!(m_CanvasGroup == null) && m_IsStarted && Mathf.Approximately(m_CanvasGroup.alpha, 1f))
		{
			NavigateToTarget();
		}
	}

	private void Start()
	{
		m_IsStarted = true;
		NavigateToTarget();
	}

	private void OnEnable()
	{
		if (m_IsStarted)
		{
			NavigateToTarget();
		}
	}

	private void NavigateToTarget()
	{
		if (!(m_AutoNavigatePanel == null) && base.transform.GetSiblingIndex() == 0)
		{
			if (m_TargetSelectable == null)
			{
				m_AutoNavigatePanel.NavigateTo(base.gameObject);
			}
			else
			{
				m_AutoNavigatePanel.NavigateTo(m_TargetSelectable.gameObject);
			}
		}
	}
}
