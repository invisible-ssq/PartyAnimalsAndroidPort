using System;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class MessageBox : WindowUiBase
{
	public enum IconSpriteType
	{
		Default,
		Joystick,
		Warning
	}

	private Action<bool> m_ClickAction;

	public float enableClickTime = 0.2f;

	public Text text;

	public SpriteButton messageBoxOk;

	public SpriteButton messageBoxCancel;

	public Image iconImage;

	public Sprite joystickSprite;

	public Sprite warningSprite;

	public Text countingDown;

	public ButtonIconTextCountingTime buttonIconTextCountingTime;

	private bool m_EventDisabled = false;

	private float m_CurrentTime = 0f;

	private IconSpriteType m_IconSpriteType = IconSpriteType.Default;

	public float remainTime { get; set; }

	public bool needAutoCancel { get; set; }

	public IconSpriteType iconSpriteType
	{
		get
		{
			return m_IconSpriteType;
		}
		set
		{
			if (m_IconSpriteType != value)
			{
				m_IconSpriteType = value;
				if (m_IconSpriteType == IconSpriteType.Joystick)
				{
					iconImage.sprite = joystickSprite;
				}
				else if (m_IconSpriteType == IconSpriteType.Warning)
				{
					iconImage.sprite = warningSprite;
				}
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		SpriteButton spriteButton = messageBoxOk;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		SpriteButton spriteButton2 = messageBoxCancel;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton2.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		EnableRaycastTarget(enable: false);
	}

	private void Start()
	{
		if (buttonIconTextCountingTime != null)
		{
			buttonIconTextCountingTime.UpdateState(needAutoCancel);
		}
	}

	private void Update()
	{
		if (m_EventDisabled)
		{
			m_CurrentTime += Time.unscaledDeltaTime;
			if (m_CurrentTime > enableClickTime)
			{
				EnableRaycastTarget(enable: true);
			}
		}
		if (countingDown == null)
		{
			return;
		}
		countingDown.gameObject.SetActive(needAutoCancel);
		if (needAutoCancel)
		{
			countingDown.text = ((int)remainTime).ToString();
			if (remainTime >= 0f)
			{
				remainTime -= Time.deltaTime;
			}
			else
			{
				OnCancelButtonClicked(isSelected: false);
			}
		}
	}

	public virtual void SetText(string textStr)
	{
		if (text != null)
		{
			text.text = textStr;
		}
	}

	public void SetClickAction(Action<bool> action)
	{
		m_ClickAction = action;
	}

	private void OnOkButtonClicked(bool isSelected)
	{
		if (m_ClickAction != null)
		{
			m_ClickAction(obj: true);
		}
		DestroySelf();
	}

	private void OnCancelButtonClicked(bool isSelected)
	{
		if (m_ClickAction != null)
		{
			m_ClickAction(obj: false);
		}
		DestroySelf();
	}

	private void OnBackButtonDown()
	{
		if (m_ClickAction != null)
		{
			m_ClickAction(obj: false);
		}
		DestroySelf();
	}

	public void DestroySelf()
	{
		SpriteButton spriteButton = messageBoxCancel;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		SpriteButton spriteButton2 = messageBoxOk;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton2.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(base.gameObject);
	}

	public void DestroySelfCompleteAction(Action onComplete)
	{
		SpriteButton spriteButton = messageBoxCancel;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton.onButtonClicked, new Action<bool>(OnCancelButtonClicked));
		SpriteButton spriteButton2 = messageBoxOk;
		spriteButton2.onButtonClicked = (Action<bool>)Delegate.Remove(spriteButton2.onButtonClicked, new Action<bool>(OnOkButtonClicked));
		HideUiItemTask hideUiItemTask = new HideUiItemTask(base.gameObject);
		hideUiItemTask.completeAction = onComplete;
		hideUiItemTask.needDestroy = true;
		hideUiItemTask.animationType = UiBaseAnimation.UiAnimationType.All;
		AutoCreateSingleton<UiRootController>.singleton.DestroyUiItem(hideUiItemTask);
	}

	public void EnableRaycastTarget(bool enable)
	{
		Debug.LogFormat("[MessageBox] EnableRaycastTarget enable:{0}", enable);
		Graphic component = messageBoxOk.GetComponent<Graphic>();
		component.raycastTarget = enable;
		component = messageBoxCancel.GetComponent<Graphic>();
		component.raycastTarget = enable;
		m_EventDisabled = !enable;
	}

	protected override void FriendInvitationAcceptHandler()
	{
		OnCancelButtonClicked(isSelected: false);
	}
}
