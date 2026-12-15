using SystemConfig;
using UnityEngine;

namespace Ui;

public class OptionsDisplayRoot : OptionsBaseRoot, OptionsItemSwitchOnOff.IStateChangedCallbacks, DisplayConfig.IUiVisibilityChangeCallback
{
	public OptionsItemSwitchOnOff inGameUi;

	public OptionsItemSwitchOnOff showFps;

	public OptionsItemSwitchOnOff showPing;

	public OptionsItemSwitchOnOff showCharacterName;

	private bool m_InitInGameUi;

	private bool m_InitShowFps;

	private bool m_InitShowPing;

	private bool m_InitShowCharacterName;

	public override void Start()
	{
		base.Start();
		inGameUi.AddStateChangedCallback(this);
		showFps.AddStateChangedCallback(this);
		showPing.AddStateChangedCallback(this);
		showCharacterName.AddStateChangedCallback(this);
		AutoCreateSingleton<DisplayConfig>.singleton.AddUiVisibilityChangeCallback(this);
	}

	private void OnDestroy()
	{
		if (inGameUi != null)
		{
			inGameUi.RemoveStateChangedCallback(this);
		}
		if (showFps != null)
		{
			showFps.RemoveStateChangedCallback(this);
		}
		if (showPing != null)
		{
			showPing.RemoveStateChangedCallback(this);
		}
		if (showCharacterName != null)
		{
			showCharacterName.RemoveStateChangedCallback(this);
		}
		if (AutoCreateSingleton<DisplayConfig>.singleton != null)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.RemoveUiVisibilityChangeCallback(this);
		}
	}

	public override void InitState()
	{
		base.InitState();
		inGameUi.SetState(AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
		showFps.SetState(AutoCreateSingleton<DisplayConfig>.singleton.showFps);
		showPing.SetState(AutoCreateSingleton<DisplayConfig>.singleton.showPing);
		showCharacterName.SetState(AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames);
		UpdateDisableState(!AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
	}

	public override void BackUpInitValue()
	{
		base.BackUpInitValue();
		m_InitInGameUi = AutoCreateSingleton<DisplayConfig>.singleton.showMainUi;
		m_InitShowFps = AutoCreateSingleton<DisplayConfig>.singleton.showFps;
		m_InitShowPing = AutoCreateSingleton<DisplayConfig>.singleton.showPing;
		m_InitShowCharacterName = AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames;
	}

	public override void RevertToInitValue()
	{
		base.RevertToInitValue();
		AutoCreateSingleton<DisplayConfig>.singleton.showMainUi = m_InitInGameUi;
		AutoCreateSingleton<DisplayConfig>.singleton.showFps = m_InitShowFps;
		AutoCreateSingleton<DisplayConfig>.singleton.showPing = m_InitShowPing;
		AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames = m_InitShowCharacterName;
	}

	public override void SaveValue()
	{
		base.SaveValue();
		global::SystemConfig.SystemConfig.SetEnum("Display", "Language", AutoCreateSingleton<DisplayConfig>.singleton.language);
		global::SystemConfig.SystemConfig.SetBoolean("Display", "Show Fight Ui", AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
		global::SystemConfig.SystemConfig.SetBoolean("Display", "Show Fps", AutoCreateSingleton<DisplayConfig>.singleton.showFps);
		global::SystemConfig.SystemConfig.SetBoolean("Display", "Show Ping", AutoCreateSingleton<DisplayConfig>.singleton.showPing);
		global::SystemConfig.SystemConfig.SetBoolean("Display", "Show Player Names", AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames);
	}

	public override void ResetValue()
	{
		base.ResetValue();
		AutoCreateSingleton<DisplayConfig>.singleton.showMainUi = true;
		UpdateDisableState(!AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
		AutoCreateSingleton<DisplayConfig>.singleton.showFps = false;
		AutoCreateSingleton<DisplayConfig>.singleton.showPing = false;
		AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames = true;
	}

	public override bool IsOptionValueChanged()
	{
		return m_InitInGameUi != AutoCreateSingleton<DisplayConfig>.singleton.showMainUi || m_InitShowFps != AutoCreateSingleton<DisplayConfig>.singleton.showFps || m_InitShowPing != AutoCreateSingleton<DisplayConfig>.singleton.showPing || m_InitShowCharacterName != AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames;
	}

	private void UpdateDisableState(bool disable)
	{
		showFps.SetDisabledImmediately(disable);
		showPing.SetDisabledImmediately(disable);
		showCharacterName.SetDisabledImmediately(disable);
	}

	void OptionsItemSwitchOnOff.IStateChangedCallbacks.OnStateChanged(OptionsItemSwitchOnOff switchOnOff, bool newState)
	{
		Debug.LogFormat("[OptionsDisplayRoot] OnStateChanged switchOnOff: {0}, newState: {1}", switchOnOff.name, newState);
		if (switchOnOff == inGameUi)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.showMainUi = newState;
			UpdateDisableState(!AutoCreateSingleton<DisplayConfig>.singleton.showMainUi);
		}
		else if (switchOnOff == showFps)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.showFps = newState;
		}
		else if (switchOnOff == showPing)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.showPing = newState;
		}
		else if (switchOnOff == showCharacterName)
		{
			AutoCreateSingleton<DisplayConfig>.singleton.showPlayerNames = newState;
		}
	}

	void DisplayConfig.IUiVisibilityChangeCallback.OnShowFpsChanged(bool isVisible)
	{
		showFps.TweenToState(isVisible);
	}

	void DisplayConfig.IUiVisibilityChangeCallback.OnShowDelayChanged(bool isVisible)
	{
	}

	void DisplayConfig.IUiVisibilityChangeCallback.OnShowPlayerNamesChanged(bool isVisible)
	{
		showCharacterName.TweenToState(isVisible);
	}

	void DisplayConfig.IUiVisibilityChangeCallback.OnShowMainUiChanged(bool isVisible)
	{
		inGameUi.TweenToState(isVisible);
	}

	void DisplayConfig.IUiVisibilityChangeCallback.OnShowPingChanged(bool isVisible)
	{
		showPing.TweenToState(isVisible);
	}
}
