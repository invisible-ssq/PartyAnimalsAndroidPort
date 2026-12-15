using System;
using DG.Tweening;
using I2.Loc;
using UnityEngine;

namespace Ui;

public class Options : WindowUiBase, OptionsTabRoot.ITabIndexChangedCallbacks, OptionsControlRoot.IConflictFoundCallbacks
{
	public float contentFadeTime = 0.2f;

	public SpriteButton closeButton;

	public SpriteButton resetButton;

	public SpriteButton applyButton;

	public SpriteButtonDarker applyTextDarker;

	public CanvasGroup canvasGroup;

	public CanvasGroup displayCanvasGroup;

	public CanvasGroup graphicCanvasGroup;

	public CanvasGroup soundCanvasGroup;

	public CanvasGroup controlCanvasGroup;

	public OptionsTabRoot optionsTabRoot;

	public OptionsDisplayRoot optionsDisplayRoot;

	public OptionsGraphicRoot optionsGraphicRoot;

	public OptionsSoundRoot optionsSoundRoot;

	public OptionsControlRoot optionsControlRoot;

	private Tweener m_DisplayTweener;

	private Tweener m_GraphicTweener;

	private Tweener m_SoundTweener;

	private Tweener m_ControlTweener;

	private Action<PauseMenu3D.BackType> m_ClosedAction;

	private bool m_IsChangeApplyed = false;

	protected override void Awake()
	{
		base.Awake();
		displayCanvasGroup.gameObject.SetActive(optionsTabRoot.currentTab == OptionsTabRoot.Tab.Display);
		graphicCanvasGroup.gameObject.SetActive(optionsTabRoot.currentTab == OptionsTabRoot.Tab.Graphic);
		soundCanvasGroup.gameObject.SetActive(optionsTabRoot.currentTab == OptionsTabRoot.Tab.Sound);
		controlCanvasGroup.gameObject.SetActive(optionsTabRoot.currentTab == OptionsTabRoot.Tab.Control);
		displayCanvasGroup.alpha = ((optionsTabRoot.currentTab == OptionsTabRoot.Tab.Display) ? 1 : 0);
		graphicCanvasGroup.alpha = ((optionsTabRoot.currentTab == OptionsTabRoot.Tab.Graphic) ? 1 : 0);
		soundCanvasGroup.alpha = ((optionsTabRoot.currentTab == OptionsTabRoot.Tab.Sound) ? 1 : 0);
		controlCanvasGroup.alpha = ((optionsTabRoot.currentTab == OptionsTabRoot.Tab.Control) ? 1 : 0);
		BackUpInitValue();
	}

