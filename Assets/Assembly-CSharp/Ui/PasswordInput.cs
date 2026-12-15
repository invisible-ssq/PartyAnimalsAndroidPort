using System;
using UnityEngine;

namespace Ui;

public class PasswordInput : UiBase
{
	public RectTransform rootRectTransform;

	public PasswordInputField passwordInputField;

	public SbBehaviour okButtonTemplate;

	public SbBehaviour cancelButtonTemplate;

	public SpriteButton closeButton;

	public UiShakeOnDirection uiShake;

	private Action<string> m_PasswordCallback;

	private Action m_PasswordCancelCallback;

	private Action m_CheckResultCallback;

	private CustomEventEmitter m_CustomEventEmitter;

	public bool destroyWhenClickOk { get; set; }

	protected override UiType selfUiType => UiType.Popup;

	private void Start()
	{
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
		if (okButtonTemplate != null)
		{
			okButtonTemplate.AddButtonClickedAction(OkLogic);
		}
		if (cancelButtonTemplate != null)
		{
			cancelButtonTemplate.AddButtonClickedAction(CancelLogic);
		}
		if (passwordInputField != null)
		{
			PasswordInputField obj = passwordInputField;
			obj.inputFinishCallback = (Action)Delegate.Combine(obj.inputFinishCallback, new Action(InputFinish));
			PasswordInputField obj2 = passwordInputField;
			obj2.inputCancelCallback = (Action)Delegate.Combine(obj2.inputCancelCallback, new Action(InputCancel));
		}
		if (closeButton != null)
		{
			SpriteButton spriteButton = closeButton;
			spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(CancelLogic));
		}
		BackEventListener backEventListener = BackEventListener.Get(base.gameObject);
		backEventListener.onBackButtonDownSelected = (Action<bool>)Delegate.Combine(backEventListener.onBackButtonDownSelected, new Action<bool>(CancelLogic));
	}

	private void Update()
	{
		if (okButtonTemplate != null && passwordInputField != null)
		{
			if (string.IsNullOrEmpty(passwordInputField.text) || passwordInputField.text.Length != 4)
			{
				okButtonTemplate.Disable(disabled: true);
			}
			else
			{
				okButtonTemplate.Disable(disabled: false);
			}
		}
	}

	private void OnGUI()
	{
		Event current = Event.current;
		if (current.type == EventType.KeyDown)
		{
			if (((current.keyCode >= KeyCode.Alpha0 && current.keyCode <= KeyCode.Alpha9) || (current.keyCode >= KeyCode.Keypad0 && current.keyCode <= KeyCode.Keypad9)) && m_CustomEventEmitter != null)
			{
				m_CustomEventEmitter.PlayPasswordInput();
			}
			if (current.keyCode == KeyCode.Backspace && m_CustomEventEmitter != null)
			{
				m_CustomEventEmitter.PlayPasswordBackspace();
			}
		}
	}

	private void OkLogic(bool isSelected)
	{
		InputFinish();
	}

	private void InputFinish()
	{
		if (!string.IsNullOrEmpty(passwordInputField.text) && passwordInputField.text.Length == 4)
		{
			if (m_PasswordCallback != null)
			{
				m_PasswordCallback(passwordInputField.text);
			}
			if (destroyWhenClickOk)
			{
				AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
			}
		}
	}

	private void CancelLogic(bool isSelected)
	{
		InputCancel();
	}

	private void InputCancel()
	{
		if (m_PasswordCancelCallback != null)
		{
			m_PasswordCancelCallback();
		}
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		SingletonMonoBehaviour<StaticGameInfo>.singleton.DestroyEnterRoomTip();
	}

	public void SetCallback(Action<string> callback)
	{
		m_PasswordCallback = callback;
	}

	public void SetCancelCallback(Action callback)
	{
		m_PasswordCancelCallback = callback;
	}

	public void CheckResult(bool isCorrect)
	{
		Debug.LogFormat("[PasswordInput] CheckResult:{0}", isCorrect);
		if (isCorrect)
		{
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
	}

	public void ShakeOnWrongPwd()
	{
		uiShake.Shake();
		if (m_CustomEventEmitter != null)
		{
			m_CustomEventEmitter.PlayWrongPassword();
		}
	}

	public void FillRandomPassword()
	{
		string[] array = new string[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UnityEngine.Random.Range(0, 10).ToString();
		}
		passwordInputField.FillPassword(array);
	}
}
