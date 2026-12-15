using System;
using System.Diagnostics;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Server;

public class GetAwsCredentialTask : AsyncTask<int, string>
{
	private static string s_Script = "GetTmpCredential.bash";

	private readonly Action<string> m_Callback;

	public GetAwsCredentialTask(Action<string> callback)
	{
		m_Callback = callback;
	}

	protected override string DoInBackground(params int[] param)
	{
		int num = param[0];
		Process process = new Process
		{
			StartInfo = 
			{
				UseShellExecute = false,
				RedirectStandardOutput = true,
				FileName = s_Script,
				Arguments = num.ToString()
			}
		};
		process.Start();
		string result = process.StandardOutput.ReadToEnd();
		process.WaitForExit();
		return result;
	}

	protected override void OnPostExecute(string result)
	{
		if (m_Callback != null)
		{
			m_Callback(result);
			return;
		}
		UnityEngine.Debug.LogErrorFormat("[GetAwsCredentialTask](OnPostExecute) callback is null, result = {0}", result);
	}
}
