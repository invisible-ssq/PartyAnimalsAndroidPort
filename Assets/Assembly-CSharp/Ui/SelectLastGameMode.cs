using System.Linq;
using UnityEngine;

namespace Ui;

public class SelectLastGameMode : MonoBehaviour
{
	private SetModeAndMapsRoot m_SetModeAndMapsRoot;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private bool m_IsStarted;

	private CanvasGroup m_CanvasGroup;

	private GameModeTypeItem[] m_GameModeTypeItems;

	private void Awake()
	{
		m_AutoNavigatePanel = GetComponentInParent<AutoNavigatePanel>();
		m_CanvasGroup = GetComponentInParent<CanvasGroup>();
		m_SetModeAndMapsRoot = GetComponentInParent<SetModeAndMapsRoot>();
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
		if (m_AutoNavigatePanel == null || m_SetModeAndMapsRoot == null)
		{
			return;
		}
		if (m_GameModeTypeItems == null)
		{
			m_GameModeTypeItems = GetComponentsInChildren<GameModeTypeItem>();
		}
		if (m_GameModeTypeItems != null)
		{
			GameModeTypeItem gameModeTypeItem = m_GameModeTypeItems.FirstOrDefault((GameModeTypeItem item) => item.gameMode == m_SetModeAndMapsRoot.gameMode);
			if (!(gameModeTypeItem == null))
			{
				m_AutoNavigatePanel.NavigateTo(gameModeTypeItem.gameObject);
			}
		}
	}
}
