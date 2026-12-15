using System.Collections.Generic;
using Tayx.Graphy.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Tayx.Graphy.CustomizationScene;

public class CustomizeGraphy : MonoBehaviour
{
	[Header("Customize Graphy")]
	[SerializeField]
	private G_CUIColorPicker m_colorPicker = null;

	[SerializeField]
	private Toggle m_backgroundToggle = null;

	[SerializeField]
	private Dropdown m_graphyModeDropdown = null;

	[SerializeField]
	private Button m_backgroundColorButton = null;

	[SerializeField]
	private Dropdown m_graphModulePositionDropdown = null;

	[Header("Fps")]
	[SerializeField]
	private Dropdown m_fpsModuleStateDropdown = null;

	[SerializeField]
	private InputField m_goodInputField = null;

	[SerializeField]
	private InputField m_cautionInputField = null;

	[SerializeField]
	private Button m_goodColorButton = null;

	[SerializeField]
	private Button m_cautionColorButton = null;

	[SerializeField]
	private Button m_criticalColorButton = null;

	[SerializeField]
	private Slider m_timeToResetMinMaxSlider = null;

	[SerializeField]
	private Slider m_fpsGraphResolutionSlider = null;

	[SerializeField]
	private Slider m_fpsTextUpdateRateSlider = null;

	[Header("Memory")]
	[SerializeField]
	private Dropdown m_ramModuleStateDropdown = null;

	[SerializeField]
	private Button m_reservedColorButton = null;

	[SerializeField]
	private Button m_allocatedColorButton = null;

	[SerializeField]
	private Button m_monoColorButton = null;

	[SerializeField]
	private Slider m_ramGraphResolutionSlider = null;

	[SerializeField]
	private Slider m_ramTextUpdateRateSlider = null;

	[Header("Audio")]
	[SerializeField]
	private Dropdown m_audioModuleStateDropdown = null;

	[SerializeField]
	private Button m_audioGraphColorButton = null;

	[SerializeField]
	private Dropdown m_findAudioListenerDropdown = null;

	[SerializeField]
	private Dropdown m_fttWindowDropdown = null;

	[SerializeField]
	private Slider m_spectrumSizeSlider = null;

	[SerializeField]
	private Slider m_audioGraphResolutionSlider = null;

	[SerializeField]
	private Slider m_audioTextUpdateRateSlider = null;

	[Header("Advanced")]
	[SerializeField]
	private Dropdown m_advancedModulePositionDropdown = null;

	[SerializeField]
	private Toggle m_advancedModuleToggle = null;

	[Header("Other")]
	[SerializeField]
	private Button m_musicButton = null;

	[SerializeField]
	private Button m_sfxButton = null;

	[SerializeField]
	private Slider m_musicVolumeSlider = null;

	[SerializeField]
	private Slider m_sfxVolumeSlider = null;

	[SerializeField]
	private AudioSource m_musicAudioSource = null;

	[SerializeField]
	private AudioSource m_sfxAudioSource = null;

	[SerializeField]
	private List<AudioClip> m_sfxAudioClips = new List<AudioClip>();

	private GraphyManager m_graphyManager = null;

	private void OnEnable()
	{
		m_graphyManager = G_Singleton<GraphyManager>.Instance;
		SetupCallbacks();
	}

