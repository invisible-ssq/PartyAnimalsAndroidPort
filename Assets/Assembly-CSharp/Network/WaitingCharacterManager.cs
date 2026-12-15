using System.Collections.Generic;
using UnityEngine;

namespace Network;

public class WaitingCharacterManager : SingletonMonoBehaviour<WaitingCharacterManager>
{
	public interface IWaitingCharacterCallbacks
	{
		void OnWaitingCharacterAdded(WaitingCharacter waitingCharacter);

		void OnWaitingCharacterRemoved(WaitingCharacter waitingCharacter);
	}

	private HashSet<IWaitingCharacterCallbacks> m_WaitingCharacterCallbackses = new HashSet<IWaitingCharacterCallbacks>();

	public List<WaitingCharacter> waitingCharacterSelfs = new List<WaitingCharacter>();

	public List<WaitingCharacter> allPlayersList = new List<WaitingCharacter>();

	public void AddWaitingCharacterCallback(IWaitingCharacterCallbacks callbacks)
	{
		m_WaitingCharacterCallbackses.Add(callbacks);
	}

	public void RemoveWaitingCharacterCallback(IWaitingCharacterCallbacks callbacks)
	{
		m_WaitingCharacterCallbackses.Remove(callbacks);
	}

	protected override void Awake()
	{
		base.Awake();
		for (int i = 0; i < SingletonMonoBehaviour<StaticGameInfo>.singleton.allWaitingCharacterReserved.Count; i++)
		{
			WaitingCharacter waitingCharacter = SingletonMonoBehaviour<StaticGameInfo>.singleton.allWaitingCharacterReserved[i];
			AddNewWaitingCharacter(waitingCharacter);
		}
		SingletonMonoBehaviour<StaticGameInfo>.singleton.allWaitingCharacterReserved.Clear();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_WaitingCharacterCallbackses.Clear();
		waitingCharacterSelfs.Clear();
		allPlayersList.Clear();
	}

	public virtual void AddNewWaitingCharacter(WaitingCharacter waitingCharacter)
	{
		Debug.LogFormat("[WaitingCharacterManager] New waiting character added.");
		allPlayersList.Add(waitingCharacter);
		foreach (IWaitingCharacterCallbacks waitingCharacterCallbackse in m_WaitingCharacterCallbackses)
		{
			waitingCharacterCallbackse.OnWaitingCharacterAdded(waitingCharacter);
		}
	}

	public virtual void RemoveWaitingCharacter(WaitingCharacter waitingCharacter)
	{
		Debug.LogFormat("[WaitingCharacterManager] Waiting character removed.");
		allPlayersList.Remove(waitingCharacter);
		foreach (IWaitingCharacterCallbacks waitingCharacterCallbackse in m_WaitingCharacterCallbackses)
		{
			waitingCharacterCallbackse.OnWaitingCharacterRemoved(waitingCharacter);
		}
	}

	public int GetLocalPlayerGamerIndex(int localId)
	{
		foreach (WaitingCharacter waitingCharacterSelf in waitingCharacterSelfs)
		{
			if (waitingCharacterSelf.gamerInfo != null && waitingCharacterSelf.gamerInfo.localId == localId)
			{
				return waitingCharacterSelf.gamerInfo.index;
			}
		}
		return -1;
	}
}
