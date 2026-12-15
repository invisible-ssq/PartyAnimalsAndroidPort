using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class InputFieldHoverEffect : MonoBehaviour
{
	public BreatheEffect breatheEffect;

	private InputFieldWrapper m_InputFieldWrapper = new InputFieldWrapper();

	private void Awake()
	{
		m_InputFieldWrapper.Initialize(base.gameObject);
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener.onEnter = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onEnter, new Action<PointerEventData>(OnEnter));
		EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener2.onExit = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener2.onExit, new Action<PointerEventData>(OnExit));
		EventTriggerListener eventTriggerListener3 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener3.onSelect = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener3.onSelect, new Action<BaseEventData>(OnSelect));
		EventTriggerListener eventTriggerListener4 = EventTriggerListener.Get(base.gameObject);
		eventTriggerListener4.onDeselect = (Action<BaseEventData>)Delegate.Combine(eventTriggerListener4.onDeselect, new Action<BaseEventData>(OnDeselect));
	}

	private void OnEnter(PointerEventData eventData)
	{
		if ((!m_InputFieldWrapper.IsValid() || !m_InputFieldWrapper.isFocused) && breatheEffect != null)
		{
			breatheEffect.StartEffect();
		}
	}

	private void OnExit(PointerEventData eventData)
	{
		if ((!m_InputFieldWrapper.IsValid() || !m_InputFieldWrapper.isFocused) && breatheEffect != null)
		{
			breatheEffect.StopEffect(isDirect: true);
		}
	}

	private void OnSelect(BaseEventData eventData)
	{
		if (eventData is AxisEventData)
		{
			OnEnter(null);
		}
	}

	private void OnDeselect(BaseEventData eventData)
	{
		OnExit(null);
	}
}
