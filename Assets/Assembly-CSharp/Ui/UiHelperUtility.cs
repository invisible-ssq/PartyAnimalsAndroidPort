using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class UiHelperUtility
{
	private static readonly List<CanvasGroup> m_CanvasGroupCache = new List<CanvasGroup>();

	public static bool IsInteractableRecursively(Selectable selectable)
	{
		if (selectable == null)
		{
			return false;
		}
		if (!selectable.IsInteractable())
		{
			return false;
		}
		bool result = true;
		Transform transform = selectable.transform;
		while (transform != null)
		{
			transform.GetComponents(m_CanvasGroupCache);
			bool flag = false;
			for (int i = 0; i < m_CanvasGroupCache.Count; i++)
			{
				if (!m_CanvasGroupCache[i].blocksRaycasts)
				{
					result = false;
					flag = true;
				}
				if (m_CanvasGroupCache[i].ignoreParentGroups)
				{
					flag = true;
				}
			}
			if (flag)
			{
				break;
			}
			transform = transform.parent;
		}
		return result;
	}

	public static void NavigateToTarget(GameObject gameObject)
	{
		if (!(gameObject == null) && gameObject.activeInHierarchy)
		{
			AutoNavigatePanel componentInParent = gameObject.GetComponentInParent<AutoNavigatePanel>();
			if (!(componentInParent == null))
			{
				componentInParent.NavigateTo(gameObject);
			}
		}
	}

	public static Vector2 GetScreenPointOnPanel(NavigatePanel navigatePanel, Vector3 worldPos)
	{
		Camera cam = ((navigatePanel != null) ? navigatePanel.GetRenderCamera() : null);
		return RectTransformUtility.WorldToScreenPoint(cam, worldPos);
	}

	public static bool IsInInputFieldFocus()
	{
		if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null)
		{
			InputField component = EventSystem.current.currentSelectedGameObject.GetComponent<InputField>();
			if (component != null && component.isFocused)
			{
				return true;
			}
			BaseInputField component2 = EventSystem.current.currentSelectedGameObject.GetComponent<BaseInputField>();
			if (component2 != null && component2.isFocused)
			{
				return true;
			}
			TMP_InputField component3 = EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>();
			if (component3 != null && component3.isFocused)
			{
				return true;
			}
		}
		return false;
	}
}
