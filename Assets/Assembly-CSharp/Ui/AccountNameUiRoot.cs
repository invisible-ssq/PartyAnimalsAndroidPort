using System;
using Crosstales.BWF;
using Crosstales.BWF.Model;
using DG.Tweening;
using I2.Loc;
using Network.Account;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class AccountNameUiRoot : WindowUiBase
{
	public enum UiPurposeType
	{
		Unknown,
		Set,
		Change
	}

	public NavigatableInputField inputField;

	public SpriteButton closeButton;

	public SpriteButton clearButton;

	public SpriteButton okButton;

	public CanvasGroup tipRoot;

	public GameObject changeNameTitle;

	public GameObject setNameTitle;

	private UiPurposeType m_UiPurposeType = UiPurposeType.Unknown;

	private Tweener m_TipFadeTweener;

	private bool m_IsTipShow = false;

	private float m_TipShowStartTime;

	private float m_TipShowStayTime = 5f;

	private float m_TipFadeTime = 0.3f;

	private CustomEventEmitter m_CustomEventEmitter;

	public int caretWidth = 5;

	public UiPurposeType uiPurposeType
	{
		get
		{
			return m_UiPurposeType;
		}
		set
		{
			if (m_UiPurposeType != value)
			{
				m_UiPurposeType = value;
				setNameTitle.SetActive(m_UiPurposeType == UiPurposeType.Set);
				changeNameTitle.SetActive(m_UiPurposeType == UiPurposeType.Change);
				closeButton.gameObject.SetActive(m_UiPurposeType == UiPurposeType.Change);
			}
		}
	}

	private void Start()
	{
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton2 = clearButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnClearButtonClicked));
		SpriteButton spriteButton3 = okButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		okButton.TweenToDisabled(disabled: false);
		inputField.caretWidth = caretWidth;
		Text text = inputField.placeholder as Text;
		text.text = AccountManager.singleton.accountInfo.displayName;
		inputField.text = AccountManager.singleton.accountInfo.displayName;
		inputField.ActivateInputField();
		inputField.onValueChanged.AddListener(OnInputFieldValueChanged);
		inputField.AddUpdateSubmitEvent(OnUpdateSubmit);
		tipRoot.alpha = 0f;
		m_CustomEventEmitter = GetComponent<CustomEventEmitter>();
	}

	private void Update()
	{
		if (m_IsTipShow && Time.realtimeSinceStartup - m_TipShowStartTime >= m_TipShowStayTime)
		{
			HelperUtil.KillTween(m_TipFadeTweener);
			m_TipFadeTweener = tipRoot.DOFade(0f, m_TipFadeTime);
			m_IsTipShow = false;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_TipFadeTweener);
	}

	private void DestroySelf()
	{
		if (uiPurposeType == UiPurposeType.Change)
		{
			SingletonMonoBehaviour<RootCanvas>.singleton.CreateAccountInfoRoot(AccountInfoRoot.BackFromSource.NameEditor);
		}
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		DestroySelf();
	}

	private void OnClearButtonClicked(bool isSelected)
	{
		inputField.text = string.Empty;
		inputField.ActivateInputField();
	}

	private void OnOkButtonClicked(bool isSelected)
	{
		string newName = inputField.text;
		if (string.IsNullOrEmpty(newName) || newName.Contains(" ") || newName.Length < 2 || newName.Length > 12)
		{
			if (!m_IsTipShow)
			{
				HelperUtil.KillTween(m_TipFadeTweener);
				m_TipFadeTweener = tipRoot.DOFade(1f, m_TipFadeTime);
				m_TipShowStartTime = Time.realtimeSinceStartup;
				m_IsTipShow = true;
				if (m_CustomEventEmitter != null)
				{
					m_CustomEventEmitter.PlayAccountNameTipPopUp();
				}
			}
			return;
		}
		if (BWFManager.Contains(newName, ManagerMask.BadWord))
		{
			if (SingletonMonoBehaviour<RootCanvas>.singleton != null)
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(ScriptLocalization.Tips.InvalidAccountName);
			}
			return;
		}
		if (uiPurposeType == UiPurposeType.Change)
		{
			DestroySelf();
		}
		if (AccountManager.singleton == null)
		{
			return;
		}
		AccountManager.singleton.ChangeDisplayName(newName, delegate(bool success)
		{
			Debug.Log($"[AccountNameUiRoot] OnOkButtonClicked newName:{newName}, success:{success}");
			if (success)
			{
				if (uiPurposeType == UiPurposeType.Set)
				{
					if (SingletonMonoBehaviour<MenuUiRoot>.singleton != null)
					{
						SingletonMonoBehaviour<MenuUiRoot>.singleton.showWindowType = MenuUiRoot.ShowWindowType.CheckAlreadyInGame;
					}
					DestroySelf();
				}
			}
			else if (SingletonMonoBehaviour<RootCanvas>.singleton != null)
			{
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(ScriptLocalization.LoadingTips.Network_error__please_try_later);
			}
		});
	}

	private void OnInputFieldValueChanged(string text)
	{
		okButton.TweenToDisabled(string.IsNullOrEmpty(text));
	}

	private void OnUpdateSubmit()
	{
		if (!string.IsNullOrEmpty(inputField.text))
		{
			OnOkButtonClicked(isSelected: true);
		}
	}
}
