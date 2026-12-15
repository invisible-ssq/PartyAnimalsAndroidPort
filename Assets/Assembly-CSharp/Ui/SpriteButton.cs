using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace Ui;

public class SpriteButton : Selectable, ISubmitHandler, IEventSystemHandler
{
	public enum State
	{
		Normal,
		Hover,
		Pressed,
		Exit
	}

	public interface IStateChangedCallbacks
	{
		void OnStateChanged(State lastState, State currentState);
	}

	private HashSet<IStateChangedCallbacks> m_StateChangedCallbackses = new HashSet<IStateChangedCallbacks>();

	public bool needSound;

	[SerializeField]
	private bool m_IsDisabled = false;

	public float m_AnimationTime = 0.15f;

	public bool m_IsAutoExit = false;

	public bool m_IsKeepSelected = false;

	public bool m_IsSelected = false;

	public bool m_IsSwitchSelected = false;

	public bool m_IsNeedListenInput = true;

	public static Color m_InvalidColor = new Color(0.83137256f, 0.0627451f, 0.0627451f, 25f / 51f);

	public Sprite m_SelectedNormalSprite;

	public Sprite m_SelectedHoverSprite;

	public Sprite m_SelectedPressedSprite;

	public Sprite m_SelectedDisabledSprite;

	public Sprite[] selectedPressedTransitionSprites;

	private Sprite[] m_SelectedPressedTransitionReversedSprites;

	public Color m_SelectedNormalColor = Color.white;

	public Color m_SelectedHoverColor = new Color(40f / 51f, 40f / 51f, 40f / 51f, 1f);

	public Color m_SelectedPressedColor = new Color(20f / 51f, 20f / 51f, 20f / 51f, 1f);

	public Color m_SelectedDisabledColor = new Color(10f / 51f, 10f / 51f, 10f / 51f, 1f);

	public Sprite m_DeselectedNormalSprite;

	public Sprite m_DeselectedHoverSprite;

	public Sprite m_DeselectedPressedSprite;

	public Sprite m_DeselectedDisabledSprite;

	public Sprite[] deselectedPressedTransitionSprites;

	private Sprite[] m_DeselectedPressedTransitionReversedSprites;

	public Color m_DeselectedNormalColor = Color.white;

	public Color m_DeselectedHoverColor = new Color(40f / 51f, 40f / 51f, 40f / 51f, 1f);

	public Color m_DeselectedPressedColor = new Color(20f / 51f, 20f / 51f, 20f / 51f, 1f);

	public Color m_DeselectedDisabledColor = new Color(10f / 51f, 10f / 51f, 10f / 51f, 1f);

	private List<SpriteButton> m_ChildSpriteButton = new List<SpriteButton>();

	public State holdPressedExitState = State.Normal;

	public bool interactableNotRaycastTarget;

	public Action<bool> onButtonClicked;

	public Action<bool> onRightButtonClicked;

	public Action<bool> onRightButtonDown;

	public Action<bool> onRightButtonUp;

	public Action<bool> onButtonEntered;

	public Action<bool> onButtonExited;

	public Action<bool> onButtonSubmit;

	public Action<bool> onButtonDown;

	public Action<bool> onButtonUp;

	public Action<AxisEventData> onMove;

	public Action<bool> onButtonSelected;

	public Action<bool> onButtonSubmitSound;

	public Action<bool> onButtonSelectedSound;

	[SerializeField]
	private Image m_Image;

	[SerializeField]
	private Graphic m_Graphic;

	private Tweener m_ImageSpriteTweener;

	private Tweener m_GraphicColorTweener;

	private Tweener m_TextPosYTweener;

	[SerializeField]
	private List<SpriteButton> m_ChildSpriteButtonList = new List<SpriteButton>();

	private IFindSelectable m_RestrictSelectable;

	private State m_LastState = State.Normal;

	private State m_CurrentState = State.Normal;

	private readonly List<CanvasGroup> m_CanvasGroupCache = new List<CanvasGroup>();

	private bool m_GroupAlphaGreaterThanZero = true;

	public int pointerId { get; set; }

	public bool isDisabled => m_IsDisabled;

