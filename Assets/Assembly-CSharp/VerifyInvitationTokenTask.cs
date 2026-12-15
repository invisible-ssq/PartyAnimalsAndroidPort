using System;
using Recreate.Scripts.Utilities;
using UnityEngine;

public class VerifyInvitationTokenTask : AsyncTask<string, bool>
{
	private Action<bool> m_Callback;

	public VerifyInvitationTokenTask(Action<bool> callback)
	{
		m_Callback = callback;
	}

	public override void Execute(params string[] param)
	{
		if (param.Length != 2)
		{
			throw new ArgumentException("Must provide 2 parameters, first is invitee token, second is inviter token");
		}
		base.Execute(param);
	}

	protected override bool DoInBackground(params string[] param)
	{
		bool result = false;
		if (param.Length != 2)
		{
			throw new ArgumentException("Must provide 2 parameters, first is invitee token, second is inviter token");
		}
		if (param[0] != null && param[1] != null)
		{
			result = param[0].Equals(param[1]);
		}
		return result;
	}

	protected override void OnPostExecute(bool result)
	{
		if (m_Callback == null)
		{
			Debug.LogErrorFormat("VerifyInvitationTokenTask, callback is null.");
		}
		else
		{
			m_Callback(result);
		}
	}
}
