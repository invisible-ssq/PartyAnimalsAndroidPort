using System;
using System.Collections;
using Ui.JoystickEvents;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class ModalWindowWithTimer : IgnoreUiEvents
{
	public Text text;

	public Text countdownText;

	private float m_Countdown;

	private Func<bool> m_UpdateCancelDelegate;

	private Func<float, float> m_TimerDelegate;

	private bool m_UseDelayDestroy;

	private IEnumerator m_DelayDestroy;

	private bool m_IsCanceled;

	public void SetWindow(string message, float time, Func<bool> updateCancelDelegate, Func<float, float> timerDelegate, bool useDelayDestroy)
	{
		if (text != null)
		{
			text.text = message;
		}
		m_Countdown = time;
		if (countdownText != null)
		{
			countdownText.text = Mathf.Max(0f, Mathf.Floor(m_Countdown)).ToString();
		}
		m_UpdateCancelDelegate = updateCancelDelegate;
		m_TimerDelegate = timerDelegate ?? new Func<float, float>(TimeCountdown);
		m_IsCanceled = false;
		m_UseDelayDestroy = useDelayDestroy;
	}

	private void Cancel()
	{
		m_IsCanceled = true;
		if (m_UseDelayDestroy)
		{
			if (m_DelayDestroy == null)
			{
				m_DelayDestroy = DelayDestroy();
				StartCoroutine(m_DelayDestroy);
			}
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator DelayDestroy()
	{
		yield return new WaitForSeconds(0.2f);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (m_UpdateCancelDelegate != null && m_UpdateCancelDelegate())
		{
			Cancel();
		}
		if (!m_IsCanceled)
		{
			m_Countdown = m_TimerDelegate(m_Countdown);
			if (m_Countdown < 0f)
			{
				m_Countdown = 0f;
				Cancel();
			}
			if (countdownText != null)
			{
				countdownText.text = Mathf.Max(0f, Mathf.Floor(m_Countdown)).ToString();
			}
		}
	}

	private float TimeCountdown(float currentTime)
	{
		return currentTime - Time.deltaTime;
	}
}
