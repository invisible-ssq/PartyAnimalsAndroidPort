using System;
using Rewired;
using UnityEngine;
using UnityEngine.UI;

namespace Ui;

public class BackEventListener : MonoBehaviour
{
	public BackEventPriority priority = BackEventPriority.High;

	public string iconDescription;

	public Action<bool> onBackButtonDownSelected;

	public Action onBackButtonDown;

	public bool onlyResponseFirstPlayer;

	public bool showHint = true;

	public Selectable targetSelectable;

	private bool m_IsStarted;

	public static BackEventListener Get(GameObject go)
	{
		BackEventListener backEventListener = go.GetComponent<BackEventListener>();
		if (backEventListener == null)
		{
			backEventListener = go.AddComponent<BackEventListener>();
		}
		return backEventListener;
	}

	private void OnEnable()
	{
		if (m_IsStarted)
		{
			BackEventSystem.PushEvent(this);
		}
	}

	private void OnDisable()
	{
		if (m_IsStarted)
		{
			BackEventSystem.RemoveEvent(this);
		}
	}

	private void Start()
	{
		m_IsStarted = true;
		BackEventSystem.PushEvent(this);
	}

	public bool Trigger()
	{
		if (onlyResponseFirstPlayer)
		{
			Player firstPlayer = SingletonMonoBehaviour<GamepadManager>.singleton.GetFirstPlayer();
			if (!firstPlayer.GetButtonDown("UICancel"))
			{
				return false;
			}
		}
		if (targetSelectable != null && !targetSelectable.IsInteractable())
		{
			return false;
		}
		if (onBackButtonDownSelected != null)
		{
			onBackButtonDownSelected(obj: true);
		}
		else
		{
			if (onBackButtonDown == null)
			{
				return false;
			}
			onBackButtonDown();
		}
		return true;
	}
}
