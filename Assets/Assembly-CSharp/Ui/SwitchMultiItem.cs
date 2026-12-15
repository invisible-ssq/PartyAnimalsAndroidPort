using System;
using System.Collections.Generic;
using DG.Tweening;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class SwitchMultiItem : MonoBehaviour
{
	public interface IValueChangedCallbacks
	{
		void OnValueChanged(SwitchMultiItem switchMultiItem, string newValue, int index);
	}

	private HashSet<IValueChangedCallbacks> m_ValueChangedCallbackses = new HashSet<IValueChangedCallbacks>();

	private List<string> m_Options = new List<string>();

	private int m_CurrentIndex = 0;

	public SpriteButton leftButton;

	public SpriteButton rightButton;

	public GameObject templateTextGo;

	public RectTransform maskRectTransform;

	public RectTransform textRootRectTransform;

	public float tweenTime = 0.2f;

	private Tweener m_Tweener;

	private float m_TextItemWidth;

	private int currentIndex
	{
		get
		{
			return m_CurrentIndex;
		}
		set
		{
			value = ((m_Options.Count >= 2) ? Mathf.Clamp(value, 0, m_Options.Count - 1) : 0);
			if (m_CurrentIndex != value)
			{
				m_CurrentIndex = value;
				leftButton.TweenToDisabled(m_CurrentIndex == 0);
				rightButton.TweenToDisabled(m_CurrentIndex >= m_Options.Count - 1);
			}
		}
	}

	public float textItemWidth
	{
		get
		{
			if (m_TextItemWidth == 0f)
			{
				m_TextItemWidth = maskRectTransform.sizeDelta.x;
			}
			return m_TextItemWidth;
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

	private void Awake()
	{
		SpriteButton spriteButton = leftButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnLeftButtonClicked));
		SpriteButton spriteButton2 = rightButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnRightButtonClicked));
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Tweener);
	}

	private void OnLeftButtonClicked(bool isSelected)
	{
		int num = Mathf.Clamp(currentIndex - 1, 0, m_Options.Count - 1);
		if (currentIndex == num)
		{
			return;
		}
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, m_Options[num], num);
		}
	}

	public void OnLeftButtonSubmit(bool isSelected)
	{
		OnLeftButtonClicked(isSelected);
		CustomEventEmitter component = leftButton.GetComponent<CustomEventEmitter>();
		if (component != null && component.releaseSound)
		{
			component.PlayRelease(obj: true);
		}
	}

	private void OnRightButtonClicked(bool isSelected)
	{
		int num = Mathf.Clamp(currentIndex + 1, 0, m_Options.Count - 1);
		if (currentIndex == num)
		{
			return;
		}
		foreach (IValueChangedCallbacks valueChangedCallbackse in m_ValueChangedCallbackses)
		{
			valueChangedCallbackse.OnValueChanged(this, m_Options[num], num);
		}
	}

	public void OnRightButtonSubmit(bool isSelected)
	{
		OnRightButtonClicked(isSelected);
		CustomEventEmitter component = rightButton.GetComponent<CustomEventEmitter>();
		if (component != null && component.releaseSound)
		{
			component.PlayRelease(obj: true);
		}
	}

	public void SetOptions(List<string> options)
	{
		m_Options.Clear();
		for (int i = 0; i < textRootRectTransform.childCount; i++)
		{
			Transform child = textRootRectTransform.GetChild(i);
			UnityEngine.Object.Destroy(child.gameObject);
		}
		for (int j = 0; j < options.Count; j++)
		{
			string text = options[j];
			m_Options.Add(text);
			Vector3 localScale = templateTextGo.GetComponent<Transform>().localScale;
			GameObject gameObject = UnityEngine.Object.Instantiate(templateTextGo);
			gameObject.SetActive(value: true);
			RectTransform component = gameObject.GetComponent<RectTransform>();
			component.SetParent(textRootRectTransform);
			component.localScale = localScale;
			component.anchoredPosition = new Vector2(textItemWidth * (float)j, 0f);
			Localize component2 = gameObject.GetComponent<Localize>();
			component2.SetTerm("OptionsDropDown/" + text);
			component2.OnLocalize(Force: true);
		}
		textRootRectTransform.sizeDelta = new Vector2(textItemWidth * (float)m_Options.Count, textRootRectTransform.sizeDelta.y);
		if (currentIndex == 0)
		{
			leftButton.TweenToDisabled(currentIndex == 0);
			rightButton.TweenToDisabled(currentIndex >= m_Options.Count - 1);
		}
		else
		{
			currentIndex = 0;
		}
		SetText();
	}

	public void SetValue(string value)
	{
		int num = m_Options.IndexOf(value);
		if (num != currentIndex)
		{
			currentIndex = num;
			SetText();
		}
	}

	public void TweenToValue(string value)
	{
		int num = m_Options.IndexOf(value);
		if (num != currentIndex)
		{
			currentIndex = num;
			TweenToText();
		}
	}

	private void TweenToText()
	{
		if (m_Tweener != null && m_Tweener.active && !m_Tweener.IsComplete())
		{
			m_Tweener.Kill();
			m_Tweener = null;
		}
		m_Tweener = textRootRectTransform.DOAnchorPosX(-1f * maskRectTransform.sizeDelta.x * (float)currentIndex, tweenTime);
	}

	private void SetText()
	{
		textRootRectTransform.anchoredPosition = new Vector2(-1f * maskRectTransform.sizeDelta.x * (float)currentIndex, textRootRectTransform.anchoredPosition.y);
	}
}
