using System.Collections;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class AutoNavigatePanel : NavigatePanel, CustomRewiredInputModule.IEventExecutedCallbacks, DefaultSelectable.IAutoNavigateSelected
{
	public PanelPriority priority = PanelPriority.High;

	public bool forceSelectTarget;

	public bool alwaysSelectTarget;

	public Selectable targetSelectable;

	public bool forbidPopupFromButton;

	public bool delayNavigateOnStart;

	public bool clearSelectedOnDisable;

	public bool disableAutoNavigate;

	public bool canBeAttached;

	private GameObject m_LastSelected;

	private GameObject m_LastHovered;

	private bool isInstantiated;

	private AxisEventData m_CachedAxisEventData;

	protected override void OnEnable()
	{
		base.OnEnable();
		DefaultSelectable.AddAutoNavigate(this);
		DefaultSelectable.AddAutoNavigateSelectedCallbacks(this);
		if (isInstantiated && ((SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse()) || forceSelectTarget) && !disableAutoNavigate)
		{
			SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(DelayAutoNavigate());
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		DefaultSelectable.RemoveAutoNavigate(this);
		DefaultSelectable.RemoveAutoNavigateSelectedCallbacks(this);
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse() && !disableAutoNavigate)
		{
			DefaultSelectable.AutoNavigate();
		}
		if (clearSelectedOnDisable)
		{
			ClearLastSelected();
		}
	}

	protected override void Start()
	{
		base.Start();
		isInstantiated = true;
		CustomRewiredInputModule.AddEventExecutedCallbacks(this);
		if (SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse() && !forceSelectTarget)
		{
			EventSystem.current.SetSelectedGameObject(null);
		}
		else if (!disableAutoNavigate)
		{
			if (delayNavigateOnStart)
			{
				SingletonMonoBehaviour<CoroutineManager>.singleton.StartNewCoroutine(DelayAutoNavigate());
			}
			else
			{
				DefaultSelectable.AutoNavigate();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		CustomRewiredInputModule.RemoveEventExecutedCallbacks(this);
	}

	public void NavigateTo(GameObject go, bool needSelectedSound = false)
	{
		ClearLastSelected();
		m_LastHovered = go;
		if (isInstantiated && SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
		{
			DefaultSelectable.AutoNavigate(needSelectedSound);
		}
	}

	public void DirectlyNavigateTo(GameObject go)
	{
		if (go == null)
		{
			NavigateTo(go);
		}
		NavigatePanel componentInParent = go.GetComponentInParent<NavigatePanel>();
		if (!(componentInParent == null) && !(componentInParent.GetNavigatePanel() != this))
		{
			if (m_CachedAxisEventData == null)
			{
				m_CachedAxisEventData = new AxisEventData(EventSystem.current);
			}
			EventSystem.current.SetSelectedGameObject(go, m_CachedAxisEventData);
			m_LastSelected = go;
			m_LastHovered = null;
		}
	}

	private IEnumerator DelayAutoNavigate()
	{
		yield return null;
		if (isInstantiated && ((SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse()) || forceSelectTarget) && !disableAutoNavigate)
		{
			DefaultSelectable.AutoNavigate();
		}
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnMouseClickEventExecuted()
	{
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnSubmitEventExecuted(ControllerType controllerType, GameObject currentSelectedGameObject)
	{
		if (!(currentSelectedGameObject == null) && !currentSelectedGameObject.GetComponent<NavigateUnrecordable>())
		{
			NavigatePanel componentInParent = currentSelectedGameObject.GetComponentInParent<NavigatePanel>();
			if (!(componentInParent == null) && !(componentInParent.GetNavigatePanel() != this))
			{
				m_LastSelected = currentSelectedGameObject;
				m_LastHovered = null;
			}
		}
	}

	void CustomRewiredInputModule.IEventExecutedCallbacks.OnMouseEnterEventExecuted(GameObject currentHoveredGameObject)
	{
		if (currentHoveredGameObject == null || (bool)currentHoveredGameObject.GetComponent<NavigateUnrecordable>())
		{
			return;
		}
		Selectable component = currentHoveredGameObject.GetComponent<Selectable>();
		if (!(component != null) || component.navigation.mode != 0)
		{
			NavigatePanel componentInParent = currentHoveredGameObject.GetComponentInParent<NavigatePanel>();
			if (!(componentInParent == null) && !(componentInParent.GetNavigatePanel() != this))
			{
				m_LastHovered = currentHoveredGameObject;
				m_LastSelected = null;
			}
		}
	}

	void DefaultSelectable.IAutoNavigateSelected.OnAutoNavigateSelected(GameObject selected)
	{
		if (!(selected == null))
		{
			NavigatePanel componentInParent = selected.GetComponentInParent<NavigatePanel>();
			if (!(componentInParent == null) && !(componentInParent.GetNavigatePanel() != this))
			{
				m_LastSelected = selected;
				m_LastHovered = null;
			}
		}
	}

	public Selectable GetLastSelected()
	{
		if (forceSelectTarget)
		{
			return targetSelectable;
		}
		if (m_LastSelected != null)
		{
			return m_LastSelected.GetComponent<Selectable>();
		}
		if (m_LastHovered != null)
		{
			return m_LastHovered.GetComponent<Selectable>();
		}
		if (alwaysSelectTarget)
		{
			return targetSelectable;
		}
		return null;
	}

	public void ClearLastSelected()
	{
		m_LastHovered = null;
		m_LastSelected = null;
	}
}
