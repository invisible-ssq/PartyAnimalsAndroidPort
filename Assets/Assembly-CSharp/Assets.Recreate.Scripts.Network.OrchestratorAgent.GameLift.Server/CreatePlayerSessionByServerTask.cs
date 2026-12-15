using System;
using Amazon.GameLift.Model;
using Recreate.Scripts.Network.OrchestratorAgent.GameLift;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Assets.Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

internal class CreatePlayerSessionByServerTask
{
	private CreatePlayerSessionRequest m_Request;

	private Action<CreatePlayerSessionResponse> m_Callback;

	private int m_RetryCount = 0;

	private const int m_MaxRetry = 2;

	public CreatePlayerSessionByServerTask(CreatePlayerSessionRequest request, Action<CreatePlayerSessionResponse> callback)
	{
		m_Request = request;
		m_Callback = callback;
	}

	public void Start()
	{
		AwsRestApiHelper.CreatePlayerSession(m_Request, delegate(CreatePlayerSessionResponse response)
		{
			if (response == null)
			{
				Debug.LogErrorFormat("CreatePlayerSessionByServerTask: response is null");
				Retry();
			}
			else
			{
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, response);
			}
		});
	}

	private void Retry()
	{
		m_RetryCount++;
		if (m_RetryCount < 2)
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(Start, 1f);
		}
		else
		{
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(CallCallback, null);
		}
	}

	private void CallCallback(object result)
	{
		m_Callback?.Invoke((result == null) ? null : ((CreatePlayerSessionResponse)result));
	}
}
