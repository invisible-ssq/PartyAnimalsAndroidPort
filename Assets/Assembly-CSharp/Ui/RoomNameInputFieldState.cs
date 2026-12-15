using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class RoomNameInputFieldState : MonoBehaviour
{
	public float animationTime = 0.15f;

	public RectTransform hoverTransform;

	public float hoverEdge;

	public int caretWidth = 5;

	private InputField m_InputField;

	private Vector2 m_OriginSizeDelta;

	private Vector2 m_HoverSizeDelta;

	private void Awake()
	{
		m_InputField = GetComponent<InputField>();
		m_InputField.caretWidth = caretWidth;
		m_OriginSizeDelta = hoverTransform.sizeDelta;
		m_HoverSizeDelta = m_OriginSizeDelta + new Vector2(hoverEdge, hoverEdge);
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
		hoverTransform.DOSizeDelta(m_HoverSizeDelta, animationTime);
	}

	private void OnExit(PointerEventData eventData)
	{
		if (!m_InputField.isFocused)
		{
			FadeOutHover();
		}
	}

	private void OnSelect(BaseEventData eventData)
	{
		hoverTransform.DOSizeDelta(m_HoverSizeDelta, animationTime);
	}

	private void OnDeselect(BaseEventData eventData)
	{
		hoverTransform.DOSizeDelta(m_OriginSizeDelta, animationTime);
	}

	public void FadeOutHover()
	{
		hoverTransform.DOSizeDelta(m_OriginSizeDelta, animationTime);
	}
}
