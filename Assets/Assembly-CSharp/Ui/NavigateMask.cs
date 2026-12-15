using UnityEngine;

namespace Ui;

public class NavigateMask : MonoBehaviour
{
	private static NavigateMask s_NavigateMask;

	private static void AddNavigateMask(NavigateMask mask)
	{
		if (!(s_NavigateMask != null) && !(mask == null))
		{
			s_NavigateMask = mask;
		}
	}

	private static void RemoveNavigateMask(NavigateMask mask)
	{
		if (s_NavigateMask == mask)
		{
			s_NavigateMask = null;
		}
	}

	public static bool IsMaskExist()
	{
		return s_NavigateMask != null;
	}

	public static bool GetScreenMaskRect(out Rect rect)
	{
		rect = Rect.zero;
		if (s_NavigateMask == null)
		{
			return false;
		}
		NavigatePanel componentInParent = s_NavigateMask.GetComponentInParent<NavigatePanel>();
		RectTransform rectTransform = s_NavigateMask.transform as RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		rect.min = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(rectTransform.rect.min));
		rect.max = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(rectTransform.rect.max));
		return true;
	}

	private void OnEnable()
	{
		AddNavigateMask(this);
	}

	private void OnDisable()
	{
		RemoveNavigateMask(this);
	}
}
