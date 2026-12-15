using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class SwitchOnOff : SbBehaviour
{
	public interface IStateChangedCallbacks
	{
		void OnStateChanged(SwitchOnOff switchOnOff, bool newState);
	}

	private HashSet<IStateChangedCallbacks> m_StateChangedCallbackses = new HashSet<IStateChangedCallbacks>();

	public string switchOnSoundId;

	public string switchOffSoundId;

	public float tweenTime = 0.2f;

	public bool isOn;

	public RectTransform button;

	public Image backgroundImage;

	public Color onColor;

	public Color offColor;

	public Color textOnNormalColor = Color.gray;

	public Color textOnHoverColor = Color.yellow;

	public Color textOffNormalColor = Color.gray;

	public Color textOffHoverColor = Color.yellow;

	public Color textOnDisabledColor = Color.gray;

	public Color backgroundOnDisabledColor = Color.gray;

	public Color textOffDisabledColor = Color.gray;

	public Color backgroundOffDisabledColor = Color.gray;

	public Text textOn;

	public Text textOff;

	public float width = 5f;

	private Sequence m_Sequence;

	private Vector2 m_IsOnAnchor = new Vector2(1f, 0.5f);

	private Vector2 m_IsOffAnchor = new Vector2(0f, 0.5f);

	public void AddStateChangedCallback(IStateChangedCallbacks callbacks)
	{
		m_StateChangedCallbackses.Add(callbacks);
	}

	public void RemoveStateChangedCallback(IStateChangedCallbacks callbacks)
	{
		m_StateChangedCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		SetState();
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_Sequence);
		m_StateChangedCallbackses.Clear();
	}

	public override void SetDisabledImmediately(bool disabled)
	{
		base.SetDisabledImmediately(disabled);
		SetState();
	}

	protected override void OnButtonEnterd(bool isSelected)
	{
		base.OnButtonEnterd(isSelected);
		Color onColor = textOn.color;
		DOTween.To(() => onColor, delegate(Color x)
		{
			Color color2 = x;
			color2.a = textOn.color.a;
			textOn.color = color2;
		}, textOnHoverColor, tweenTime);
		Color offColor = textOff.color;
		DOTween.To(() => offColor, delegate(Color x)
		{
			Color color = x;
			color.a = textOff.color.a;
			textOff.color = color;
		}, textOffHoverColor, tweenTime);
	}

	protected override void OnButtonDown(bool isSelected)
	{
		base.OnButtonDown(isSelected);
		Color onColor = textOn.color;
		DOTween.To(() => onColor, delegate(Color x)
		{
			Color color2 = x;
			color2.a = textOn.color.a;
			textOn.color = color2;
		}, textOnNormalColor, tweenTime);
		Color offColor = textOff.color;
		DOTween.To(() => offColor, delegate(Color x)
		{
			Color color = x;
			color.a = textOff.color.a;
			textOff.color = color;
		}, textOffNormalColor, tweenTime);
	}

	protected override void OnButtonClicked(bool isSelected)
	{
		base.OnButtonClicked(isSelected);
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(this, !isOn);
		}
		string soundId = (isOn ? switchOnSoundId : switchOffSoundId);
		PlaySwitchSound(soundId);
	}

	protected override void OnButtonUp(bool isSelected)
	{
		base.OnButtonUp(isSelected);
		Color onColor = textOn.color;
		DOTween.To(() => onColor, delegate(Color x)
		{
			Color color2 = x;
			color2.a = textOn.color.a;
			textOn.color = color2;
		}, textOnHoverColor, tweenTime);
		Color offColor = textOff.color;
		DOTween.To(() => offColor, delegate(Color x)
		{
			Color color = x;
			color.a = textOff.color.a;
			textOff.color = color;
		}, textOffHoverColor, tweenTime);
	}

	protected override void OnButtonExited(bool isSelected)
	{
		base.OnButtonExited(isSelected);
		Color onColor = textOn.color;
		DOTween.To(() => onColor, delegate(Color x)
		{
			Color color2 = x;
			color2.a = textOn.color.a;
			textOn.color = color2;
		}, textOnNormalColor, tweenTime);
		Color offColor = textOff.color;
		DOTween.To(() => offColor, delegate(Color x)
		{
			Color color = x;
			color.a = textOff.color.a;
			textOff.color = color;
		}, textOffNormalColor, tweenTime);
	}

	private void KillPrevTweener()
	{
		HelperUtil.KillTween(m_Sequence);
	}

	public void TweenToState(bool _isOn)
	{
		if (isOn != _isOn)
		{
			isOn = _isOn;
			KillPrevTweener();
			if (isOn)
			{
				m_Sequence = DOTween.Sequence();
				m_Sequence.Append(button.DOPivotX(1f, tweenTime));
				m_Sequence.Join(button.DOAnchorMin(m_IsOnAnchor, tweenTime));
				m_Sequence.Join(button.DOAnchorMax(m_IsOnAnchor, tweenTime));
				m_Sequence.Join(button.DOAnchorPosX(-1f * width, tweenTime));
				m_Sequence.Join(textOn.DOColor(GetTextOnColor(isOn, GetIsDisabled()), tweenTime));
				m_Sequence.Join(textOff.DOColor(GetTextOffColor(isOn, GetIsDisabled()), tweenTime));
				m_Sequence.Join(backgroundImage.DOColor(onColor, tweenTime));
			}
			else
			{
				m_Sequence = DOTween.Sequence();
				m_Sequence.Append(button.DOPivotX(0f, tweenTime));
				m_Sequence.Join(button.DOAnchorMin(m_IsOffAnchor, tweenTime));
				m_Sequence.Join(button.DOAnchorMax(m_IsOffAnchor, tweenTime));
				m_Sequence.Join(button.DOAnchorPosX(width, tweenTime));
				m_Sequence.Join(textOn.DOColor(GetTextOnColor(isOn, GetIsDisabled()), tweenTime));
				m_Sequence.Join(textOff.DOColor(GetTextOffColor(isOn, GetIsDisabled()), tweenTime));
				m_Sequence.Join(backgroundImage.DOColor(offColor, tweenTime));
			}
		}
	}

	private void SetState()
	{
		textOn.color = GetTextOnColor(isOn, GetIsDisabled());
		textOff.color = GetTextOffColor(isOn, GetIsDisabled());
		if (isOn)
		{
			button.pivot = new Vector2(1f, 0.5f);
			button.anchorMin = new Vector2(1f, 0.5f);
			button.anchorMax = new Vector2(1f, 0.5f);
			button.anchoredPosition = new Vector2(-1f * width, button.anchoredPosition.y);
			if (GetIsDisabled())
			{
				backgroundImage.color = backgroundOnDisabledColor;
			}
			else
			{
				backgroundImage.color = onColor;
			}
		}
		else
		{
			button.pivot = new Vector2(0f, 0.5f);
			button.anchorMin = new Vector2(0f, 0.5f);
			button.anchorMax = new Vector2(0f, 0.5f);
			button.anchoredPosition = new Vector2(width, button.anchoredPosition.y);
			if (GetIsDisabled())
			{
				backgroundImage.color = backgroundOffDisabledColor;
			}
			else
			{
				backgroundImage.color = offColor;
			}
		}
	}

	public void SetState(bool _isOn)
	{
		if (isOn != _isOn)
		{
			isOn = _isOn;
			SetState();
		}
	}

	public void InvokeButtonSubmit(bool isSelected)
	{
		m_SpriteButton.OnSubmit(null);
	}

	private Color GetTextOnColor(bool isOn, bool isDisabled)
	{
		if (isOn)
		{
			if (isDisabled)
			{
				return textOnDisabledColor;
			}
			return textOnNormalColor;
		}
		Color result = textOnNormalColor;
		result.a = 0f;
		return result;
	}

	private Color GetTextOffColor(bool isOn, bool isDisabled)
	{
		if (isOn)
		{
			Color result = textOffNormalColor;
			result.a = 0f;
			return result;
		}
		if (isDisabled)
		{
			return textOffDisabledColor;
		}
		return textOffNormalColor;
	}

	private void PlaySwitchSound(string soundId)
	{
		if (!(soundId == "") && !SingletonMonoBehaviour<StaticGameInfo>.singleton.isServer && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Play2DSoundOneShot(soundId);
		}
	}
}
