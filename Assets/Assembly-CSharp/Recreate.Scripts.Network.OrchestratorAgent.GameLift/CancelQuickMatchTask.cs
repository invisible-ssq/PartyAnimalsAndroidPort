using System;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class CancelQuickMatchTask : AsyncTask<string, JObject>
{
	private Action<bool> m_Callback;

	public CancelQuickMatchTask(Action<bool> callback)
	{
		m_Callback = callback;
	}

	protected override JObject DoInBackground(params string[] param)
	{
		try
		{
			AwsLambdaClient.singleton.StopMatchmaking(param[0], delegate(JObject response)
			{
				PostResultToMain(response);
			});
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("CancelQuickMatchTask failed. {0}", ex);
			PostResultToMain(null);
		}
		return null;
	}

	protected override void OnPostExecute(JObject result)
	{
	}

	private void PostResultToMain(JObject result)
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, result);
	}

	private void CallCallback(object o)
	{
		JObject jObject = (JObject)o;
		if (jObject == null)
		{
			Debug.LogErrorFormat("CancelQuickMatchTask: result = {0}", jObject);
			m_Callback(obj: false);
		}
		else
		{
			Debug.LogFormat("CancelQuickMatchTask succeed, result = {0}", jObject);
			m_Callback(obj: true);
		}
	}
}
