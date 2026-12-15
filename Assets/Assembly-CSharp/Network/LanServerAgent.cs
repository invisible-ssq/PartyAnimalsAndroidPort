using System;
using Network.OrchestratorAgent;
using Recreate.Scripts.Network.OrchestratorAgent;

namespace Network;

public class LanServerAgent : ServerAgent
{
	public override void OnServerStarted(int port)
	{
		base.heoGameProperty = new HeoGameProperty(isLanMode: true, isRoomMode: true, 12);
	}

	public override void EndServer()
	{
	}

	public override void TryAddGamer(HeoGamer gamer, Action<bool> callback)
	{
		callback(TryAddGamer(gamer));
	}

	public override bool TryAddGamer(HeoGamer gamer)
	{
		base.heoGameProperty.AddGamer(gamer);
		return true;
	}

	public override void RemoveGamer(string accountId, string sessionId)
	{
		base.heoGameProperty.RemoveGamer(accountId, sessionId);
	}

	public override void CreatePlayerSession(string accountId, Action<string> callback, string gameId = null)
	{
		string obj = HelperUtil.GeneratePlayerSessionForLan(accountId);
		callback?.Invoke(obj);
	}

	public override void UpdateGameProperty(HeoGameProperty newGameProperty, Action<bool> callback)
	{
		SingletonMonoBehaviour<NetworkInfoManager>.singleton.heoGameProperty.CloneValue(newGameProperty);
		callback?.Invoke(obj: true);
	}

	public override void StopBackFill()
	{
	}

	public override void UpdateMigratedRoomName(Action<bool> callback)
	{
		callback?.Invoke(obj: true);
	}
}
