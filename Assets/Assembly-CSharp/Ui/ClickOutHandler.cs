using UnityEngine;

namespace Ui;

public class ClickOutHandler : MonoBehaviour
{
	public delegate void ClickOutDelegate();

	public RectTransform rangeRectTransform;

	private ClickOutDelegate m_ClickOutDelegate;

	private void Update()
	{
		if (KMInput.GetMouseButtonUp(0) || KMInput.GetMouseButtonUp(1))
		{
			Vector2 point = rangeRectTransform.InverseTransformPoint(KMInput.mousePosition);
			if (!rangeRectTransform.rect.Contains(point) && m_ClickOutDelegate != null)
			{
				m_ClickOutDelegate();
			}
		}
	}

	public void SetClickOutHandlerDelegate(ClickOutDelegate clickOutDelegate)
	{
		m_ClickOutDelegate = clickOutDelegate;
	}
}
