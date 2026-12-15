using System;
using System.Threading;
using Recreate.Scripts.Network.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Utilities;

public abstract class AsyncTask<TParam, TResult>
{
	protected abstract TResult DoInBackground(params TParam[] param);

	protected abstract void OnPostExecute(TResult result);

	public virtual void Execute(params TParam[] param)
	{
		ThreadPool.QueueUserWorkItem(WorkItem, param);
	}

	private void WorkItem(object state)
	{
		try
		{
			TResult val = DoInBackground((TParam[])state);
			if (SingletonMonoBehaviour<MainThreadHandler>.singleton != null)
			{
				SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(PostExecuteAction, val);
			}
			else
			{
				Debug.LogWarning("AsyncTask.WorkItem: MainThreadHandler.singleton is null");
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("[AsyncTask] {0} failed. Derived class should but did not catch the exception, default value will be send as result, may cause undefined behaviour! The exception is {1}", GetType().Name, ex);
			SingletonMonoBehaviour<MainThreadHandler>.singleton.Post(PostExecuteAction, default(TResult));
		}
	}

	private void PostExecuteAction(object result)
	{
		OnPostExecute((TResult)result);
	}
}
