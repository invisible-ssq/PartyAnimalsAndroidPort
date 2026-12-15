using System.Collections.Generic;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SwitchListBox : MonoBehaviour
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(SwitchListBox switchListBox, string newValue, int index);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	public string dropDownListOpenSound;

	public string dropDownListCloseSound;

	public Dropdown dropdown;

	public RectTransform templateItem;

	public Color selectedItemColor = Color.yellow;

	private RectTransform m_DropRectTransform;

	private int m_DefaultChildCount = 0;

	private List<string> m_Options = new List<string>();

	private bool m_ExpandedInLastFrame;

	private bool m_IsDropDownListOpen;

	public bool isDropDownListOpen
	{
		get
		{
			return m_IsDropDownListOpen;
		}
		set
		{
			if (m_IsDropDownListOpen != value)
			{
				m_IsDropDownListOpen = value;
				if (m_IsDropDownListOpen)
				{
					PlayDropDownListSound(dropDownListOpenSound);
				}
				else
				{
					PlayDropDownListSound(dropDownListCloseSound);
				}
			}
		}
	}

	public void AddValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Add(callbacks);
	}

	public void RemoveValueChangedCallback(IValueChangedCallbacks callbacks)
	{
		m_ValueChangedCallbackses.Remove(callbacks);
	}

	private void PlayDropDownListSound(string soundId)
	{
		if (!(soundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(soundId);
		}
	}

	private void Awake()
	{
		dropdown.onValueChanged.AddListener(delegate(int index)
		{
			OnValueChanged(index);
		});
		m_DropRectTransform = dropdown.GetComponent<RectTransform>();
		m_DefaultChildCount = m_DropRectTransform.childCount;
	}

	private void Update()
	{
		if (m_DefaultChildCount != m_DropRectTransform.childCount)
		{
			Transform transform = dropdown.transform.Find("Dropdown List");
			if (transform != null)
			{
				isDropDownListOpen = true;
				ScrollRect component = transform.GetComponent<ScrollRect>();
				RectTransform content = component.content;
				Transform child = content.GetChild(dropdown.value + 1);
				Toggle component2 = child.GetComponent<Toggle>();
				ColorBlock colors = component2.colors;
				colors.highlightedColor = component2.colors.normalColor;
				colors.pressedColor = component2.colors.normalColor;
				colors.disabledColor = component2.colors.normalColor;
				component2.colors = colors;
				Transform transform2 = component2.transform.Find("Item Label");
				Text component3 = transform2.GetComponent<Text>();
				component3.color = selectedItemColor;
			}
			else
			{
				isDropDownListOpen = false;
			}
		}
		else
		{
			isDropDownListOpen = false;
		}
	}

	private void OnValueChanged(int index)
	{
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, m_Options[index], index);
		}
	}

	public void SetOptions(List<string> options)
	{
		m_Options.Clear();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		for (int i = 0; i < options.Count; i++)
		{
			string text = options[i];
			m_Options.Add(text);
			Dropdown.OptionData item = new Dropdown.OptionData(text);
			list.Add(item);
		}
		dropdown.options = list;
		float num = Mathf.Min(5.5f, options.Count);
		Vector2 sizeDelta = new Vector2(dropdown.template.sizeDelta.x, templateItem.sizeDelta.y * num);
		dropdown.template.sizeDelta = sizeDelta;
	}

	public void SetTermOptions(List<string> options)
	{
		m_Options.Clear();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		for (int i = 0; i < options.Count; i++)
		{
			string term = options[i];
			term = LocalizationManager.GetTranslation(term);
			m_Options.Add(term);
			Dropdown.OptionData item = new Dropdown.OptionData(term);
			list.Add(item);
		}
		dropdown.options = list;
		float num = Mathf.Min(5.5f, options.Count);
		Vector2 sizeDelta = new Vector2(dropdown.template.sizeDelta.x, templateItem.sizeDelta.y * num);
		dropdown.template.sizeDelta = sizeDelta;
	}

	public void SetValue(string value)
	{
		int num = m_Options.IndexOf(value);
		if (num >= 0)
		{
			dropdown.value = num;
		}
		else
		{
			dropdown.value = 0;
		}
	}

	public void ShowDropdown(bool isSelect)
	{
		dropdown.Show();
	}

	public string GetValue()
	{
		if (m_Options.Count > dropdown.value)
		{
			return m_Options[dropdown.value];
		}
		return string.Empty;
	}
}
