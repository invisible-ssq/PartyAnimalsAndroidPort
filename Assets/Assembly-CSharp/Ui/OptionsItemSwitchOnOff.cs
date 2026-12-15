using System;
using System.Collections.Generic;

namespace Ui;

public class OptionsItemSwitchOnOff : SbBehaviour, SwitchOnOff.IStateChangedCallbacks
{
	public interface IStateChangedCallbacks
	{
		void OnStateChanged(OptionsItemSwitchOnOff optionsItemSwitchOnOff, bool newState);
	}

	private HashSet<IStateChangedCallbacks> m_StateChangedCallbackses = new HashSet<IStateChangedCallbacks>();

	public OptionsItemBackground optionsItemBackground;

	public SwitchOnOff switchOnOff;

	public void AddStateChangedCallback(IStateChangedCallbacks callbacks)
	{
		m_StateChangedCallbackses.Add(callbacks);
	}

	public void RemoveStateChangedCallback(IStateChangedCallbacks callbacks)
	{
		m_StateChangedCallbackses.Remove(callbacks);
	}

	protected override void Start()
	{
		base.Start();
		switchOnOff.AddStateChangedCallback(this);
		AddButtonSubmittedAction(switchOnOff.InvokeButtonSubmit);
		if (optionsItemBackground != null)
		{
			SpriteButton spriteButton = m_SpriteButton;
			spriteButton.onButtonSelectedSound = (Action<bool>)Delegate.Combine(spriteButton.onButtonSelectedSound, new Action<bool>(optionsItemBackground.PlayHover));
		}
	}

	private void OnDestroy()
	{
		if (switchOnOff != null)
		{
			switchOnOff.RemoveStateChangedCallback(this);
		}
		m_StateChangedCallbackses.Clear();
	}

	public override void SetDisabledImmediately(bool disabled)
	{
		base.SetDisabledImmediately(disabled);
		switchOnOff.SetDisabledImmediately(disabled);
	}

	public void SetState(bool isOn)
	{
		switchOnOff.SetState(isOn);
	}

	public void TweenToState(bool isOn)
	{
		switchOnOff.TweenToState(isOn);
	}

	void SwitchOnOff.IStateChangedCallbacks.OnStateChanged(SwitchOnOff switchOnOff, bool newState)
	{
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(this, newState);
		}
	}
}
