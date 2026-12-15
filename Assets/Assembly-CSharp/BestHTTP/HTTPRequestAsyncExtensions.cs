using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace BestHTTP;

public static class HTTPRequestAsyncExtensions
{
	public static Task<HTTPResponse> GetHTTPResponseAsync(this HTTPRequest request, CancellationToken token = default(CancellationToken))
	{
		return CreateTask(request, token, delegate(HTTPRequest req, HTTPResponse resp, TaskCompletionSource<HTTPResponse> tcs)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				tcs.TrySetResult(resp);
				break;
			case HTTPRequestStates.Error:
				VerboseLogging(request, "Request Finished with Error! " + ((req.Exception != null) ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
				tcs.TrySetException(req.Exception ?? new Exception("No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				VerboseLogging(request, "Request Aborted!");
				tcs.TrySetCanceled();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				VerboseLogging(request, "Connection Timed Out!");
				tcs.TrySetException(new Exception("Connection Timed Out!"));
				break;
			case HTTPRequestStates.TimedOut:
				VerboseLogging(request, "Processing the request Timed Out!");
				tcs.TrySetException(new Exception("Processing the request Timed Out!"));
				break;
			}
		});
	}

	public static Task<string> GetAsStringAsync(this HTTPRequest request, CancellationToken token = default(CancellationToken))
	{
		return CreateTask(request, token, delegate(HTTPRequest req, HTTPResponse resp, TaskCompletionSource<string> tcs)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					tcs.TrySetResult(resp.DataAsText);
				}
				else
				{
					tcs.TrySetException(new Exception($"Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}"));
				}
				break;
			case HTTPRequestStates.Error:
				VerboseLogging(request, "Request Finished with Error! " + ((req.Exception != null) ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
				tcs.TrySetException(req.Exception ?? new Exception("No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				VerboseLogging(request, "Request Aborted!");
				tcs.TrySetCanceled();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				VerboseLogging(request, "Connection Timed Out!");
				tcs.TrySetException(new Exception("Connection Timed Out!"));
				break;
			case HTTPRequestStates.TimedOut:
				VerboseLogging(request, "Processing the request Timed Out!");
				tcs.TrySetException(new Exception("Processing the request Timed Out!"));
				break;
			}
		});
	}

	public static Task<Texture2D> GetAsTexture2DAsync(this HTTPRequest request, CancellationToken token = default(CancellationToken))
	{
		return CreateTask(request, token, delegate(HTTPRequest req, HTTPResponse resp, TaskCompletionSource<Texture2D> tcs)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					tcs.TrySetResult(resp.DataAsTexture2D);
				}
				else
				{
					tcs.TrySetException(new Exception($"Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}"));
				}
				break;
			case HTTPRequestStates.Error:
				VerboseLogging(request, "Request Finished with Error! " + ((req.Exception != null) ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
				tcs.TrySetException(req.Exception ?? new Exception("No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				VerboseLogging(request, "Request Aborted!");
				tcs.TrySetCanceled();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				VerboseLogging(request, "Connection Timed Out!");
				tcs.TrySetException(new Exception("Connection Timed Out!"));
				break;
			case HTTPRequestStates.TimedOut:
				VerboseLogging(request, "Processing the request Timed Out!");
				tcs.TrySetException(new Exception("Processing the request Timed Out!"));
				break;
			}
		});
	}

	public static Task<byte[]> GetRawDataAsync(this HTTPRequest request, CancellationToken token = default(CancellationToken))
	{
		return CreateTask(request, token, delegate(HTTPRequest req, HTTPResponse resp, TaskCompletionSource<byte[]> tcs)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					tcs.TrySetResult(resp.Data);
				}
				else
				{
					tcs.TrySetException(new Exception($"Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}"));
				}
				break;
			case HTTPRequestStates.Error:
				VerboseLogging(request, "Request Finished with Error! " + ((req.Exception != null) ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
				tcs.TrySetException(req.Exception ?? new Exception("No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				VerboseLogging(request, "Request Aborted!");
				tcs.TrySetCanceled();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				VerboseLogging(request, "Connection Timed Out!");
				tcs.TrySetException(new Exception("Connection Timed Out!"));
				break;
			case HTTPRequestStates.TimedOut:
				VerboseLogging(request, "Processing the request Timed Out!");
				tcs.TrySetException(new Exception("Processing the request Timed Out!"));
				break;
			}
		});
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static Task<T> CreateTask<T>(HTTPRequest request, CancellationToken token, Action<HTTPRequest, HTTPResponse, TaskCompletionSource<T>> callback)
	{
		TaskCompletionSource<T> tcs = new TaskCompletionSource<T>();
		request.Callback = delegate(HTTPRequest req, HTTPResponse resp)
		{
			callback(req, resp, tcs);
		};
		if (token.CanBeCanceled)
		{
			token.Register(delegate(object state)
			{
				(state as HTTPRequest)?.Abort();
			}, request);
		}
		if (request.State == HTTPRequestStates.Initial)
		{
			request.Send();
		}
		return tcs.Task;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public static void VerboseLogging(HTTPRequest request, string str)
	{
		HTTPManager.Logger.Verbose("HTTPRequestAsyncExtensions", "'" + request.CurrentUri.ToString() + "' - " + str);
	}
}
