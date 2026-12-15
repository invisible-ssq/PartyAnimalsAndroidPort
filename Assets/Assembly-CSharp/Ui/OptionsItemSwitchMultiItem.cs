using System;
using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace Ui;

public class OptionsItemSwitchMultiItem : SbBehaviour, SwitchMultiItem.IValueChangedCallbacks
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(OptionsItemSwitchMultiItem optionsItemSwitchMultiItem, string newValue, int index);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	public OptionsItemBackground optionsItemBackground;

	public SwitchMultiItem switchMultiItem;

	public void AddValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Add(callbacks);
	}

	public void RemoveValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Remove(callbacks);
	}

	protected override void Start()
	{
		base.Start();
		switchMultiItem.AddValueChangedCallback(this);
		AddOnMoveAction(OnMove);
		if (optionsItemBackground != null)
		{
			SpriteButton spriteButton = m_SpriteButton;
			spriteButton.onButtonSelectedSound = (Action<bool>)Delegate.Combine(spriteButton.onButtonSelectedSound, new Action<bool>(optionsItemBackground.PlayHover));
		}
	}

	private void OnDestroy()
	{
		if (switchMultiItem != null)
		{
			switchMultiItem.RemoveValueChangedCallback(this);
		}
	}

	public void SetOptions(List<string> options)
	{
		switchMultiItem.SetOptions(options);
	}

	public void SetValue(string value)
	{
		switchMultiItem.SetValue(value);
	}

	public void TweenToValue(string value)
	{
		switchMultiItem.TweenToValue(value);
	}

	void SwitchMultiItem.IValueChangedCallbacks.OnValueChanged(SwitchMultiItem switchMultiItem, string newValue, int index)
	{
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, newValue, index);
		}
	}

	private void OnMove(AxisEventData eventData)
	{
		switch (eventData.moveDir)
		{
		case MoveDirection.Left:
			switchMultiItem.OnLeftButtonSubmit(isSelected: true);
			break;
		case MoveDirection.Right:
			switchMultiItem.OnRightButtonSubmit(isSelected: true);
			break;
		}
	}
}
