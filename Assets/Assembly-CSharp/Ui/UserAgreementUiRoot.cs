using System;
using System.Collections.Generic;
using SystemConfig;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class UserAgreementUiRoot : WindowUiBase
{
	public interface IUserAgreementDoneCallbacks
	{
		void OnUserAgreementDone(bool isAgree);
	}

	private HashSet<IUserAgreementDoneCallbacks> m_UserAgreementDoneCallbackses = new HashSet<IUserAgreementDoneCallbacks>();

	public RectTransform scrollRectRectTransform;

	public RectTransform contentRectTransform;

	public SpriteButton agreeButton;

	public SpriteButton declineButton;

	private bool m_IsAgreeButtonEnabled = false;

	private float m_PageHeight = 0f;

	public void AddUserAgreementDoneCallback(IUserAgreementDoneCallbacks callbacks)
	{
		m_UserAgreementDoneCallbackses.Add(callbacks);
	}

	public void RemoveUserAgreementDoneCallback(IUserAgreementDoneCallbacks callbacks)
	{
		m_UserAgreementDoneCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = agreeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnAgreementButtonClicked));
		SpriteButton spriteButton2 = declineButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnDeclineButtonClicked));
		contentRectTransform.anchoredPosition = new Vector2(contentRectTransform.anchoredPosition.x, 0f);
		m_PageHeight = scrollRectRectTransform.sizeDelta.y;
	}

	private void Update()
	{
		if (!m_IsAgreeButtonEnabled && contentRectTransform.anchoredPosition.y >= (contentRectTransform.sizeDelta.y - scrollRectRectTransform.sizeDelta.y) * 0.95f)
		{
			m_IsAgreeButtonEnabled = true;
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_UserAgreementDoneCallbackses.Clear();
	}

	private void OnAgreementButtonClicked(bool isSelected)
	{
		if (m_IsAgreeButtonEnabled)
		{
			global::SystemConfig.SystemConfig.SetInt("UserAgreement", "UserAgreement", 1);
			SingletonMonoBehaviour<MenuUiRoot>.singleton.acceptUserAgreement = 1;
			SingletonMonoBehaviour<MenuUiRoot>.singleton.showWindowType = MenuUiRoot.ShowWindowType.SetName;
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
			{
				foreach (IUserAgreementDoneCallbacks userAgreementDoneCallbackse in m_UserAgreementDoneCallbackses)
				{
					userAgreementDoneCallbackse.OnUserAgreementDone(isAgree: true);
				}
				return;
			}
		}
		string scroll_down_to_read_complete_terms_and_conditions_ = ScriptLocalization.Tips.Scroll_down_to_read_complete_terms_and_conditions_;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(scroll_down_to_read_complete_terms_and_conditions_);
		float a = contentRectTransform.sizeDelta.y - scrollRectRectTransform.sizeDelta.y;
		contentRectTransform.anchoredPosition = new Vector2(contentRectTransform.anchoredPosition.x, Mathf.Min(a, contentRectTransform.anchoredPosition.y + m_PageHeight));
	}

	private void OnDeclineButtonClicked(bool isSelected)
	{
		HideUiItemTask hideUiItemTask = default(HideUiItemTask);
		hideUiItemTask.go = base.gameObject;
		hideUiItemTask.completeAction = delegate
		{
			string exit_to_desktop_ = ScriptLocalization.MessageBox.Exit_to_desktop_;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(exit_to_desktop_, delegate(bool isOk)
			{
				if (isOk)
				{
					ExitToDesktop();
				}
				else
				{
					base.gameObject.transform.SetAsLastSibling();
					AutoCreateSingleton<UiRootController>.singleton.ShowUiItem(base.gameObject, null, slideAnimOnly: true);
				}
			});
		};
		hideUiItemTask.needDestroy = false;
		hideUiItemTask.animationType = UiBaseAnimation.UiAnimationType.Slide;
		HideUiItemTask hideUiItemTask2 = hideUiItemTask;
		AutoCreateSingleton<UiRootController>.singleton.HideUiItem(hideUiItemTask2);
	}

	private static void ExitToDesktop()
	{
		global::SystemConfig.SystemConfig.SetInt("UserAgreement", "UserAgreement", -1);
		SingletonMonoBehaviour<MenuUiRoot>.singleton.acceptUserAgreement = -1;
		Application.Quit();
	}
}
