using System;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class TrackGameSessionTask : AsyncTask<string, HeoGameProperty>
{
	private readonly Action<HeoGameProperty> m_Callback;

	private string m_CurrentRoomId;

	public TrackGameSessionTask(Action<HeoGameProperty> callback)
	{
		m_Callback = callback;
	}

	protected override HeoGameProperty DoInBackground(params string[] param)
	{
		m_CurrentRoomId = param[0];
		TrackOne();
		return null;
	}

	private void TrackOne()
	{
		string currentRoomId = m_CurrentRoomId;
		try
		{
			AwsLambdaClient.singleton.DescribeGameSession(currentRoomId, delegate(JObject response)
			{
				if (response == null)
				{
					PostResultToMain(null);
				}
				else if (AwsLambdaResponseErrorChecker.IsWrongRoomError((string)response["code"]))
				{
					PostResultToMain(new HeoGameProperty
					{
						curGamerNum = 0
					});
				}
				else
				{
					HeoGameProperty heoGameProperty = new HeoGameProperty(response, "detail");
					if (heoGameProperty.hadMigrated)
					{
						m_CurrentRoomId = heoGameProperty.migratedRoomId;
						Debug.LogFormat("TrackGameSessionByLambdaTask.TrackOne: tracking id = {0}", m_CurrentRoomId);
						TrackOne();
					}
					else
					{
						heoGameProperty.ping = GameLiftUtility.GetPingByGameSessionId(heoGameProperty.id);
						PostResultToMain(heoGameProperty);
					}
				}
			});
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("TrackGameSessionByLambdaTask.TrackOne: Track game session failed: {0}", ex);
			PostResultToMain(null);
		}
	}

	protected override void OnPostExecute(HeoGameProperty result)
	{
	}

	private void PostResultToMain(HeoGameProperty result)
	{
		SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, result);
	}

	private void CallCallback(object param)
	{
		if (m_Callback == null)
		{
			Debug.LogWarning("TrackGameSessionByLambdaTask.CallCallback: callback is null!");
		}
		else
		{
			m_Callback((HeoGameProperty)param);
		}
	}
}
