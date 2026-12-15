using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class OptionsItemSwitchSlider : SbBehaviour, SwitchSlider.IValueChangedCallbacks
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(OptionsItemSwitchSlider optionsItemSwitchSlider, float value);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	public OptionsItemBackground optionsItemBackground;

	public SwitchSlider switchSlider;

	public CustomEventEmitter sliderEventEmitter;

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
		switchSlider.AddValueChangedCallback(this);
		AddOnMoveAction(OnMove);
		if (optionsItemBackground != null)
		{
			SpriteButton spriteButton = m_SpriteButton;
			spriteButton.onButtonSelectedSound = (Action<bool>)Delegate.Combine(spriteButton.onButtonSelectedSound, new Action<bool>(optionsItemBackground.PlayHover));
		}
	}

	public void SetValue(float value)
	{
		switchSlider.SetValue(value);
	}

	public float GetValue()
	{
		return switchSlider.slider.value;
	}

	void SwitchSlider.IValueChangedCallbacks.OnValueChanged(SwitchSlider switchSlider, float value)
	{
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, value);
		}
	}

	private void OnMove(AxisEventData eventData)
	{
		float value = switchSlider.slider.value;
		switchSlider.slider.OnMove(eventData);
		if (sliderEventEmitter != null && Mathf.Abs(value - switchSlider.slider.value) > 0.01f)
		{
			sliderEventEmitter.PlayRelease(obj: true);
		}
	}
}
