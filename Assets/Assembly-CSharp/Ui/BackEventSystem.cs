using System.Collections.Generic;
using System.Linq;
using Rewired;
using UnityEngine;

namespace Ui;

public class BackEventSystem : MonoBehaviour
{
	private static List<BackEventListener> s_HighPriorityBackEvents = new List<BackEventListener>();

	private static List<BackEventListener> s_BackEvents = new List<BackEventListener>();

	private CustomRewiredInputModule m_InputModule;

	public static void PushEvent(BackEventListener eventListener)
	{
		if (eventListener.priority == BackEventPriority.High)
		{
			s_HighPriorityBackEvents.Add(eventListener);
		}
		s_BackEvents.Add(eventListener);
	}

	public static void RemoveEvent(BackEventListener eventListener)
	{
		if (s_BackEvents.Contains(eventListener))
		{
			s_BackEvents.Remove(eventListener);
		}
		if (s_HighPriorityBackEvents.Contains(eventListener))
		{
			s_HighPriorityBackEvents.Remove(eventListener);
		}
	}

	private static void RemoveDisabledListeners()
	{
		for (int num = s_BackEvents.Count - 1; num >= 0; num--)
		{
			if (s_BackEvents[num] == null)
			{
				s_BackEvents.RemoveAt(num);
			}
		}
		for (int num2 = s_HighPriorityBackEvents.Count - 1; num2 >= 0; num2--)
		{
			if (s_HighPriorityBackEvents[num2] == null)
			{
				s_HighPriorityBackEvents.RemoveAt(num2);
			}
		}
	}

	public static int GetEventCount()
	{
		return s_BackEvents.Count;
	}

	public static BackEventListener GetCurrentListener()
	{
		RemoveDisabledListeners();
		if (s_HighPriorityBackEvents.Count > 0)
		{
			return s_HighPriorityBackEvents.Last();
		}
		if (s_BackEvents.Count > 0)
		{
			return s_BackEvents.Last();
		}
		return null;
	}

	private void Awake()
	{
		s_BackEvents.Clear();
		m_InputModule = GetComponent<CustomRewiredInputModule>();
	}

	public bool Process()
	{
		if (!ReInput.isReady)
		{
			return false;
		}
		if (m_InputModule != null)
		{
			int[] rewiredPlayerIds = m_InputModule.RewiredPlayerIds;
			foreach (int playerId in rewiredPlayerIds)
			{
				Player player = ReInput.players.GetPlayer(playerId);
				if (player != null && player.GetButtonDown(m_InputModule.CancelActionId))
				{
					RemoveDisabledListeners();
					BackEventListener currentListener = GetCurrentListener();
					if (currentListener != null)
					{
						return currentListener.Trigger();
					}
					break;
				}
			}
		}
		return false;
	}

	private void OnDestroy()
	{
		s_BackEvents.Clear();
	}
}
