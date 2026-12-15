using System;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class DescribeGameSessionTask : AsyncTask<string, HeoGameProperty>
{
	private Action<HeoGameProperty> m_Callback;

	public DescribeGameSessionTask(Action<HeoGameProperty> callback)
	{
		m_Callback = callback;
	}

	protected override HeoGameProperty DoInBackground(params string[] param)
	{
		string gameSessionId = param[0];
		try
		{
			AwsLambdaClient.singleton.DescribeGameSession(gameSessionId, delegate(JObject response)
			{
				if (response == null || AwsLambdaResponseErrorChecker.IsWrongRoomError((string)response["code"]))
				{
					PostResultToMain(null);
				}
				else
				{
					HeoGameProperty result = new HeoGameProperty(response, "detail");
					PostResultToMain(result);
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("Describe game session failed: {0}", ex);
			PostResultToMain(null);
		}
		return null;
	}

	protected override void OnPostExecute(HeoGameProperty result)
	{
	}

	private void PostResultToMain(HeoGameProperty result)
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, result);
	}

	private void CallCallback(object result)
	{
		if (m_Callback == null)
		{
			Debug.LogErrorFormat("callback of DescribeGameSessionByLambdaTask is null!");
		}
		else
		{
			m_Callback((HeoGameProperty)result);
		}
	}
}
