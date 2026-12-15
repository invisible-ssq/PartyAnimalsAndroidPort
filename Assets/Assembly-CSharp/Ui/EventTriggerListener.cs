using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class EventTriggerListener : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
	public Action<PointerEventData> onClick;

	public Action<PointerEventData> onRightButtonClick;

	public Action<PointerEventData> onRightDown;

	public Action<PointerEventData> onRightUp;

	public Action<PointerEventData> onDown;

	public Action<PointerEventData> onEnter;

	public Action<PointerEventData> onExit;

	public Action<PointerEventData> onUp;

	public Action<BaseEventData> onSelect;

	public Action<AxisEventData> onAxisSelect;

	public Action<BaseEventData> onDeselect;

	public Action<BaseEventData> onUpdateSelect;

	public Action<BaseEventData> onSubmit;

	public static EventTriggerListener Get(GameObject go)
	{
		EventTriggerListener eventTriggerListener = go.GetComponent<EventTriggerListener>();
		if (eventTriggerListener == null)
		{
			eventTriggerListener = go.AddComponent<EventTriggerListener>();
		}
		return eventTriggerListener;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (onEnter != null)
		{
			onEnter(eventData);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			if (onClick != null)
			{
				onClick(eventData);
			}
		}
		else if (eventData.button == PointerEventData.InputButton.Right && onRightButtonClick != null)
		{
			onRightButtonClick(eventData);
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.pointerId == -1)
		{
			if (onDown != null)
			{
				onDown(eventData);
			}
		}
		else if (eventData.pointerId == -2 && onRightDown != null)
		{
			onRightDown(eventData);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.pointerId == -1)
		{
			if (onUp != null)
			{
				onUp(eventData);
			}
		}
		else if (eventData.pointerId == -2 && onRightUp != null)
		{
			onRightUp(eventData);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (onExit != null)
		{
			onExit(eventData);
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (onSelect != null)
		{
			onSelect(eventData);
		}
		if (eventData is AxisEventData && onAxisSelect != null)
		{
			onAxisSelect((AxisEventData)eventData);
		}
	}

	public void OnUpdateSelected(BaseEventData eventData)
	{
		if (onUpdateSelect != null)
		{
			onUpdateSelect(eventData);
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		if (onDeselect != null)
		{
			onDeselect(eventData);
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		if (onSubmit != null)
		{
			onSubmit(eventData);
		}
	}
}