	public Sprite[] selectedPressedTransitionReversedSprites
	{
		get
		{
			if (m_SelectedPressedTransitionReversedSprites == null && selectedPressedTransitionSprites != null)
			{
				m_SelectedPressedTransitionReversedSprites = new Sprite[selectedPressedTransitionSprites.Length];
				for (int i = 0; i < selectedPressedTransitionSprites.Length; i++)
				{
					m_SelectedPressedTransitionReversedSprites[selectedPressedTransitionSprites.Length - i - 1] = selectedPressedTransitionSprites[i];
				}
			}
			return m_SelectedPressedTransitionReversedSprites;
		}
	}

	public Sprite[] deselectedPressedTransitionReversedSprites
	{
		get
		{
			if (m_DeselectedPressedTransitionReversedSprites == null && deselectedPressedTransitionSprites != null)
			{
				m_DeselectedPressedTransitionReversedSprites = new Sprite[deselectedPressedTransitionSprites.Length];
				for (int i = 0; i < deselectedPressedTransitionSprites.Length; i++)
				{
					m_DeselectedPressedTransitionReversedSprites[deselectedPressedTransitionSprites.Length - i - 1] = deselectedPressedTransitionSprites[i];
				}
			}
			return m_DeselectedPressedTransitionReversedSprites;
		}
	}

	public Image selfImage
	{
		get
		{
			return m_Image;
		}
		set
		{
			m_Image = value;
		}
	}

	public Graphic graphic
	{
		get
		{
			return m_Graphic;
		}
		set
		{
			if (m_Graphic != value)
			{
				m_Graphic = value;
			}
		}
	}

	public bool isHovering { get; set; }

