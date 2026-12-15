using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class RestrictSelectable : IFindSelectable
{
	private enum NavigateDirection
	{
		Left,
		Right,
		Up,
		Down
	}

	private Selectable m_Selectable;

	private Transform m_Transform;

	public RestrictSelectable(Selectable selectable)
	{
		m_Selectable = selectable;
		if (selectable != null)
		{
			m_Transform = selectable.transform;
		}
	}

	private static Vector3 GetPointOnRectEdge(RectTransform rect, Vector2 dir)
	{
		if (rect == null)
		{
			return Vector3.zero;
		}
		if (dir != Vector2.zero)
		{
			dir /= Mathf.Max(Mathf.Abs(dir.x), Mathf.Abs(dir.y));
		}
		dir = rect.rect.center + Vector2.Scale(rect.rect.size, dir * 0.5f);
		return dir;
	}

	private Selectable FindSelectable(NavigateDirection navDir)
	{
		Vector2 lhs = Vector2.zero;
		Vector3 vector = Vector3.zero;
		switch (navDir)
		{
		case NavigateDirection.Left:
			vector = m_Transform.rotation * Vector3.left;
			lhs = Vector2.left;
			break;
		case NavigateDirection.Right:
			vector = m_Transform.rotation * Vector3.right;
			lhs = Vector2.right;
			break;
		case NavigateDirection.Up:
			vector = m_Transform.rotation * Vector3.up;
			lhs = Vector2.up;
			break;
		case NavigateDirection.Down:
			vector = m_Transform.rotation * Vector3.down;
			lhs = Vector2.down;
			break;
		}
		if (m_Selectable == null || m_Transform == null)
		{
			return null;
		}
		NavigatePanel componentInParent = m_Selectable.GetComponentInParent<NavigatePanel>();
		vector = vector.normalized;
		Vector3 vector2 = Quaternion.Inverse(m_Transform.rotation) * vector;
		Vector3 worldPos = m_Transform.TransformPoint(GetPointOnRectEdge(m_Transform as RectTransform, vector2));
		bool flag = false;
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.PositiveInfinity;
		float num4 = float.PositiveInfinity;
		Selectable result = null;
		RectTransform rectTransform = m_Transform as RectTransform;
		Rect rect = rectTransform.rect;
		Vector2 screenPointOnPanel = UiHelperUtility.GetScreenPointOnPanel(componentInParent, worldPos);
		Vector2 screenPointOnPanel2 = UiHelperUtility.GetScreenPointOnPanel(componentInParent, m_Transform.TransformPoint(rect.center));
		Vector2 zero = Vector2.zero;
		if (navDir == NavigateDirection.Left || navDir == NavigateDirection.Right)
		{
			zero.x = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(0f, rect.yMin, 0f)).y;
			zero.y = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(0f, rect.yMax, 0f)).y;
		}
		else
		{
			zero.x = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(rect.xMin, 0f, 0f)).x;
			zero.y = UiHelperUtility.GetScreenPointOnPanel(componentInParent, rectTransform.TransformPoint(rect.xMax, 0f, 0f)).x;
		}
		bool flag2 = false;
		flag2 = NavigateMask.GetScreenMaskRect(out var rect2);
		AutoNavigatePanel currentAutoNavigate = DefaultSelectable.GetCurrentAutoNavigate();
		for (int i = 0; i < Selectable.allSelectables.Count; i++)
		{
			Selectable selectable = Selectable.allSelectables[i];
			if (selectable == m_Selectable || selectable == null || !selectable.IsInteractable() || selectable.navigation.mode == Navigation.Mode.None)
			{
				continue;
			}
			NavigatePanel componentInParent2 = selectable.GetComponentInParent<NavigatePanel>();
			if (currentAutoNavigate != null)
			{
				if (componentInParent2 == null || componentInParent2.GetNavigatePanel() != currentAutoNavigate)
				{
					continue;
				}
				if (componentInParent != componentInParent2)
				{
					if (!componentInParent2.navigateInEnabled || (componentInParent2.navigationMode == PanelNavigation.Horizontal && (navDir == NavigateDirection.Down || navDir == NavigateDirection.Up)) || (componentInParent2.navigationMode == PanelNavigation.Vertical && (navDir == NavigateDirection.Left || navDir == NavigateDirection.Right)))
					{
						continue;
					}
					AttachableNavigatePanel attachableNavigatePanel = componentInParent2 as AttachableNavigatePanel;
					if (attachableNavigatePanel != null && attachableNavigatePanel.moveInSelectable != null && attachableNavigatePanel.moveInSelectable != selectable)
					{
						continue;
					}
				}
			}
			RectTransform rectTransform2 = selectable.transform as RectTransform;
			bool flag3 = false;
			Vector2 zero2 = Vector2.zero;
			Vector3 position = ((rectTransform2 != null) ? ((Vector3)rectTransform2.rect.center) : Vector3.zero);
			Vector2 screenPointOnPanel3 = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, selectable.transform.TransformPoint(position));
			if (flag2 && !rect2.Contains(screenPointOnPanel3))
			{
				continue;
			}
			if (rectTransform2 != null)
			{
				Rect rect3 = rectTransform2.rect;
				Vector2 vector3 = Vector3.zero;
				Vector2 vector4 = Vector3.zero;
				float num5 = 0f;
				float num6 = 0f;
				if (navDir == NavigateDirection.Down || navDir == NavigateDirection.Up)
				{
					vector3.y = rect3.yMin;
					vector4.y = rect3.yMax;
					num5 = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(vector3)).y;
					num6 = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(vector4)).y;
					if (screenPointOnPanel.y > num5 && screenPointOnPanel.y < num6 && screenPointOnPanel2.y > num5 && screenPointOnPanel2.y < num6)
					{
						continue;
					}
					zero2.x = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(new Vector3(rect3.xMin, 0f, 0f))).x;
					zero2.y = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(new Vector3(rect3.xMax, 0f, 0f))).x;
				}
				else
				{
					vector3.x = rect3.xMin;
					vector4.x = rect3.xMax;
					num5 = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(vector3)).x;
					num6 = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(vector4)).x;
					if (((screenPointOnPanel.x > num5 && screenPointOnPanel.x < num6) || (screenPointOnPanel.x < num5 && screenPointOnPanel.x > num6)) && ((screenPointOnPanel2.x > num5 && screenPointOnPanel2.x < num6) || (screenPointOnPanel2.x < num5 && screenPointOnPanel2.x > num6)))
					{
						continue;
					}
					zero2.x = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(new Vector3(0f, rect3.yMin, 0f))).y;
					zero2.y = UiHelperUtility.GetScreenPointOnPanel(componentInParent2, rectTransform2.TransformPoint(new Vector3(0f, rect3.yMax, 0f))).y;
				}
			}
			if (zero.x > zero.y)
			{
				float x = zero.x;
				zero.x = zero.y;
				zero.y = x;
			}
			if (zero2.x > zero2.y)
			{
				float x2 = zero2.x;
				zero2.x = zero2.y;
				zero2.y = x2;
			}
			float num7 = Mathf.Max(zero.x, zero2.x);
			float num8 = Mathf.Min(zero.y, zero2.y);
			float num9 = num8 - num7;
			float num10 = zero.y - zero.x;
			float num11 = zero2.y - zero2.x;
			if (num9 > 0f)
			{
				if (num10 < 1f || num11 < 1f)
				{
					flag3 = true;
				}
				else if (num9 / num10 > 0.3f || num9 / num11 > 0.3f)
				{
					flag3 = true;
				}
			}
			Vector2 rhs = screenPointOnPanel3 - screenPointOnPanel;
			float num12 = Vector2.Dot(lhs, rhs.normalized);
			if (num12 <= 0f)
			{
				continue;
			}
			float num13 = Vector2.Dot(lhs, rhs);
			if (flag3)
			{
				if (num13 < num)
				{
					num = num13;
					result = selectable;
					if (rhs.sqrMagnitude < num4)
					{
						num4 = rhs.sqrMagnitude;
					}
				}
				else if (Mathf.Abs(num13 - num) < 0.001f && rhs.sqrMagnitude < num4)
				{
					num4 = rhs.sqrMagnitude;
					result = selectable;
				}
				flag = true;
			}
			else
			{
				if (flag)
				{
					continue;
				}
				float sqrMagnitude = rhs.sqrMagnitude;
				if (Mathf.Abs(num13 - num3) < 50f)
				{
					if (sqrMagnitude < num2)
					{
						num2 = sqrMagnitude;
						result = selectable;
					}
				}
				else if (num13 < num3)
				{
					num3 = num13;
					num2 = sqrMagnitude;
					result = selectable;
				}
			}
		}
		return result;
	}

	public Selectable FindSelectableOnLeft()
	{
		if (m_Selectable == null || m_Transform == null)
		{
			return null;
		}
		Navigation navigation = m_Selectable.navigation;
		if (navigation.mode == Navigation.Mode.Explicit)
		{
			if (navigation.selectOnLeft == null || (navigation.selectOnLeft.isActiveAndEnabled && navigation.selectOnLeft.IsInteractable()))
			{
				return navigation.selectOnLeft;
			}
			if (navigation.selectOnLeft != null)
			{
				return navigation.selectOnLeft.FindSelectableOnUp();
			}
		}
		if ((navigation.mode & Navigation.Mode.Horizontal) != 0)
		{
			return FindSelectable(NavigateDirection.Left);
		}
		return null;
	}

	public Selectable FindSelectableOnRight()
	{
		if (m_Selectable == null || m_Transform == null)
		{
			return null;
		}
		Navigation navigation = m_Selectable.navigation;
		if (navigation.mode == Navigation.Mode.Explicit)
		{
			if (navigation.selectOnRight == null || (navigation.selectOnRight.isActiveAndEnabled && navigation.selectOnRight.IsInteractable()))
			{
				return navigation.selectOnRight;
			}
			if (navigation.selectOnRight != null)
			{
				return navigation.selectOnRight.FindSelectableOnUp();
			}
		}
		if ((navigation.mode & Navigation.Mode.Horizontal) != 0)
		{
			return FindSelectable(NavigateDirection.Right);
		}
		return null;
	}

	public Selectable FindSelectableOnUp()
	{
		if (m_Selectable == null || m_Transform == null)
		{
			return null;
		}
		Navigation navigation = m_Selectable.navigation;
		if (navigation.mode == Navigation.Mode.Explicit)
		{
			if (navigation.selectOnUp == null || (navigation.selectOnUp.isActiveAndEnabled && navigation.selectOnUp.IsInteractable()))
			{
				return navigation.selectOnUp;
			}
			if (navigation.selectOnUp != null)
			{
				return navigation.selectOnUp.FindSelectableOnUp();
			}
		}
		if ((navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			return FindSelectable(NavigateDirection.Up);
		}
		return null;
	}

	public Selectable FindSelectableOnDown()
	{
		if (m_Selectable == null || m_Transform == null)
		{
			return null;
		}
		Navigation navigation = m_Selectable.navigation;
		if (navigation.mode == Navigation.Mode.Explicit)
		{
			if (navigation.selectOnDown == null || (navigation.selectOnDown.isActiveAndEnabled && navigation.selectOnDown.IsInteractable()))
			{
				return navigation.selectOnDown;
			}
			if (navigation.selectOnDown != null)
			{
				return navigation.selectOnDown.FindSelectableOnDown();
			}
		}
		if ((navigation.mode & Navigation.Mode.Vertical) != 0)
		{
			return FindSelectable(NavigateDirection.Down);
		}
		return null;
	}
}
