using System;
using System.Collections.Generic;

namespace Recreate.Scripts.Network.Account;

public class PlayerBasicDataManager : AutoCreateSingleton<PlayerBasicDataManager>
{
	public interface IPlayerBasicDataUpdatedCallback
	{
		void OnPlayerBasicDataUpdated();
	}

	protected HashSet<IPlayerBasicDataUpdatedCallback> m_PlayerBasicDataUpdatedCallbacks = new HashSet<IPlayerBasicDataUpdatedCallback>();

	public PlayerBasicData data { get; set; }

	public void AddPlayerBasicDataUpdatedCallback(IPlayerBasicDataUpdatedCallback callback)
	{
		m_PlayerBasicDataUpdatedCallbacks.Add(callback);
	}

	public void RemovePlayerBasicDataUpdatedCallback(IPlayerBasicDataUpdatedCallback callback)
	{
		m_PlayerBasicDataUpdatedCallbacks.Remove(callback);
	}

	public void GetData(Action<PlayerBasicData> callback)
	{
	}

	public void SubmitMatchEnd(MatchEndData data, Action<bool> callback)
	{
	}

	public void SubmitMatchEndFromServer(List<MatchEndData> list, Action<bool> callback)
	{
	}

	public void Update(PlayerBasicData data, PlayerBasicData.OperateType type, Action<bool> callback)
	{
	}

	public void UpdateToServer(List<string> playerIds, PlayerBasicData data, PlayerBasicData.OperateType type, Action<bool> callback)
	{
	}
}
