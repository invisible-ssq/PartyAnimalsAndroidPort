using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Ui;

public class SbBehaviour : MonoBehaviour
{
	protected SpriteButton m_SpriteButton;

	protected virtual void Awake()
	{
		m_SpriteButton = GetComponent<SpriteButton>();
		AddButtonClickedAction(OnButtonClicked);
		AddRightButtonClickedAction(OnRightButtonClicked);
		AddRightButtonDownAction(OnRightButtonDown);
		AddRightButtonUpAction(OnRightButtonUp);
		AddButtonEnteredAction(OnButtonEnterd);
		AddButtonExitedAction(OnButtonExited);
		AddButtonDownAction(OnButtonDown);
		AddButtonUpAction(OnButtonUp);
	}

	protected virtual void Start()
	{
	}

	public virtual void Disable(bool disabled)
	{
		m_SpriteButton.TweenToDisabled(disabled);
	}

	public virtual void SetDisabledImmediately(bool disabled)
	{
		m_SpriteButton.SetDisabledImmediately(disabled);
	}

	public void ClearButtonClickedAction()
	{
		m_SpriteButton.onButtonClicked = null;
	}

	public void AddButtonClickedAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onButtonClicked, action);
	}

	public void AddRightButtonClickedAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onRightButtonClicked = (Action<bool>)Delegate.Combine(spriteButton.onRightButtonClicked, action);
	}

	public void AddRightButtonDownAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onRightButtonDown = (Action<bool>)Delegate.Combine(spriteButton.onRightButtonDown, action);
	}

	public void AddRightButtonUpAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onRightButtonUp = (Action<bool>)Delegate.Combine(spriteButton.onRightButtonUp, action);
	}

	public void AddButtonSubmittedAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonSubmit = (Action<bool>)Delegate.Combine(spriteButton.onButtonSubmit, action);
	}

	public void AddOnMoveAction(Action<AxisEventData> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onMove = (Action<AxisEventData>)Delegate.Combine(spriteButton.onMove, action);
	}

	public void AddButtonEnteredAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonEntered = (Action<bool>)Delegate.Combine(spriteButton.onButtonEntered, action);
		SpriteButton spriteButton2 = m_SpriteButton;
		spriteButton2.onButtonSelected = (Action<bool>)Delegate.Combine(spriteButton2.onButtonSelected, action);
	}

	public void AddButtonExitedAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonExited = (Action<bool>)Delegate.Combine(spriteButton.onButtonExited, action);
	}

	public void AddButtonDownAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonDown = (Action<bool>)Delegate.Combine(spriteButton.onButtonDown, action);
	}

	public void AddButtonUpAction(Action<bool> action)
	{
		SpriteButton spriteButton = m_SpriteButton;
		spriteButton.onButtonUp = (Action<bool>)Delegate.Combine(spriteButton.onButtonUp, action);
	}

	public bool GetIsDisabled()
	{
		return m_SpriteButton.isDisabled;
	}

	protected virtual void OnButtonClicked(bool isSelected)
	{
	}

	protected virtual void OnRightButtonClicked(bool isSelected)
	{
	}

	protected virtual void OnRightButtonDown(bool isSelected)
	{
	}

	protected virtual void OnRightButtonUp(bool isSelected)
	{
	}

	protected virtual void OnButtonEnterd(bool isSelected)
	{
	}

	protected virtual void OnButtonExited(bool isSelected)
	{
	}

	protected virtual void OnButtonDown(bool isSelected)
	{
	}

	protected virtual void OnButtonUp(bool isSelected)
	{
	}

	public virtual void SetSelected(bool selected)
	{
		m_SpriteButton.SetIsSelected(selected);
	}

	public bool GetSelected()
	{
		return m_SpriteButton.GetIsSelected();
	}

	public void RevertClickAction()
	{
		ClearButtonClickedAction();
		AddButtonClickedAction(OnButtonClicked);
		AddRightButtonClickedAction(OnRightButtonClicked);
	}
}
