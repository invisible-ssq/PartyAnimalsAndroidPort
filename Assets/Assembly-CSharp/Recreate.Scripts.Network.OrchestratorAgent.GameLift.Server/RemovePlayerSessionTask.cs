using Aws.GameLift.Server;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class RemovePlayerSessionTask : AsyncTask<string, bool>
{
	private static RemovePlayerSessionTask m_Singleton;

	public static RemovePlayerSessionTask Singleton => m_Singleton ?? (m_Singleton = new RemovePlayerSessionTask());

	public void Execute(string accountId, string sessionId)
	{
		base.Execute(accountId, sessionId);
	}

	protected override bool DoInBackground(params string[] param)
	{
		string text = param[0];
		string playerSessionId = param[1];
		bool success = GameLiftServerAPI.RemovePlayerSession(playerSessionId).Success;
		if (!success)
		{
			Debug.LogErrorFormat("Remove gamer failed, account id = {0} ", text);
		}
		return success;
	}

	protected override void OnPostExecute(bool success)
	{
	}
}
