using System;
using System.Threading;
using System.Timers;
using Assets.Recreate.Scripts.Network.OrchestratorAgent;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;
using Recreate.Scripts.Network.Utilities;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift;

public class CheckGameSessionPlacementTask : AsyncTask<JObject, CheckGameSessionPlacementResult>
{
	private Action<CheckGameSessionPlacementResult> m_Callback;

	private string m_PlacementId;

	private float m_CheckInterval = 3f;

	private System.Timers.Timer m_OverTimer;

	public CheckGameSessionPlacementTask(string placementId, Action<CheckGameSessionPlacementResult> callback)
	{
		m_PlacementId = placementId;
		m_Callback = callback;
		m_OverTimer = new System.Timers.Timer
		{
			Interval = 30000.0,
			AutoReset = false
		};
		m_OverTimer.Elapsed += OnOvertime;
	}

	protected override CheckGameSessionPlacementResult DoInBackground(params JObject[] param)
	{
		Thread.Sleep(500);
		m_OverTimer.Start();
		CheckOnce();
		return null;
	}

	private void CheckOnce()
	{
		AwsLambdaClient.singleton.DescribeGameSessionPlacement(m_PlacementId, delegate(JObject response)
		{
			if (response == null)
			{
				Debug.LogWarningFormat("CheckGameSessionPlacementTask.DoInBackground: resonse is null");
				InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Error, response));
			}
			else if (response["GameSessionPlacement"] == null)
			{
				Debug.LogWarningFormat("CheckGameSessionPlacementTask.DoInBackground: game session placement is wrong = {0}", response["GameSessionPlacement"]);
				InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Error, response));
			}
			else
			{
				JObject jObject = (JObject)response["GameSessionPlacement"];
				string text = (string)jObject["Status"];
				switch (text)
				{
				case "TIMED_OUT":
					InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Overtime, response));
					break;
				case "PENDING":
					Debug.LogFormat("CheckGameSessionPlacementTask: pending");
					SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CheckOnce, m_CheckInterval);
					break;
				case "FULFILLED":
					InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Success, response));
					break;
				default:
					Debug.LogWarningFormat("CheckGameSessionPlacementTask.DoInBackground: status is wrong = {0}", text);
					InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Error, response));
					break;
				}
			}
		});
	}

	private void OnOvertime(object resource, ElapsedEventArgs e)
	{
		Debug.LogError("CheckGameSessionPlacementTask: OnOvertime");
		m_OverTimer.Stop();
		InvokeCallback(new CheckGameSessionPlacementResult(CheckGameSessionPlacementResult.CheckGameSessionPlacementCode.Overtime, null));
	}

	private void StopGameSessionPlacement(string placementId)
	{
		AwsLambdaClient.singleton.StopGameSessionPlacement(placementId, delegate(JObject response)
		{
			Debug.LogFormat("CheckGameSessionPlacementTask.StopGameSessionPlacement: response = {0}", response);
		});
	}

	protected override void OnPostExecute(CheckGameSessionPlacementResult result)
	{
	}

	private void InvokeCallback(object result)
	{
		m_OverTimer.Stop();
		if (m_Callback == null)
		{
			Debug.Log("CheckGameSessionPlacementTask.CallCallback: callback is null");
		}
		else
		{
			m_Callback((CheckGameSessionPlacementResult)result);
		}
	}
}
