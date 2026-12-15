using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class FilterMenuMask : MonoBehaviour
{
	[HideInInspector]
	public RoomFilterMenu roomFilterMenu;

	[HideInInspector]
	public FilterMenu3D filterMenuButton;

	[HideInInspector]
	public Image backButtonMask;

	public float alpha = 0.5f;

	private void Awake()
	{
		backButtonMask = base.transform.GetChild(0).GetComponent<Image>();
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onClick, new Action<PointerEventData>(OnClick));
		EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(backButtonMask.gameObject);
		eventTriggerListener2.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener2.onClick, new Action<PointerEventData>(OnClick));
	}

	public void OnClick(PointerEventData eventData)
	{
		roomFilterMenu.OnCancelClicked(isSelected: true);
		filterMenuButton.isOpened = false;
	}
}
