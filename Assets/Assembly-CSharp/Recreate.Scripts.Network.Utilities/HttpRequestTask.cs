using System;
using System.Collections.Generic;
using System.Net;
using Recreate.Scripts.Utilities;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class HttpRequestTask : AsyncTask<HttpWebRequest, string>
{
	private readonly Action<string> m_Callback;

	private Uri m_Url;

	private Dictionary<string, string> m_Headers;

	private string m_PostBody;

	public HttpRequestTask(Uri url, Dictionary<string, string> headers, string postBody, Action<string> callback)
	{
		m_Url = url;
		m_Headers = headers;
		m_PostBody = postBody;
		m_Callback = callback;
	}

	public HttpRequestTask(Action<string> callback)
	{
		m_Callback = callback;
	}

	protected override string DoInBackground(params HttpWebRequest[] param)
	{
		string text = null;
		HttpWebResponse httpWebResponse;
		try
		{
			HttpWebRequest httpWebRequest = HttpHelpers.ConstructWebRequest(m_Url, (m_PostBody == null) ? "GET" : "POST", m_Headers, m_PostBody);
			httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		}
		catch (WebException ex)
		{
			Debug.LogErrorFormat("HttpRequestTask failed. X-Amz-Target = {0}, status = {1}, exception = {2}", m_Headers.ContainsKey("X-Amz-Target") ? m_Headers["X-Amz-Target"] : "null", ex.Status, ex);
			httpWebResponse = (HttpWebResponse)ex.Response;
		}
		catch (Exception ex2)
		{
			Debug.LogErrorFormat("HttpWebResponse failed. exception is {0}", ex2);
			httpWebResponse = null;
		}
		using (httpWebResponse)
		{
			if (httpWebResponse != null)
			{
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					text = HttpHelpers.ReadResponseBody(httpWebResponse);
					Debug.LogFormat("Http request succeeded, body is {0}", text ?? "null");
				}
				else
				{
					Debug.LogErrorFormat("Http request failed, return code is {0}, body is {1}", httpWebResponse.StatusCode.ToString(), HttpHelpers.ReadResponseBody(httpWebResponse));
				}
			}
		}
		return text;
	}

	protected override void OnPostExecute(string result)
	{
		if (m_Callback == null)
		{
			Debug.LogErrorFormat("No HttpRequestTask Callback is set. Then why start this task?");
		}
		else
		{
			m_Callback(result);
		}
	}
}
