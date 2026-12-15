using System;
using System.Collections.Generic;

namespace Ui;

public class OptionsItemSwitchListBox : SbBehaviour, SwitchListBox.IValueChangedCallbacks
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(OptionsItemSwitchListBox optionsItemSwitchListBox, string newValue, int index);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	public OptionsItemBackground optionsItemBackground;

	public SwitchListBox switchListBox;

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
		switchListBox.AddValueChangedCallback(this);
		AddButtonSubmittedAction(switchListBox.ShowDropdown);
		if (optionsItemBackground != null)
		{
			SpriteButton spriteButton = m_SpriteButton;
			spriteButton.onButtonSelectedSound = (Action<bool>)Delegate.Combine(spriteButton.onButtonSelectedSound, new Action<bool>(optionsItemBackground.PlayHover));
		}
	}

	private void OnDestroy()
	{
		if (switchListBox != null)
		{
			switchListBox.RemoveValueChangedCallback(this);
		}
	}

	public void SetOptions(List<string> options)
	{
		switchListBox.SetOptions(options);
	}

	public override void SetDisabledImmediately(bool disabled)
	{
		base.SetDisabledImmediately(disabled);
		switchListBox.dropdown.enabled = !disabled;
	}

	public void SetTermOptions(List<string> options)
	{
		switchListBox.SetTermOptions(options);
	}

	public void SetValue(string value)
	{
		switchListBox.SetValue(value);
	}

	void SwitchListBox.IValueChangedCallbacks.OnValueChanged(SwitchListBox switchListBox, string newValue, int index)
	{
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, newValue, index);
		}
	}
}