	private void Start()
	{
		SpriteButton spriteButton = closeButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnCloseButtonClicked));
		SpriteButton spriteButton2 = resetButton;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnResetButtonClicked));
		SpriteButton spriteButton3 = applyButton;
		spriteButton3.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton3.onButtonClicked, new Action<bool>(OnApplyButtonClicked));
		optionsTabRoot.AddTabIndexChangeCallback(this);
		optionsControlRoot.AddConflictFoundCallbacks(this);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_DisplayTweener);
		HelperUtil.KillTween(m_GraphicTweener);
		HelperUtil.KillTween(m_SoundTweener);
		HelperUtil.KillTween(m_ControlTweener);
		if (optionsTabRoot != null)
		{
			optionsTabRoot.RemoveTabIndexChangeCallback(this);
		}
		if (optionsControlRoot != null)
		{
			optionsControlRoot.RemoveConflictFoundCallbacks(this);
		}
		if (!m_IsChangeApplyed)
		{
			RevertToInitValue();
		}
	}

	private void BackUpInitValue()
	{
		optionsDisplayRoot.BackUpInitValue();
		optionsGraphicRoot.BackUpInitValue();
		optionsSoundRoot.BackUpInitValue();
		optionsControlRoot.BackUpInitValue();
	}

	private void RevertToInitValue()
	{
		optionsDisplayRoot.RevertToInitValue();
		optionsGraphicRoot.RevertToInitValue();
		optionsSoundRoot.RevertToInitValue();
		optionsControlRoot.RevertToInitValue();
	}

	private bool IsOptionValueChanged()
	{
		return optionsDisplayRoot.IsOptionValueChanged() || optionsGraphicRoot.IsOptionValueChanged() || optionsSoundRoot.IsOptionValueChanged() || optionsControlRoot.IsOptionValueChanged();
	}

	private void OnCloseButtonClicked(bool isSelected)
	{
		bool flag = IsOptionValueChanged();
		Debug.LogFormat("[Options] OnCloseButtonClicked isOptionValueChanged: {0}", flag);
		if (flag)
		{
			HideUiItemTask hideUiItemTask = default(HideUiItemTask);
			hideUiItemTask.go = base.gameObject;
			hideUiItemTask.completeAction = delegate
			{
				string discard_unsaved_changes_ = ScriptLocalization.MessageBox.Discard_unsaved_changes_;
				SingletonMonoBehaviour<RootCanvas>.singleton.ShowMessgeBox(discard_unsaved_changes_, delegate(bool isOk)
				{
					if (isOk)
					{
						DestroyOptions();
					}
					else if (base.gameObject != null)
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
		else
		{
			DestroyOptions();
		}
	}

	private void DestroyOptions()
	{
		if (AutoCreateSingleton<UiRootController>.singleton != null)
		{
			canvasGroup.blocksRaycasts = false;
			m_ClosedAction?.Invoke(PauseMenu3D.BackType.Options);
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private void OnApplyButtonClicked(bool isSelected)
	{
		Debug.LogFormat("[Options] OnApplyButtonClicked");
		if (!optionsControlRoot.IsSettingValid())
		{
			string there_are_conflicts_in_the_current_key__please_rec = ScriptLocalization.Tips.There_are_conflicts_in_the_current_key__please_rec;
			SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(there_are_conflicts_in_the_current_key__please_rec);
			return;
		}
		m_IsChangeApplyed = true;
		m_ClosedAction?.Invoke(PauseMenu3D.BackType.Options);
		SaveDestroy();
		string changes_are_saved_successfully = ScriptLocalization.Tips.Changes_are_saved_successfully;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(changes_are_saved_successfully);
	}

	private void OnResetButtonClicked(bool isSelected)
	{
		switch (optionsTabRoot.currentTab)
		{
		case OptionsTabRoot.Tab.Display:
			optionsDisplayRoot.ResetValue();
			break;
		case OptionsTabRoot.Tab.Graphic:
			optionsGraphicRoot.ResetValue();
			break;
		case OptionsTabRoot.Tab.Sound:
			optionsSoundRoot.ResetValue();
			break;
		case OptionsTabRoot.Tab.Control:
			optionsControlRoot.ResetValue();
			break;
		}
		string settings_are_successfully_reset = ScriptLocalization.Tips.Settings_are_successfully_reset;
		SingletonMonoBehaviour<RootCanvas>.singleton.ShowTips(settings_are_successfully_reset);
	}

	private static void DoFade(bool isIn, ref Tweener tweener, CanvasGroup canvasGroup, float tweenTime)
	{
		HelperUtil.KillTween(tweener);
		if (isIn)
		{
			canvasGroup.gameObject.SetActive(value: true);
			tweener = canvasGroup.DOFade(1f, tweenTime).OnComplete(delegate
			{
				OptionsBaseRoot component2 = canvasGroup.GetComponent<OptionsBaseRoot>();
				if (component2 != null)
				{
					component2.OnFadeIn();
				}
			});
			return;
		}
		tweener = canvasGroup.DOFade(0f, tweenTime).OnComplete(delegate
		{
			canvasGroup.gameObject.SetActive(value: false);
		}).OnStart(delegate
		{
			OptionsBaseRoot component = canvasGroup.GetComponent<OptionsBaseRoot>();
			if (component != null)
			{
				component.OnFadeOut();
			}
		});
	}

	public void SetClosedAction(Action<PauseMenu3D.BackType> closedAction)
	{
		m_ClosedAction = closedAction;
	}

	private void SaveDestroy()
	{
		if (AutoCreateSingleton<UiRootController>.singleton != null)
		{
			canvasGroup.blocksRaycasts = false;
			AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		optionsDisplayRoot.SaveValue();
		optionsGraphicRoot.SaveValue();
		optionsSoundRoot.SaveValue();
		optionsControlRoot.SaveValue();
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnApplyButtonClicked(isSelected: false);
	}

	void OptionsTabRoot.ITabIndexChangedCallbacks.OnTabIndexChanged(OptionsTabRoot.Tab oriIndex, OptionsTabRoot.Tab newIndex)
	{
		switch (oriIndex)
		{
		case OptionsTabRoot.Tab.Display:
			DoFade(isIn: false, ref m_DisplayTweener, displayCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Graphic:
			DoFade(isIn: false, ref m_GraphicTweener, graphicCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Sound:
			DoFade(isIn: false, ref m_SoundTweener, soundCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Control:
			DoFade(isIn: false, ref m_ControlTweener, controlCanvasGroup, contentFadeTime);
			break;
		}
		switch (newIndex)
		{
		case OptionsTabRoot.Tab.Display:
			DoFade(isIn: true, ref m_DisplayTweener, displayCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Graphic:
			DoFade(isIn: true, ref m_GraphicTweener, graphicCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Sound:
			DoFade(isIn: true, ref m_SoundTweener, soundCanvasGroup, contentFadeTime);
			break;
		case OptionsTabRoot.Tab.Control:
			DoFade(isIn: true, ref m_ControlTweener, controlCanvasGroup, contentFadeTime);
			break;
		}
	}

	void OptionsControlRoot.IConflictFoundCallbacks.OnConflictFound(bool isConflict)
	{
		if (!(applyTextDarker == null))
		{
			applyTextDarker.SetColor(isConflict);
		}
	}
}
