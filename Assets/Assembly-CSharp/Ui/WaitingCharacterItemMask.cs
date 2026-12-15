using System;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Ui;

public class WaitingCharacterItemMask : MonoBehaviour, CustomRewiredInputModule.IPostInputProcessCallbacks
{
	[HideInInspector]
	public WaitingCharacterItem waitingCharacterItem;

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
		CustomRewiredInputModule.AddPostInputProcessCallbacks(this);
	}

	private void OnDestroy()
	{
		CustomRewiredInputModule.RemovePostInputProcessCallbacks(this);
	}

	public void OnClick(PointerEventData eventData)
	{
		waitingCharacterItem.ResetItem();
	}

	void CustomRewiredInputModule.IPostInputProcessCallbacks.PostInputProcess()
	{
		Player player = ReInput.players.GetPlayer(0);
		if (player != null && player.GetAnyButtonDown() && !(Mathf.Abs(player.GetAxis("UIHorizontal")) > 0.1f) && !(Mathf.Abs(player.GetAxis("UIVertical")) > 0.1f))
		{
			waitingCharacterItem.ResetItem();
		}
	}
}