	private void SetupCallbacks()
	{
		m_backgroundToggle.onValueChanged.RemoveAllListeners();
		m_backgroundColorButton.onClick.RemoveAllListeners();
		m_graphyModeDropdown.onValueChanged.RemoveAllListeners();
		m_graphModulePositionDropdown.onValueChanged.RemoveAllListeners();
		m_fpsModuleStateDropdown.onValueChanged.RemoveAllListeners();
		m_goodInputField.onValueChanged.RemoveAllListeners();
		m_cautionInputField.onValueChanged.RemoveAllListeners();
		m_goodColorButton.onClick.RemoveAllListeners();
		m_cautionColorButton.onClick.RemoveAllListeners();
		m_criticalColorButton.onClick.RemoveAllListeners();
		m_timeToResetMinMaxSlider.onValueChanged.RemoveAllListeners();
		m_fpsGraphResolutionSlider.onValueChanged.RemoveAllListeners();
		m_fpsTextUpdateRateSlider.onValueChanged.RemoveAllListeners();
		m_ramModuleStateDropdown.onValueChanged.RemoveAllListeners();
		m_reservedColorButton.onClick.RemoveAllListeners();
		m_allocatedColorButton.onClick.RemoveAllListeners();
		m_monoColorButton.onClick.RemoveAllListeners();
		m_ramGraphResolutionSlider.onValueChanged.RemoveAllListeners();
		m_ramTextUpdateRateSlider.onValueChanged.RemoveAllListeners();
		m_audioModuleStateDropdown.onValueChanged.RemoveAllListeners();
		m_audioGraphColorButton.onClick.RemoveAllListeners();
		m_findAudioListenerDropdown.onValueChanged.RemoveAllListeners();
		m_fttWindowDropdown.onValueChanged.RemoveAllListeners();
		m_spectrumSizeSlider.onValueChanged.RemoveAllListeners();
		m_audioGraphResolutionSlider.onValueChanged.RemoveAllListeners();
		m_audioTextUpdateRateSlider.onValueChanged.RemoveAllListeners();
		m_advancedModulePositionDropdown.onValueChanged.RemoveAllListeners();
		m_advancedModuleToggle.onValueChanged.RemoveAllListeners();
		m_musicButton.onClick.RemoveAllListeners();
		m_sfxButton.onClick.RemoveAllListeners();
		m_musicVolumeSlider.onValueChanged.RemoveAllListeners();
		m_sfxVolumeSlider.onValueChanged.RemoveAllListeners();
		m_backgroundToggle.onValueChanged.AddListener(delegate(bool value)
		{
			m_graphyManager.Background = value;
		});
		m_backgroundColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_backgroundColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_backgroundColorButton.GetComponent<Image>().color = color;
				m_graphyManager.BackgroundColor = color;
			});
		});
		m_graphyModeDropdown.onValueChanged.AddListener(delegate(int value)
		{
			switch ((GraphyManager.Mode)value)
			{
			case GraphyManager.Mode.FULL:
				m_fpsGraphResolutionSlider.maxValue = 300f;
				m_ramGraphResolutionSlider.maxValue = 300f;
				m_audioGraphResolutionSlider.maxValue = 300f;
				break;
			case GraphyManager.Mode.LIGHT:
				m_fpsGraphResolutionSlider.maxValue = 128f;
				m_ramGraphResolutionSlider.maxValue = 128f;
				m_audioGraphResolutionSlider.maxValue = 128f;
				break;
			}
			m_graphyManager.GraphyMode = (GraphyManager.Mode)value;
		});
		m_graphModulePositionDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.GraphModulePosition = (GraphyManager.ModulePosition)value;
		});
		m_fpsModuleStateDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.FpsModuleState = (GraphyManager.ModuleState)value;
		});
		m_goodInputField.onValueChanged.AddListener(delegate(string value)
		{
			if (int.TryParse(value, out var result2))
			{
				m_graphyManager.GoodFPSThreshold = result2;
			}
		});
		m_cautionInputField.onValueChanged.AddListener(delegate(string value)
		{
			if (int.TryParse(value, out var result))
			{
				m_graphyManager.CautionFPSThreshold = result;
			}
		});
		m_goodColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_goodColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_goodColorButton.GetComponent<Image>().color = color;
				m_graphyManager.GoodFPSColor = color;
			});
		});
		m_cautionColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_cautionColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_cautionColorButton.GetComponent<Image>().color = color;
				m_graphyManager.CautionFPSColor = color;
			});
		});
		m_criticalColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_criticalColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_criticalColorButton.GetComponent<Image>().color = color;
				m_graphyManager.CriticalFPSColor = color;
			});
		});
		m_timeToResetMinMaxSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.TimeToResetMinMaxFps = (int)value;
		});
		m_fpsGraphResolutionSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.FpsGraphResolution = (int)value;
		});
		m_fpsTextUpdateRateSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.FpsTextUpdateRate = (int)value;
		});
		m_ramModuleStateDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.RamModuleState = (GraphyManager.ModuleState)value;
		});
		m_reservedColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_reservedColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_reservedColorButton.GetComponent<Image>().color = color;
				m_graphyManager.ReservedRamColor = color;
			});
		});
		m_allocatedColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_allocatedColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_allocatedColorButton.GetComponent<Image>().color = color;
				m_graphyManager.AllocatedRamColor = color;
			});
		});
		m_monoColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_monoColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_monoColorButton.GetComponent<Image>().color = color;
				m_graphyManager.MonoRamColor = color;
			});
		});
		m_ramGraphResolutionSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.RamGraphResolution = (int)value;
		});
		m_ramTextUpdateRateSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.RamTextUpdateRate = (int)value;
		});
		m_audioModuleStateDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.AudioModuleState = (GraphyManager.ModuleState)value;
		});
		m_audioGraphColorButton.onClick.AddListener(delegate
		{
			m_colorPicker.SetOnValueChangeCallback(null);
			m_colorPicker.Color = m_audioGraphColorButton.GetComponent<Image>().color;
			m_colorPicker.SetOnValueChangeCallback(delegate(Color color)
			{
				m_audioGraphColorButton.GetComponent<Image>().color = color;
				m_graphyManager.AudioGraphColor = color;
			});
		});
		m_findAudioListenerDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.FindAudioListenerInCameraIfNull = (GraphyManager.LookForAudioListener)value;
		});
		m_fttWindowDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.FftWindow = (FFTWindow)value;
		});
		m_spectrumSizeSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.SpectrumSize = (int)value;
		});
		m_audioGraphResolutionSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.AudioGraphResolution = (int)value;
		});
		m_audioTextUpdateRateSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_graphyManager.AudioTextUpdateRate = (int)value;
		});
		m_advancedModulePositionDropdown.onValueChanged.AddListener(delegate(int value)
		{
			m_graphyManager.AdvancedModulePosition = (GraphyManager.ModulePosition)value;
		});
		m_advancedModuleToggle.onValueChanged.AddListener(delegate(bool value)
		{
			m_graphyManager.AdvancedModuleState = ((!value) ? GraphyManager.ModuleState.OFF : GraphyManager.ModuleState.FULL);
		});
		m_musicButton.onClick.AddListener(ToggleMusic);
		m_sfxButton.onClick.AddListener(PlayRandomSFX);
		m_musicVolumeSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_musicAudioSource.volume = value / 100f;
		});
		m_sfxVolumeSlider.onValueChanged.AddListener(delegate(float value)
		{
			m_sfxAudioSource.volume = value / 100f;
		});
	}

	private void ToggleMusic()
	{
		if (m_musicAudioSource.isPlaying)
		{
			m_musicAudioSource.Pause();
		}
		else
		{
			m_musicAudioSource.Play();
		}
	}

	private void PlayRandomSFX()
	{
		if (m_sfxAudioClips.Count > 0)
		{
			m_sfxAudioSource.clip = m_sfxAudioClips[Random.Range(0, m_sfxAudioClips.Count)];
			m_sfxAudioSource.Play();
		}
	}
}
