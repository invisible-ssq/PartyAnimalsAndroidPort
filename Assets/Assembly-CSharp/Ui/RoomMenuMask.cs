using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class RoomMenuMask : MonoBehaviour
{
	[HideInInspector]
	public RoomMenu roomMenu;

	[HideInInspector]
	public Image backButtonMask;

	private void Awake()
	{
		backButtonMask = base.transform.GetChild(0).GetComponent<Image>();
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onClick, new Action<PointerEventData>(OnClick));
		EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener2.onRightButtonClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener2.onRightButtonClick, new Action<PointerEventData>(OnClick));
		EventTriggerListener eventTriggerListener3 = EventTriggerListener.Get(backButtonMask.gameObject);
		eventTriggerListener3.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener3.onClick, new Action<PointerEventData>(OnClick));
		EventTriggerListener eventTriggerListener4 = EventTriggerListener.Get(backButtonMask.gameObject);
		eventTriggerListener4.onRightButtonClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener4.onRightButtonClick, new Action<PointerEventData>(OnClick));
	}

	public void OnClick(PointerEventData eventData)
	{
		roomMenu.DestroyRoomMenu();
	}
}
