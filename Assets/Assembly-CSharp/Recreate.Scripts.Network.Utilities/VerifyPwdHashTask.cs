using System;
using BCrypt.Net;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class VerifyPwdHashTask : AsyncTask<string, bool>
{
	private Action<bool> m_Callback;

	public VerifyPwdHashTask(Action<bool> callback)
	{
		m_Callback = callback;
	}

	public override void Execute(params string[] param)
	{
		if (param.Length != 2)
		{
			throw new ArgumentException("Must provide 2 parameters, first is pwd, second is pwd hash");
		}
		base.Execute(param);
	}

	protected override bool DoInBackground(params string[] param)
	{
		return BCrypt.Net.BCrypt.Verify(param[0], param[1]);
	}

	protected override void OnPostExecute(bool result)
	{
		if (m_Callback == null)
		{
			Debug.LogErrorFormat("VerifyPwdHashTask, callback is null.");
		}
		else
		{
			m_Callback(result);
		}
	}
}
