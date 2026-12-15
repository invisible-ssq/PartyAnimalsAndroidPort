using Ui;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Recreate.Scripts.Ui;

public class SelectOtherAfterInputDeactivate : MonoBehaviour
{
	public InputField inputField;

	public GameObject nextSelected;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private void Awake()
	{
		if (inputField == null)
		{
			inputField = GetComponent<InputField>();
		}
		m_AutoNavigatePanel = GetComponentInParent<AutoNavigatePanel>();
	}

	private void Update()
	{
		if (!(inputField == null) && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == inputField.gameObject && !inputField.isFocused && m_AutoNavigatePanel != null)
		{
			m_AutoNavigatePanel.DirectlyNavigateTo(nextSelected);
		}
	}
}
