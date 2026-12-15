using System;
using Aws.GameLift.Server;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class AcceptPlayerSessionTask : AsyncTask<HeoGamer, bool>
{
	private static AcceptPlayerSessionTask m_Singleton;

	private Action<bool> m_Callback;

	private HeoGamer m_Gamer;

	public static AcceptPlayerSessionTask Singleton => m_Singleton ?? (m_Singleton = new AcceptPlayerSessionTask());

	public void Execute(HeoGamer gamer, Action<bool> callback)
	{
		m_Callback = callback;
		base.Execute(gamer);
	}

	protected override bool DoInBackground(params HeoGamer[] param)
	{
		m_Gamer = param[0];
		return GameLiftServerAPI.AcceptPlayerSession(param[0].sessionId).Success;
	}

	protected override void OnPostExecute(bool success)
	{
		if (success)
		{
			Debug.LogFormat("TryAddGamer succeed, gamer = {0}", m_Gamer);
			ServerAgent.singleton.heoGameProperty.AddGamer(m_Gamer);
			if (!ServerAgent.singleton.heoGameProperty.isRoomMode)
			{
				AutoCreateSingleton<MatchMakingManager>.singleton.OnAccountConnect(m_Gamer.accountId);
			}
		}
		else
		{
			Debug.LogErrorFormat("TryAddGamer failed, gamer = {0} ", m_Gamer);
		}
		m_Callback(success);
	}
}
