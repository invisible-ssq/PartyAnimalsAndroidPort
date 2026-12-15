using System;
using System.Threading;

namespace BestHTTP.PlatformSupport.Threading;

public static class ThreadedRunner
{
	public static void RunShortLiving<T>(Action<T> job, T param)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			job(param);
		});
	}

	public static void RunShortLiving<T1, T2>(Action<T1, T2> job, T1 param1, T2 param2)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			job(param1, param2);
		});
	}

	public static void RunShortLiving<T1, T2, T3>(Action<T1, T2, T3> job, T1 param1, T2 param2, T3 param3)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			job(param1, param2, param3);
		});
	}

	public static void RunShortLiving(Action job)
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			job();
		});
	}

	public static void RunLongLiving(Action job)
	{
		Thread thread = new Thread((ParameterizedThreadStart)delegate
		{
			job();
		});
		thread.Start();
	}
}
