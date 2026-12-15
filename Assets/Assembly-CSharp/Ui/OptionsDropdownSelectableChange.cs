using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class OptionsDropdownSelectableChange : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	private OptionsItemSwitchListBox m_OptionsItemSwitchListBox;

	private AutoNavigateAxisEventData m_TmpEventData;

	private void Awake()
	{
		m_OptionsItemSwitchListBox = GetComponentInParent<OptionsItemSwitchListBox>();
		if (EventSystem.current != null)
		{
			m_TmpEventData = new AutoNavigateAxisEventData(EventSystem.current);
			m_TmpEventData.needSelectedSound = false;
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (!(eventData is PointerEventData))
		{
			if (SingletonMonoBehaviour<GamepadManager>.singleton != null && SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
			{
				StartCoroutine(DelayAutoSelect());
			}
			else
			{
				StartCoroutine(DeselectDelay());
			}
		}
	}

	private IEnumerator DeselectDelay()
	{
		yield return null;
		if (m_OptionsItemSwitchListBox != null && m_TmpEventData != null)
		{
			m_TmpEventData.Reset();
			EventSystem.current.SetSelectedGameObject(m_OptionsItemSwitchListBox.gameObject, m_TmpEventData);
		}
	}

	private IEnumerator DelayAutoSelect()
	{
		yield return null;
		AutoNavigatePanel autoNavigatePanel = GetComponentInParent<AutoNavigatePanel>();
		if (autoNavigatePanel != null)
		{
			if (m_OptionsItemSwitchListBox != null)
			{
				EventSystem.current.SetSelectedGameObject(null, m_TmpEventData);
			}
			else
			{
				autoNavigatePanel.NavigateTo(null);
			}
		}
	}
}
