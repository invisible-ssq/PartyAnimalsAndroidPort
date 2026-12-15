using System;
using System.Collections.Generic;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class MainThreadHandler : SingletonMonoBehaviour<MainThreadHandler>
{
	private class Task
	{
		public Action<object> action;

		public object param;

		public float delayedSeconds;

		public Task(Action<object> action, object param, float delayedSeconds)
		{
			this.action = action;
			this.param = param;
			this.delayedSeconds = delayedSeconds;
		}
	}

	private readonly List<Task> m_Tasks = new List<Task>();

	private readonly List<Task> m_DueTasks = new List<Task>();

	public void Post(Action<object> action, object param, float delayedSeconds = 0f)
	{
		if (action == null)
		{
			Debug.LogErrorFormat("MainThreadHandler.Post: action is null!");
			return;
		}
		Task item = new Task(action, param, delayedSeconds);
		lock (m_Tasks)
		{
			m_Tasks.Add(item);
		}
	}

	public void Post(Action action, float delayedSeconds = 0f)
	{
		Post(delegate
		{
			action();
		}, null, delayedSeconds);
	}

	private void FixedUpdate()
	{
		m_DueTasks.Clear();
		lock (m_Tasks)
		{
			int num = 0;
			while (num < m_Tasks.Count)
			{
				Task task = m_Tasks[num];
				task.delayedSeconds -= Time.deltaTime;
				if (task.delayedSeconds <= 0f)
				{
					m_DueTasks.Add(task);
					m_Tasks.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
		}
		foreach (Task dueTask in m_DueTasks)
		{
			dueTask.action(dueTask.param);
		}
	}
}
