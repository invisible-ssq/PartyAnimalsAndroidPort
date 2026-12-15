using Ui.GamepadIcon;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class ScrollViewPageInput : MonoBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks, GamepadIconHintSetting.IValidateChecker
{
	public float buttonCooldown = 0.3f;

	private ScrollViewTemplate m_ScrollViewTemplate;

	private ScrollViewDataSupplier m_ScrollViewDataSupplier;

	private bool m_IsStarted;

	private AutoNavigatePanel m_AutoNavigatePanel;

	private float m_LastButtonTime;

	private ControllerButton m_UiNextButton = new ControllerButton("UINext");

	private ControllerButton m_UiPrevButton = new ControllerButton("UIPrev");

	private void Start()
	{
		m_IsStarted = true;
		m_ScrollViewTemplate = GetComponent<ScrollViewTemplate>();
		m_ScrollViewDataSupplier = GetComponent<ScrollViewDataSupplier>();
		m_AutoNavigatePanel = GetComponentInParent<AutoNavigatePanel>();
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void OnDestroy()
	{
		if (m_IsStarted)
		{
			CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
		}
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		if (Time.unscaledTime - m_LastButtonTime < buttonCooldown || m_ScrollViewTemplate == null || m_ScrollViewDataSupplier == null || m_ScrollViewDataSupplier.GetItemNum() <= m_ScrollViewTemplate.listViewVisibleCount || DefaultSelectable.GetCurrentAutoNavigate() != m_AutoNavigatePanel)
		{
			return;
		}
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		Selectable selectable = ((currentSelectedGameObject == null) ? null : currentSelectedGameObject.GetComponent<Selectable>());
		GameObject gameObject = null;
		if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_UiNextButton))
		{
			if (m_ScrollViewTemplate.IsLastPage())
			{
				int index = m_ScrollViewDataSupplier.GetItemNum() - 1;
				gameObject = m_ScrollViewTemplate.GetChildGoByIndex(index);
			}
			else
			{
				m_ScrollViewTemplate.PageDown();
				int num = Mathf.RoundToInt(m_ScrollViewTemplate.GetCurrentRowIndexFloat());
				gameObject = m_ScrollViewTemplate.GetChildGoByIndex(num + 1);
			}
		}
		else if (SingletonMonoBehaviour<GamepadManager>.singleton.GetUiButtonDown(m_UiPrevButton))
		{
			if (m_ScrollViewTemplate.IsFirstPage())
			{
				gameObject = m_ScrollViewTemplate.GetChildGoByIndex(0);
			}
			else
			{
				m_ScrollViewTemplate.PageUp();
				int num2 = Mathf.RoundToInt(m_ScrollViewTemplate.GetCurrentRowIndexFloat());
				gameObject = m_ScrollViewTemplate.GetChildGoByIndex(num2 + m_ScrollViewTemplate.listViewVisibleCount - 2);
			}
		}
		if (!(gameObject != null))
		{
			return;
		}
		Selectable componentInChildren = gameObject.GetComponentInChildren<Selectable>();
		if (!(componentInChildren == null))
		{
			if (componentInChildren != selectable && selectable != null)
			{
				selectable.OnDeselect(new AxisEventData(EventSystem.current));
			}
			if (m_AutoNavigatePanel != null)
			{
				m_AutoNavigatePanel.DirectlyNavigateTo(componentInChildren.gameObject);
			}
			m_LastButtonTime = Time.unscaledTime;
		}
	}

	bool GamepadIconHintSetting.IValidateChecker.IsValid()
	{
		if (EventSystem.current == null || EventSystem.current.currentSelectedGameObject == null)
		{
			return false;
		}
		if (!base.isActiveAndEnabled)
		{
			return false;
		}
		if (DefaultSelectable.GetCurrentAutoNavigate() != GetComponentInParent<NavigatePanel>())
		{
			return false;
		}
		return EventSystem.current.currentSelectedGameObject.GetComponentInParent<ScrollViewPageInput>() == this;
	}
}
