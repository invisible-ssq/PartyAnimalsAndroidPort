using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class DefaultSelectable : Selectable
{
	public interface IAutoNavigateRemovedCallbacks
	{
		void OnAutoNavigateRemoved();
	}

	public interface IAutoNavigateSelected
	{
		void OnAutoNavigateSelected(GameObject selected);
	}

	private static List<AutoNavigatePanel> s_HighPriorityActiveAutoNavigatePanels = new List<AutoNavigatePanel>();

	private static List<AutoNavigatePanel> s_ActiveAutoNavigates = new List<AutoNavigatePanel>();

	private static List<AttachableNavigatePanel> s_AttachableNavigates = new List<AttachableNavigatePanel>();

	private static HashSet<IAutoNavigateRemovedCallbacks> s_AutoNavigateRemovedCallbacks = new HashSet<IAutoNavigateRemovedCallbacks>();

	private static DefaultSelectable s_Current;

	private static AutoNavigateAxisEventData s_DefaultAxisEventData;

	private static HashSet<IAutoNavigateSelected> m_AutoNavigateSelectedCallbackses = new HashSet<IAutoNavigateSelected>();

	public static void AddAutoNavigateRemovedCallback(IAutoNavigateRemovedCallbacks callbacks)
	{
		s_AutoNavigateRemovedCallbacks.Add(callbacks);
	}

	public static void RemoveAutoNavigateRemovedCallback(IAutoNavigateRemovedCallbacks callbacks)
	{
		s_AutoNavigateRemovedCallbacks.Remove(callbacks);
	}

	public static void AddAutoNavigate(AutoNavigatePanel autoNavigatePanel)
	{
		s_ActiveAutoNavigates.Add(autoNavigatePanel);
		if (autoNavigatePanel.priority == PanelPriority.High)
		{
			s_HighPriorityActiveAutoNavigatePanels.Add(autoNavigatePanel);
		}
		if (!autoNavigatePanel.canBeAttached)
		{
			return;
		}
		foreach (AttachableNavigatePanel s_AttachableNavigate in s_AttachableNavigates)
		{
			s_AttachableNavigate.attachingNavigatePanel = autoNavigatePanel;
		}
	}

	public static void RemoveAutoNavigate(AutoNavigatePanel autoNavigatePanel)
	{
		s_ActiveAutoNavigates.Remove(autoNavigatePanel);
		if (autoNavigatePanel.priority == PanelPriority.High)
		{
			s_HighPriorityActiveAutoNavigatePanels.Remove(autoNavigatePanel);
		}
		if (autoNavigatePanel.canBeAttached)
		{
			AutoNavigatePanel attachingNavigatePanel = s_ActiveAutoNavigates.FindLast((AutoNavigatePanel panel) => panel.canBeAttached);
			foreach (AttachableNavigatePanel s_AttachableNavigate in s_AttachableNavigates)
			{
				if (s_AttachableNavigate.attachingNavigatePanel == autoNavigatePanel)
				{
					s_AttachableNavigate.attachingNavigatePanel = attachingNavigatePanel;
				}
			}
		}
		foreach (IAutoNavigateRemovedCallbacks s_AutoNavigateRemovedCallback in s_AutoNavigateRemovedCallbacks)
		{
			s_AutoNavigateRemovedCallback.OnAutoNavigateRemoved();
		}
	}

	public static void AddAttachableNavigate(AttachableNavigatePanel attachableNavigatePanel)
	{
		s_AttachableNavigates.Add(attachableNavigatePanel);
		AutoNavigatePanel attachingNavigatePanel = s_ActiveAutoNavigates.FindLast((AutoNavigatePanel panel) => panel.canBeAttached);
		attachableNavigatePanel.attachingNavigatePanel = attachingNavigatePanel;
	}

	public static void RemoveAttachableNavigate(AttachableNavigatePanel attachableNavigatePanel)
	{
		s_AttachableNavigates.Remove(attachableNavigatePanel);
	}

	public static AutoNavigatePanel GetCurrentAutoNavigate()
	{
		if (s_HighPriorityActiveAutoNavigatePanels.Count > 0)
		{
			return s_HighPriorityActiveAutoNavigatePanels.Last();
		}
		if (s_ActiveAutoNavigates.Count > 0)
		{
			return s_ActiveAutoNavigates.Last();
		}
		return null;
	}

	public static bool IsPopupFromButtonSupported()
	{
		if (NavigateMask.IsMaskExist())
		{
			return false;
		}
		for (int i = 0; i < s_ActiveAutoNavigates.Count; i++)
		{
			AutoNavigatePanel autoNavigatePanel = s_ActiveAutoNavigates[i];
			if (autoNavigatePanel.forbidPopupFromButton)
			{
				return false;
			}
		}
		return true;
	}

	public static void AutoNavigate(bool needSelectedSound = false)
	{
		if (!(s_Current != null))
		{
			return;
		}
		if (s_DefaultAxisEventData == null)
		{
			s_DefaultAxisEventData = new AutoNavigateAxisEventData(EventSystem.current)
			{
				moveDir = MoveDirection.Down
			};
		}
		s_DefaultAxisEventData.needSelectedSound = needSelectedSound;
		s_Current.OnMove(s_DefaultAxisEventData);
		if (!(EventSystem.current != null))
		{
			return;
		}
		BaseInputModule currentInputModule = EventSystem.current.currentInputModule;
		if (currentInputModule != null)
		{
			CustomRewiredInputModule customRewiredInputModule = currentInputModule as CustomRewiredInputModule;
			if (customRewiredInputModule != null)
			{
				customRewiredInputModule.AutoMoveTriggered = true;
			}
		}
		if (!(s_DefaultAxisEventData.selectedObject != null))
		{
			return;
		}
		foreach (IAutoNavigateSelected autoNavigateSelectedCallbackse in m_AutoNavigateSelectedCallbackses)
		{
			autoNavigateSelectedCallbackse.OnAutoNavigateSelected(s_DefaultAxisEventData.selectedObject);
		}
	}

	public static void AddAutoNavigateSelectedCallbacks(IAutoNavigateSelected callbacks)
	{
		m_AutoNavigateSelectedCallbackses.Add(callbacks);
	}

	public static void RemoveAutoNavigateSelectedCallbacks(IAutoNavigateSelected callbacks)
	{
		m_AutoNavigateSelectedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		s_Current = this;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		s_Current = null;
		s_DefaultAxisEventData = null;
	}

	private void Update()
	{
		EventSystem current = EventSystem.current;
		if (current == null)
		{
			return;
		}
		GameObject currentSelectedGameObject = current.currentSelectedGameObject;
		if (currentSelectedGameObject == null)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			return;
		}
		if (!currentSelectedGameObject.activeInHierarchy)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			return;
		}
		Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
		if (component != null && !component.isActiveAndEnabled)
		{
			EventSystem.current.SetSelectedGameObject(base.gameObject);
			component.OnDeselect(s_DefaultAxisEventData);
		}
	}

	private bool Navigate(AxisEventData eventData, Selectable sel)
	{
		if (sel != null && sel.IsActive() && sel.IsInteractable())
		{
			eventData.selectedObject = sel.gameObject;
			return true;
		}
		eventData.selectedObject = null;
		return false;
	}

	public override void OnMove(AxisEventData eventData)
	{
		if (eventData.moveDir != MoveDirection.None && !Navigate(eventData, FindLastSelected()))
		{
			Navigate(eventData, FindTopSelectable());
		}
	}

	private Selectable FindLastSelected()
	{
		if (s_ActiveAutoNavigates.Count == 0)
		{
			return null;
		}
		AutoNavigatePanel currentAutoNavigate = GetCurrentAutoNavigate();
		if (currentAutoNavigate == null)
		{
			return null;
		}
		return currentAutoNavigate.GetLastSelected();
	}

	private Selectable FindTopSelectable()
	{
		Selectable result = null;
		float num = float.NegativeInfinity;
		AutoNavigatePanel currentAutoNavigate = GetCurrentAutoNavigate();
		foreach (Selectable allSelectable in Selectable.allSelectables)
		{
			if (allSelectable == this || allSelectable == null || !allSelectable.IsInteractable() || allSelectable.navigation.mode == Navigation.Mode.None)
			{
				continue;
			}
			NavigatePanel componentInParent = allSelectable.GetComponentInParent<NavigatePanel>();
			if ((!(componentInParent != null) || !(componentInParent is AttachableNavigatePanel)) && (!(currentAutoNavigate != null) || (!(componentInParent == null) && !(componentInParent.GetNavigatePanel() != currentAutoNavigate))))
			{
				RectTransform rectTransform = allSelectable.transform as RectTransform;
				Vector3 position = ((!(rectTransform != null)) ? Vector3.zero : ((Vector3)rectTransform.rect.center));
				position = allSelectable.transform.TransformPoint(position);
				if (position.y > num)
				{
					num = position.y;
					result = allSelectable;
				}
			}
		}
		return result;
	}
}
