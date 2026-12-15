using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SwitchSlider : MonoBehaviour
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(SwitchSlider switchSlider, float value);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	public TextMeshProUGUI textMeshProUGUI;

	public Slider slider;

	public void AddValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Add(callbacks);
	}

	public void RemoveValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Remove(callbacks);
	}

	private void Start()
	{
		SetText();
		slider.onValueChanged.AddListener(delegate(float value)
		{
			OnValueChanged(value);
		});
	}

	public void SetValue(float value)
	{
		slider.value = value;
	}

	public void SetText()
	{
		textMeshProUGUI.text = Mathf.FloorToInt(slider.value * 100f).ToString();
	}

	private void OnValueChanged(float value)
	{
		SetText();
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, value);
		}
	}
}
