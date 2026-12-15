using System;
using System.Collections.Generic;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Account;

public class AchievementManager : AutoCreateSingleton<AchievementManager>
{
	public interface IAchievementEarnedCallback
	{
		void OnAchievementEarned(Achievement achievement);
	}

	public interface IAchievementRefreshedCallback
	{
		void OnAchievementRefreshed();
	}

	private List<Achievement> m_List = new List<Achievement>();

	private Dictionary<string, Achievement> m_Map = new Dictionary<string, Achievement>();

	protected HashSet<IAchievementEarnedCallback> m_AchievementEarnedCallbacks = new HashSet<IAchievementEarnedCallback>();

	protected HashSet<IAchievementRefreshedCallback> m_AchievementRefreshedCallbacks = new HashSet<IAchievementRefreshedCallback>();

	public List<Achievement> list => m_List;

	public void AddAchievementEarnedCallback(IAchievementEarnedCallback callback)
	{
		m_AchievementEarnedCallbacks.Add(callback);
	}

	public void RemoveAchievementEarnedCallback(IAchievementEarnedCallback callback)
	{
		m_AchievementEarnedCallbacks.Remove(callback);
	}

	public void AddAchievementRefreshedCallback(IAchievementRefreshedCallback callback)
	{
		m_AchievementRefreshedCallbacks.Add(callback);
	}

	public void RemoveAchievementRefreshedCallback(IAchievementRefreshedCallback callback)
	{
		m_AchievementRefreshedCallbacks.Remove(callback);
	}

	public void Refresh(Action<bool> callback)
	{
	}

	public void AwardAchievement(string name, Action<AwardAchievementResult> callback)
	{
		if (!ContainAchievement(name))
		{
			callback?.Invoke(new AwardAchievementResult
			{
				code = AwardAchievementResult.ResultCode.Invalid
			});
		}
		else if (IsAchievedAchievement(name))
		{
			callback?.Invoke(new AwardAchievementResult
			{
				code = AwardAchievementResult.ResultCode.AlreadyHas
			});
		}
	}

	public void RemoveAchievement(string name, Action<RemoveAchievementResult> callback)
	{
		if (!ContainAchievement(name))
		{
			callback?.Invoke(new RemoveAchievementResult
			{
				code = RemoveAchievementResult.ResultCode.Invalid
			});
		}
		else if (!IsAchievedAchievement(name))
		{
			callback?.Invoke(new RemoveAchievementResult
			{
				code = RemoveAchievementResult.ResultCode.AlreadyRemoved
			});
		}
	}

	public void RemoveAllAchievement()
	{
		foreach (Achievement item in m_List)
		{
			if (item.achieved)
			{
				RemoveAchievement(item.name, delegate(RemoveAchievementResult result)
				{
					Debug.LogErrorFormat("Debug.RemoveAllAchievement: {0}", result.code);
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(RemoveAllAchievement);
				});
				return;
			}
		}
		Refresh(null);
	}

	public bool IsAchievedAchievement(string name)
	{
		if (m_Map[name] != null)
		{
			return m_Map[name].achieved;
		}
		return false;
	}

	public bool ContainAchievement(string name)
	{
		return m_Map.ContainsKey(name);
	}

	private void CallRefreshedCallbacks()
	{
		foreach (IAchievementRefreshedCallback achievementRefreshedCallback in m_AchievementRefreshedCallbacks)
		{
			achievementRefreshedCallback.OnAchievementRefreshed();
		}
	}
}
