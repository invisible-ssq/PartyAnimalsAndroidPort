using System;
using System.Threading;
using System.Threading.Tasks;
using LitJson;

namespace BestHTTP;

public static class AsyncExtensions
{
	public static Task<T> GetFromJsonResultAsync<T>(this HTTPRequest request, CancellationToken token = default(CancellationToken))
	{
		return HTTPRequestAsyncExtensions.CreateTask(request, token, delegate(HTTPRequest req, HTTPResponse resp, TaskCompletionSource<T> tcs)
		{
			switch (req.State)
			{
			case HTTPRequestStates.Finished:
				if (resp.IsSuccess)
				{
					tcs.TrySetResult(JsonMapper.ToObject<T>(resp.DataAsText));
				}
				else
				{
					tcs.TrySetException(new Exception($"Request finished Successfully, but the server sent an error. Status Code: {resp.StatusCode}-{resp.Message} Message: {resp.DataAsText}"));
				}
				break;
			case HTTPRequestStates.Error:
				HTTPRequestAsyncExtensions.VerboseLogging(request, "Request Finished with Error! " + ((req.Exception != null) ? (req.Exception.Message + "\n" + req.Exception.StackTrace) : "No Exception"));
				tcs.TrySetException(req.Exception ?? new Exception("No Exception"));
				break;
			case HTTPRequestStates.Aborted:
				HTTPRequestAsyncExtensions.VerboseLogging(request, "Request Aborted!");
				tcs.TrySetCanceled();
				break;
			case HTTPRequestStates.ConnectionTimedOut:
				HTTPRequestAsyncExtensions.VerboseLogging(request, "Connection Timed Out!");
				tcs.TrySetException(new Exception("Connection Timed Out!"));
				break;
			case HTTPRequestStates.TimedOut:
				HTTPRequestAsyncExtensions.VerboseLogging(request, "Processing the request Timed Out!");
				tcs.TrySetException(new Exception("Processing the request Timed Out!"));
				break;
			}
		});
	}
}
