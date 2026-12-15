using System;
using SystemConfig;
using UnityEngine;

namespace Ui;

public class OptionsSoundRoot : OptionsBaseRoot, OptionsItemSwitchSlider.IValueChangedCallbacks
{
	public OptionsItemSwitchSlider masterVolume;

	public OptionsItemSwitchSlider musicVolume;

	public OptionsItemSwitchSlider interfaceVolume;

	public OptionsItemSwitchSlider characterVolume;

	public OptionsItemSwitchSlider sFxVolume;

	public OptionsItemSwitchSlider ambienceVolume;

	private float m_InitMasterVolume;

	private float m_InitMusicVolume;

	private float m_InitInterfaceVolume;

	private float m_InitCharacterVolume;

	private float m_InitSfxVolume;

	private float m_InitAmbienceVolume;

	public override void Start()
	{
		base.Start();
		masterVolume.AddValueChangedCallback(this);
		musicVolume.AddValueChangedCallback(this);
		interfaceVolume.AddValueChangedCallback(this);
		characterVolume.AddValueChangedCallback(this);
		sFxVolume.AddValueChangedCallback(this);
		ambienceVolume.AddValueChangedCallback(this);
	}

	public override void InitState()
	{
		base.InitState();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			masterVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.masterVolume);
			musicVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.musicVolume);
			interfaceVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume);
			characterVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.characterVolume);
			sFxVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume);
			ambienceVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume);
		}
	}

	public override void BackUpInitValue()
	{
		base.BackUpInitValue();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			m_InitMasterVolume = SingletonMonoBehaviour<SoundManager>.singleton.masterVolume;
			m_InitMusicVolume = SingletonMonoBehaviour<SoundManager>.singleton.musicVolume;
			m_InitInterfaceVolume = SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume;
			m_InitCharacterVolume = SingletonMonoBehaviour<SoundManager>.singleton.characterVolume;
			m_InitSfxVolume = SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume;
			m_InitAmbienceVolume = SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume;
		}
	}

	public override void RevertToInitValue()
	{
		base.RevertToInitValue();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.masterVolume = m_InitMasterVolume;
			SingletonMonoBehaviour<SoundManager>.singleton.musicVolume = m_InitMusicVolume;
			SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume = m_InitInterfaceVolume;
			SingletonMonoBehaviour<SoundManager>.singleton.characterVolume = m_InitCharacterVolume;
			SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume = m_InitSfxVolume;
			SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume = m_InitAmbienceVolume;
		}
	}

	public override void SaveValue()
	{
		base.SaveValue();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			global::SystemConfig.SystemConfig.SetFloat("Sound", "MasterVolume", SingletonMonoBehaviour<SoundManager>.singleton.masterVolume);
			global::SystemConfig.SystemConfig.SetFloat("Sound", "MusicVolume", SingletonMonoBehaviour<SoundManager>.singleton.musicVolume);
			global::SystemConfig.SystemConfig.SetFloat("Sound", "InterfaceVolume", SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume);
			global::SystemConfig.SystemConfig.SetFloat("Sound", "CharacterVolume", SingletonMonoBehaviour<SoundManager>.singleton.characterVolume);
			global::SystemConfig.SystemConfig.SetFloat("Sound", "SFXVolume", SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume);
			global::SystemConfig.SystemConfig.SetFloat("Sound", "AmbienceVolume", SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume);
		}
	}

	public override void ResetValue()
	{
		base.ResetValue();
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.masterVolume = 1f;
			SingletonMonoBehaviour<SoundManager>.singleton.musicVolume = 1f;
			SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume = 1f;
			SingletonMonoBehaviour<SoundManager>.singleton.characterVolume = 1f;
			SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume = 1f;
			SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume = 1f;
			masterVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.masterVolume);
			musicVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.musicVolume);
			interfaceVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume);
			characterVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.characterVolume);
			sFxVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume);
			ambienceVolume.SetValue(SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume);
		}
	}

	public override bool IsOptionValueChanged()
	{
		return Math.Abs(m_InitMasterVolume - SingletonMonoBehaviour<SoundManager>.singleton.masterVolume) > 0.05f || Math.Abs(m_InitMusicVolume - SingletonMonoBehaviour<SoundManager>.singleton.musicVolume) > 0.05f || Math.Abs(m_InitInterfaceVolume - SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume) > 0.05f || Math.Abs(m_InitCharacterVolume - SingletonMonoBehaviour<SoundManager>.singleton.characterVolume) > 0.05f || Math.Abs(m_InitSfxVolume - SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume) > 0.05f || Math.Abs(m_InitAmbienceVolume - SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume) > 0.05f;
	}

	void OptionsItemSwitchSlider.IValueChangedCallbacks.OnValueChanged(OptionsItemSwitchSlider optionsItemSwitchSlider, float value)
	{
		Debug.LogFormat("[OptionsSoundRoot] OnValueChanged optionsItemSwitchSlider: {0}, value: {1}", optionsItemSwitchSlider.name, value);
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			if (optionsItemSwitchSlider == masterVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.masterVolume = value;
			}
			else if (optionsItemSwitchSlider == musicVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.musicVolume = value;
			}
			else if (optionsItemSwitchSlider == interfaceVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.interfaceVolume = value;
			}
			else if (optionsItemSwitchSlider == characterVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.characterVolume = value;
			}
			else if (optionsItemSwitchSlider == sFxVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.sFXVolume = value;
			}
			else if (optionsItemSwitchSlider == ambienceVolume)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.ambienceVolume = value;
			}
		}
	}
}
