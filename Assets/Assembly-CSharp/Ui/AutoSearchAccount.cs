using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AutoSearchAccount : MonoBehaviour
{
	private const float kMaxTimeToClearKeyword = 0.1f;

	private const float kMaxTimeToSearch = 1f;

	private InputField m_InputField;

	private float m_LastKeywordChangedTime;

	private string m_LastKeyword = string.Empty;

	public SpriteButton clearTextButton;

	public FriendsScrollView friendsScrollView;

	private void Start()
	{
		m_InputField = GetComponent<InputField>();
		m_InputField.caretWidth = 18;
		SpriteButton spriteButton = clearTextButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnClearButtonClicked));
	}

	private void Update()
	{
		if (m_LastKeyword != m_InputField.text)
		{
			m_LastKeyword = m_InputField.text;
			m_LastKeywordChangedTime = (string.IsNullOrEmpty(m_LastKeyword) ? 0.1f : 1f);
		}
		if (m_LastKeywordChangedTime > 0f)
		{
			m_LastKeywordChangedTime -= Time.unscaledDeltaTime;
			if (m_LastKeywordChangedTime <= 0f)
			{
				friendsScrollView.searchFilterText = m_LastKeyword;
			}
		}
	}

	private void OnClearButtonClicked(bool isSelected)
	{
		m_InputField.text = string.Empty;
	}

	private void FadeAnimation(CanvasGroup canvasGroup, float targetAlpha)
	{
		Sequence s = DOTween.Sequence();
		s.Append(DOTween.To(() => canvasGroup.alpha, delegate(float x)
		{
			canvasGroup.alpha = x;
		}, targetAlpha, 0.25f));
	}
}
