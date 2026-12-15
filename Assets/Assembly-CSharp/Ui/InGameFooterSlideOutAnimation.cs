using System;
using DG.Tweening;
using Rewired;
using UnityEngine;

namespace Ui;

public class InGameFooterSlideOutAnimation : MonoBehaviour, GamepadManager.IControllerChangedCallbacks
{
	public float slideInTime;

	public float slideInPosY;

	public float slideOutTime;

	public float slideOutPosY;

	private ControllerType m_LastControllerType = ControllerType.Keyboard;

	private Tweener m_SlideTweener;

	private bool m_IsInSlideIn;

	public Action onSlideOut;

	public Action onSlideIn;

	public bool isInSlideIn => m_IsInSlideIn;

	private void Awake()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.AddControllerChangedCallbacks(this);
		}
	}

	private void Start()
	{
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			m_LastControllerType = (SingletonMonoBehaviour<GamepadManager>.singleton.IsInJoystick() ? ControllerType.Joystick : ControllerType.Keyboard);
		}
		if (m_LastControllerType == ControllerType.Joystick)
		{
			SlideIn();
		}
	}

	private void Update()
	{
		if (m_LastControllerType == ControllerType.Joystick && AutoCreateSingleton<GamepadIconHintManager>.singleton.GetIconDescs().Count > 0)
		{
			SlideIn();
		}
		else
		{
			SlideOut();
		}
	}

	private void OnDestroy()
	{
		HelperUtil.KillTween(m_SlideTweener);
		if (SingletonMonoBehaviour<GamepadManager>.singleton != null)
		{
			SingletonMonoBehaviour<GamepadManager>.singleton.RemoveControllerChangedCallbacks(this);
		}
	}

	private void SlideIn()
	{
		if (!m_IsInSlideIn)
		{
			m_IsInSlideIn = true;
			onSlideIn?.Invoke();
			HelperUtil.KillTween(m_SlideTweener);
			RectTransform target = base.transform as RectTransform;
			m_SlideTweener = target.DOAnchorPosY(slideInPosY, slideInTime);
		}
	}

	private void SlideOut()
	{
		if (m_IsInSlideIn)
		{
			m_IsInSlideIn = false;
			onSlideOut?.Invoke();
			HelperUtil.KillTween(m_SlideTweener);
			RectTransform target = base.transform as RectTransform;
			m_SlideTweener = target.DOAnchorPosY(slideOutPosY, slideOutTime).SetDelay(0.1f);
		}
	}

	void GamepadManager.IControllerChangedCallbacks.OnControllerChanged(Controller controller)
	{
		m_LastControllerType = ((controller.type == ControllerType.Joystick) ? ControllerType.Joystick : ControllerType.Keyboard);
	}
}