	public bool isPressing { get; set; }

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
		base.transition = Transition.None;
		if (m_Image == null)
		{
			m_Image = GetComponent<Image>();
			if (m_Image == null)
			{
				m_Image = GetComponent<ProceduralImage>();
			}
		}
		if (m_Graphic == null)
		{
			m_Graphic = GetComponent<Graphic>();
		}
		if (m_IsNeedListenInput)
		{
			EventTriggerListener eventTriggerListener = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener.onClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener.onClick, new Action<PointerEventData>(OnClick));
			EventTriggerListener eventTriggerListener2 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener2.onRightButtonClick = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener2.onRightButtonClick, new Action<PointerEventData>(OnRightButtonClick));
			EventTriggerListener eventTriggerListener3 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener3.onRightDown = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener3.onRightDown, new Action<PointerEventData>(OnRightDown));
			EventTriggerListener eventTriggerListener4 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener4.onRightUp = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener4.onRightUp, new Action<PointerEventData>(OnRightUp));
			EventTriggerListener eventTriggerListener5 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener5.onEnter = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener5.onEnter, new Action<PointerEventData>(OnEnter));
			EventTriggerListener eventTriggerListener6 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener6.onExit = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener6.onExit, new Action<PointerEventData>(OnExit));
			EventTriggerListener eventTriggerListener7 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener7.onDown = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener7.onDown, new Action<PointerEventData>(OnDown));
			EventTriggerListener eventTriggerListener8 = EventTriggerListener.Get(base.gameObject);
			eventTriggerListener8.onUp = (Action<PointerEventData>)Delegate.Combine(eventTriggerListener8.onUp, new Action<PointerEventData>(OnUp));
		}
		else
		{
			base.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
		foreach (SpriteButton childSpriteButton in m_ChildSpriteButtonList)
		{
			AddChildSpriteButton(childSpriteButton);
		}
		m_RestrictSelectable = new RestrictSelectable(this);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_IsDisabled)
		{
			if (GetIsSelected())
			{
				if ((bool)m_Image && m_SelectedDisabledSprite != null)
				{
					m_Image.sprite = m_SelectedDisabledSprite;
				}
				if (graphic != null)
				{
					TweenGraphicColor(m_SelectedDisabledColor);
				}
			}
			else
			{
				if ((bool)m_Image && m_DeselectedDisabledSprite != null)
				{
					m_Image.sprite = m_DeselectedDisabledSprite;
				}
				if (graphic != null)
				{
					TweenGraphicColor(m_DeselectedDisabledColor);
				}
			}
		}
		else if (GetIsSelected())
		{
			if ((bool)m_Image && m_SelectedNormalSprite != null)
			{
				m_Image.sprite = m_SelectedNormalSprite;
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_SelectedNormalColor);
			}
		}
		else
		{
			if ((bool)m_Image && m_DeselectedNormalSprite != null)
			{
				m_Image.sprite = m_DeselectedNormalSprite;
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_DeselectedNormalColor);
			}
		}
	}

	protected override void Start()
	{
		base.Start();
		isHovering = false;
		isPressing = false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		HelperUtil.KillTween(m_ImageSpriteTweener);
		HelperUtil.KillTween(m_GraphicColorTweener);
		HelperUtil.KillTween(m_TextPosYTweener);
	}

	private void OnEnter(PointerEventData eventData)
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null && !SingletonMonoBehaviour<GamepadManager>.singleton.IsControlledByMouse())
		{
			return;
		}
		if (!isPressing)
		{
			pointerId = eventData.pointerId;
		}
		isHovering = true;
		if (isPressing)
		{
			ChangeToPressed(m_AnimationTime);
			switch (holdPressedExitState)
			{
			case State.Normal:
				NormalToPressed(m_AnimationTime);
				break;
			case State.Hover:
				HoverToPressed(m_AnimationTime);
				break;
			default:
				NormalToPressed(m_AnimationTime);
				break;
			}
		}
		else
		{
			ChangeToHover(m_AnimationTime);
			NormalToHover();
		}
		if (onButtonEntered != null)
		{
			onButtonEntered(GetIsSelected());
		}
	}

	private void OnClick(PointerEventData eventData)
	{
		if (m_IsKeepSelected && (!m_IsSelected || m_IsSwitchSelected))
		{
			SetIsSelected(!m_IsSelected);
		}
		if (onButtonClicked != null)
		{
			onButtonClicked(GetIsSelected());
		}
	}

	private void OnRightButtonClick(PointerEventData eventData)
	{
		if (m_IsAutoExit)
		{
			OnExit(eventData);
		}
		else
		{
			ChangeToHover(m_AnimationTime);
		}
		if (onRightButtonClicked != null)
		{
			onRightButtonClicked(GetIsSelected());
		}
	}

	private void OnDown(PointerEventData eventData)
	{
		pointerId = eventData.pointerId;
		isPressing = true;
		ChangeToPressed(m_AnimationTime);
		HoverToPressed(m_AnimationTime);
		if (onButtonDown != null)
		{
			onButtonDown(GetIsSelected());
		}
	}

	private void OnRightDown(PointerEventData eventData)
	{
		pointerId = eventData.pointerId;
		isPressing = true;
		ChangeToPressed(m_AnimationTime);
		HoverToPressed(m_AnimationTime);
		if (onRightButtonDown != null)
		{
			onRightButtonDown(GetIsSelected());
		}
	}

	private void OnUp(PointerEventData eventData)
	{
		pointerId = eventData.pointerId;
		isPressing = false;
		if (m_IsAutoExit)
		{
			OnExit(eventData);
		}
		else if (isHovering)
		{
			ChangeToHover(m_AnimationTime);
			PressedToHover(m_AnimationTime);
		}
		else
		{
			ChangeToNormal(m_AnimationTime);
			PressedToNormal(m_AnimationTime);
		}
		if (onButtonUp != null)
		{
			onButtonUp(GetIsSelected());
		}
	}

	private void OnRightUp(PointerEventData eventData)
	{
		pointerId = eventData.pointerId;
		isPressing = false;
		if (m_IsAutoExit)
		{
			OnExit(eventData);
		}
		else if (isHovering)
		{
			ChangeToHover(m_AnimationTime);
			PressedToHover(m_AnimationTime);
		}
		else
		{
			ChangeToNormal(m_AnimationTime);
			PressedToNormal(m_AnimationTime);
		}
		if (onRightButtonUp != null)
		{
			onRightButtonUp(GetIsSelected());
		}
	}

	private void OnExit(PointerEventData eventData)
	{
		if (!isPressing)
		{
			pointerId = eventData.pointerId;
		}
		isHovering = false;
		if (isDisabled)
		{
			ChangeToDisabled(m_AnimationTime);
		}
		else if (isPressing)
		{
			switch (holdPressedExitState)
			{
			case State.Normal:
				ChangeToNormal(m_AnimationTime);
				break;
			case State.Hover:
				ChangeToHover(m_AnimationTime);
				break;
			default:
				ChangeToNormal(m_AnimationTime);
				break;
			}
		}
		else
		{
			ChangeToNormal(m_AnimationTime);
		}
		if (isPressing)
		{
			switch (holdPressedExitState)
			{
			case State.Normal:
				PressedToExit(m_AnimationTime);
				break;
			case State.Hover:
				PressedToHover(m_AnimationTime);
				break;
			default:
				PressedToExit(m_AnimationTime);
				break;
			}
		}
		else
		{
			HoverToExit(m_AnimationTime);
		}
		if (onButtonExited != null)
		{
			onButtonExited(GetIsSelected());
		}
	}

	public void TweenToDisabled(bool disabled)
	{
		if (disabled)
		{
			ChangeToDisabled(m_AnimationTime);
		}
		else
		{
			ChangeToNormal(m_AnimationTime);
		}
		m_IsDisabled = disabled;
		base.enabled = !m_IsDisabled;
		EventTriggerListener.Get(base.gameObject).enabled = base.enabled;
	}

	public void SetDisabledImmediately(bool disabled)
	{
		if (disabled)
		{
			ChangeToDisabled(0f);
		}
		else
		{
			ChangeToNormal(0f);
		}
		m_IsDisabled = disabled;
		base.enabled = !m_IsDisabled;
		EventTriggerListener.Get(base.gameObject).enabled = base.enabled;
	}

	public void ChangeToPressed(float animationTime)
	{
		if (GetIsSelected())
		{
			if ((bool)m_Image && m_SelectedPressedSprite != null)
			{
				m_Image.sprite = m_SelectedPressedSprite;
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_SelectedPressedColor, animationTime);
			}
		}
		else
		{
			if ((bool)m_Image)
			{
				TweenImageSpriteToPressed(animationTime);
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_DeselectedPressedColor, animationTime);
			}
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			if (!item.m_IsNeedListenInput)
			{
				item.ChangeToPressed(animationTime);
			}
		}
	}

	public void ChangeToDisabled(float animationTime)
	{
		m_IsDisabled = true;
		if (GetIsSelected())
		{
			if ((bool)m_Image && m_SelectedDisabledSprite != null)
			{
				m_Image.sprite = m_SelectedDisabledSprite;
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_SelectedDisabledColor, animationTime);
			}
		}
		else
		{
			if ((bool)m_Image && m_DeselectedDisabledSprite != null)
			{
				m_Image.sprite = m_DeselectedDisabledSprite;
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_DeselectedDisabledColor, animationTime);
			}
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			if (!item.m_IsNeedListenInput)
			{
				item.ChangeToDisabled(animationTime);
			}
		}
	}

	public void ChangeToNormal(float animationTime)
	{
		m_IsDisabled = false;
		if (GetIsSelected())
		{
			if ((bool)m_Image && m_SelectedNormalSprite != null)
			{
				if (m_SelectedPressedSprite != null && m_Image.sprite == m_SelectedPressedSprite)
				{
					TweenImageSpriteToNormal(animationTime);
				}
				else
				{
					HelperUtil.KillTween(m_ImageSpriteTweener);
					m_Image.sprite = m_SelectedNormalSprite;
				}
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_SelectedNormalColor, animationTime);
			}
		}
		else
		{
			if ((bool)m_Image && m_DeselectedNormalSprite != null)
			{
				if (m_DeselectedPressedSprite != null && m_Image.sprite == m_DeselectedPressedSprite)
				{
					TweenImageSpriteToNormal(animationTime);
				}
				else
				{
					HelperUtil.KillTween(m_ImageSpriteTweener);
					m_Image.sprite = m_DeselectedNormalSprite;
				}
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_DeselectedNormalColor, animationTime);
			}
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			if (!item.m_IsNeedListenInput)
			{
				item.ChangeToNormal(animationTime);
			}
		}
	}

	public void ChangeToHover(float animationTime)
	{
		if (GetIsSelected())
		{
			if ((bool)m_Image && m_SelectedHoverSprite != null)
			{
				if (m_SelectedPressedSprite != null && m_Image.sprite == m_SelectedPressedSprite)
				{
					TweenImageSpriteToHover(animationTime);
				}
				else
				{
					HelperUtil.KillTween(m_ImageSpriteTweener);
					m_Image.sprite = m_SelectedHoverSprite;
				}
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_SelectedHoverColor, animationTime);
			}
		}
		else
		{
			if ((bool)m_Image && m_DeselectedHoverSprite != null)
			{
				if (m_DeselectedPressedSprite != null && m_Image.sprite == m_DeselectedPressedSprite)
				{
					TweenImageSpriteToHover(animationTime);
				}
				else
				{
					HelperUtil.KillTween(m_ImageSpriteTweener);
					m_Image.sprite = m_DeselectedHoverSprite;
				}
			}
			if (graphic != null)
			{
				TweenGraphicColor(m_DeselectedHoverColor, animationTime);
			}
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			if (!item.m_IsNeedListenInput)
			{
				item.ChangeToHover(animationTime);
			}
		}
	}

	public void SetIsSelected(bool isSelected)
	{
		if (m_IsKeepSelected)
		{
			m_IsSelected = isSelected;
			foreach (SpriteButton item in m_ChildSpriteButton)
			{
				if (!item.m_IsNeedListenInput)
				{
					item.SetIsSelected(isSelected);
				}
			}
		}
		else
		{
			m_IsSelected = false;
		}
		if (isDisabled)
		{
			ChangeToDisabled(m_AnimationTime);
		}
		else if (isHovering)
		{
			ChangeToHover(m_AnimationTime);
		}
		else
		{
			ChangeToNormal(m_AnimationTime);
		}
	}

	public bool GetIsSelected()
	{
		return m_IsKeepSelected && m_IsSelected;
	}

	public void AddChildSpriteButton(SpriteButton spriteButton)
	{
		if (spriteButton != null && !m_ChildSpriteButton.Contains(spriteButton))
		{
			spriteButton.m_IsNeedListenInput = false;
			spriteButton.m_IsAutoExit = m_IsAutoExit;
			m_ChildSpriteButton.Add(spriteButton);
		}
	}

	public void RemoveChildSpriteButton(SpriteButton spriteButton)
	{
		if (spriteButton != null && m_ChildSpriteButton.Contains(spriteButton))
		{
			m_ChildSpriteButton.Remove(spriteButton);
		}
	}

	private void TweenImageSpriteToPressed(float animationTime)
	{
		if (!(m_Image == null))
		{
			Sprite sprite = null;
			Sprite[] array = null;
			if (GetIsSelected())
			{
				sprite = m_SelectedPressedSprite;
				array = selectedPressedTransitionSprites;
			}
			else
			{
				sprite = m_DeselectedPressedSprite;
				array = deselectedPressedTransitionSprites;
			}
			TweenImageSprite(sprite, array, animationTime);
		}
	}

	private void TweenImageSpriteToHover(float animationTime)
	{
		if (!(m_Image == null))
		{
			Sprite sprite = null;
			Sprite[] array = null;
			if (GetIsSelected())
			{
				sprite = m_SelectedHoverSprite;
				array = selectedPressedTransitionReversedSprites;
			}
			else
			{
				sprite = m_DeselectedHoverSprite;
				array = deselectedPressedTransitionReversedSprites;
			}
			TweenImageSprite(sprite, array, animationTime);
		}
	}

	private void TweenImageSpriteToNormal(float animationTime)
	{
		if (!(m_Image == null))
		{
			Sprite sprite = null;
			Sprite[] array = null;
			if (GetIsSelected())
			{
				sprite = m_SelectedNormalSprite;
				array = selectedPressedTransitionReversedSprites;
			}
			else
			{
				sprite = m_DeselectedNormalSprite;
				array = deselectedPressedTransitionReversedSprites;
			}
			TweenImageSprite(sprite, array, animationTime);
		}
	}

	private void TweenImageSprite(Sprite desSprite, Sprite[] transitionSprites, float animationTime)
	{
		if (desSprite == null)
		{
			return;
		}
		HelperUtil.KillTween(m_ImageSpriteTweener);
		if (animationTime > 0f && transitionSprites != null && transitionSprites.Length != 0)
		{
			int spritesNum = transitionSprites.Length + 1;
			float tweenValue = 0f;
			m_ImageSpriteTweener = DOTween.To(() => tweenValue, delegate(float x)
			{
				tweenValue = x;
				int num = Mathf.FloorToInt(tweenValue);
				if (num >= 1 && num <= transitionSprites.Length)
				{
					m_Image.sprite = transitionSprites[num - 1];
				}
				else if (num == spritesNum)
				{
					m_Image.sprite = desSprite;
				}
			}, spritesNum, animationTime).SetEase(Ease.Linear);
		}
		else
		{
			m_Image.sprite = desSprite;
		}
	}

	private void TweenGraphicColor(Color desColor)
	{
		TweenGraphicColor(desColor, 0f);
	}

	private void TweenGraphicColor(Color desColor, float time)
	{
		if (!(m_Graphic == null))
		{
			HelperUtil.KillTween(m_GraphicColorTweener);
			if (time > 0f)
			{
				m_GraphicColorTweener = m_Graphic.DOColor(desColor, time);
			}
			else
			{
				m_Graphic.color = desColor;
			}
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		if (IsActive() && !isDisabled && UiHelperUtility.IsInteractableRecursively(this))
		{
			if (m_IsKeepSelected && (!m_IsSelected || m_IsSwitchSelected))
			{
				SetIsSelected(!m_IsSelected);
			}
			if (onButtonSubmitSound != null)
			{
				onButtonSubmitSound(GetIsSelected());
			}
			if (onButtonSubmit != null)
			{
				onButtonSubmit(GetIsSelected());
			}
			else if (onButtonClicked != null)
			{
				onButtonClicked(GetIsSelected());
			}
			ChangeToPressed(m_AnimationTime);
			StartCoroutine(OnFinishSubmit());
		}
	}

	public void OnSubmitNoAnimation()
	{
		if (IsActive() && !isDisabled && UiHelperUtility.IsInteractableRecursively(this))
		{
			if (onButtonSubmitSound != null)
			{
				onButtonSubmitSound(GetIsSelected());
			}
			if (onButtonSubmit != null)
			{
				onButtonSubmit(GetIsSelected());
			}
			else if (onButtonClicked != null)
			{
				onButtonClicked(GetIsSelected());
			}
		}
	}

	private IEnumerator OnFinishSubmit()
	{
		float fadeTime = m_AnimationTime;
		float elapsedTime = 0f;
		while (elapsedTime < fadeTime)
		{
			elapsedTime += Time.unscaledDeltaTime;
			yield return null;
		}
		if (EventSystem.current.currentSelectedGameObject == base.gameObject)
		{
			ChangeToHover(m_AnimationTime);
		}
		else if (!m_IsDisabled)
		{
			ChangeToNormal(m_AnimationTime);
		}
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		if (eventData is AxisEventData)
		{
			ChangeToHover(m_AnimationTime);
			NormalToHover();
			if (onButtonSelected != null)
			{
				onButtonSelected(GetIsSelected());
			}
			if (onButtonSelectedSound != null && !(eventData is AutoNavigateAxisEventData { needSelectedSound: false }))
			{
				onButtonSelectedSound(GetIsSelected());
			}
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		base.OnDeselect(eventData);
		if (!isDisabled)
		{
			ChangeToNormal(m_AnimationTime);
		}
		HoverToExit(m_AnimationTime);
		if (onButtonExited != null)
		{
			onButtonExited(GetIsSelected());
		}
	}

	private void NormalToHover()
	{
		m_LastState = State.Normal;
		m_CurrentState = State.Hover;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		BreatheEffect component = GetComponent<BreatheEffect>();
		if (component != null)
		{
			component.StartEffect();
		}
		TransparentEffect component2 = GetComponent<TransparentEffect>();
		if (component2 != null)
		{
			component2.FadeIn(0f);
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.NormalToHover();
		}
	}

	private void HoverToPressed(float animationTime)
	{
		m_LastState = State.Hover;
		m_CurrentState = State.Pressed;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		BreatheEffect component = GetComponent<BreatheEffect>();
		if (component != null)
		{
			component.PauseEffect();
		}
		ResizeEffect component2 = GetComponent<ResizeEffect>();
		if (component2 != null)
		{
			component2.ChangeSize();
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.HoverToPressed(animationTime);
		}
	}

	private void PressedToHover(float animationTime)
	{
		m_LastState = State.Pressed;
		m_CurrentState = State.Hover;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		BreatheEffect component = GetComponent<BreatheEffect>();
		if (component != null)
		{
			component.ContinueEffect();
		}
		ResizeEffect component2 = GetComponent<ResizeEffect>();
		if (component2 != null)
		{
			component2.BackOriSize();
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.PressedToHover(animationTime);
		}
	}

	private void HoverToExit(float animationTime)
	{
		m_LastState = State.Hover;
		m_CurrentState = State.Exit;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		BreatheEffect component = GetComponent<BreatheEffect>();
		if (component != null)
		{
			component.StopEffect(isDirect: false);
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.HoverToExit(animationTime);
		}
	}

	private void NormalToPressed(float animationTime)
	{
		m_LastState = State.Normal;
		m_CurrentState = State.Pressed;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		ResizeEffect component = GetComponent<ResizeEffect>();
		if (component != null)
		{
			component.ChangeSize();
		}
		TransparentEffect component2 = GetComponent<TransparentEffect>();
		if (component2 != null)
		{
			component2.FadeIn(animationTime);
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.NormalToPressed(animationTime);
		}
	}

	private void PressedToExit(float animationTime)
	{
		m_LastState = State.Pressed;
		m_CurrentState = State.Exit;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		ResizeEffect component = GetComponent<ResizeEffect>();
		if (component != null)
		{
			component.BackOriSize();
		}
		TransparentEffect component2 = GetComponent<TransparentEffect>();
		if (component2 != null)
		{
			component2.FadeOut(animationTime);
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.PressedToExit(animationTime);
		}
	}

	private void PressedToNormal(float animationTime)
	{
		m_LastState = State.Pressed;
		m_CurrentState = State.Normal;
		foreach (IStateChangedCallbacks stateChangedCallbackse in m_StateChangedCallbackses)
		{
			stateChangedCallbackse.OnStateChanged(m_LastState, m_CurrentState);
		}
		BreatheEffect component = GetComponent<BreatheEffect>();
		if (component != null)
		{
			component.StopEffect(isDirect: true);
		}
		TransparentEffect component2 = GetComponent<TransparentEffect>();
		if (component2 != null)
		{
			component2.FadeIn(0f);
		}
		foreach (SpriteButton item in m_ChildSpriteButton)
		{
			item.PressedToNormal(animationTime);
		}
	}

	protected override void OnCanvasGroupChanged()
	{
		base.OnCanvasGroupChanged();
		float num = 1f;
		Transform parent = base.transform;
		while (parent != null)
		{
			parent.GetComponents(m_CanvasGroupCache);
			bool flag = false;
			for (int i = 0; i < m_CanvasGroupCache.Count; i++)
			{
				num *= m_CanvasGroupCache[i].alpha;
				if (num <= 0f)
				{
					flag = true;
				}
				if (m_CanvasGroupCache[i].ignoreParentGroups)
				{
					flag = true;
				}
			}
			if (flag)
			{
				break;
			}
			parent = parent.parent;
		}
		m_GroupAlphaGreaterThanZero = num > 0f;
	}

	public override Selectable FindSelectableOnLeft()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnLeft() : base.FindSelectableOnLeft();
	}

	public override Selectable FindSelectableOnRight()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnRight() : base.FindSelectableOnRight();
	}

	public override Selectable FindSelectableOnUp()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnUp() : base.FindSelectableOnUp();
	}

	public override Selectable FindSelectableOnDown()
	{
		return (m_RestrictSelectable != null) ? m_RestrictSelectable.FindSelectableOnDown() : base.FindSelectableOnDown();
	}

	public override bool IsInteractable()
	{
		if (m_Graphic != null && !m_Graphic.raycastTarget && !interactableNotRaycastTarget)
		{
			return false;
		}
		return base.IsInteractable() && m_GroupAlphaGreaterThanZero;
	}

	public override void OnMove(AxisEventData eventData)
	{
		base.OnMove(eventData);
		if (onMove != null)
		{
			onMove(eventData);
		}
	}
}
