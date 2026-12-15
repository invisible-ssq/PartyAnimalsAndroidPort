using System;
using BCrypt.Net;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class CalcPwdHashTask : AsyncTask<string, string>
{
	private static int s_workFactor = 10;

	private Action<string> m_Callback;

	public CalcPwdHashTask(Action<string> callback)
	{
		m_Callback = callback;
	}

	protected override string DoInBackground(params string[] param)
	{
		return BCrypt.Net.BCrypt.HashPassword(param[0], s_workFactor);
	}

	protected override void OnPostExecute(string result)
	{
		if (m_Callback == null)
		{
			Debug.LogErrorFormat("CalcPwdHashTask, callback is null.");
		}
		else
		{
			m_Callback(result);
		}
	}
}
