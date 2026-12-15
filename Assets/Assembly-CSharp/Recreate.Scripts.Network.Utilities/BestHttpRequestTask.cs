using System;
using System.Collections.Generic;
using System.Text;
using BestHTTP;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class BestHttpRequestTask
{
	private readonly Action<string> m_Callback;

	private Uri m_Uri;

	private Dictionary<string, string> m_Headers;

	private string m_PostBody;

	private TimeSpan m_Timeout = TimeSpan.Zero;

	private bool m_PrintError = true;

	private bool m_PrintLog = true;

	public BestHttpRequestTask(Uri uri, Dictionary<string, string> headers, string postBody, Action<string> callback)
	{
		m_Uri = uri;
		m_Headers = headers;
		m_PostBody = postBody;
		m_Callback = callback;
	}

	public BestHttpRequestTask(Uri uri, Dictionary<string, string> headers, string postBody, Action<string> callback, bool printError, bool printLog = true)
	{
		m_Uri = uri;
		m_Headers = headers;
		m_PostBody = postBody;
		m_Callback = callback;
		m_PrintError = printError;
		m_PrintLog = printLog;
	}

	public void SetTimeout(TimeSpan ts)
	{
		m_Timeout = ts;
	}

	public void Execute()
	{
		HTTPRequest hTTPRequest;
		if (m_PostBody == null)
		{
			hTTPRequest = new HTTPRequest(m_Uri, HTTPMethods.Get, OnRequestFinished);
		}
		else
		{
			hTTPRequest = new HTTPRequest(m_Uri, HTTPMethods.Post, OnRequestFinished);
			hTTPRequest.RawData = new UTF8Encoding().GetBytes(m_PostBody);
		}
		if (m_Headers != null)
		{
			foreach (KeyValuePair<string, string> header in m_Headers)
			{
				hTTPRequest.AddHeader(header.Key, header.Value);
			}
		}
		if (m_Headers == null || !m_Headers.ContainsKey("User-Agent"))
		{
			hTTPRequest.AddHeader("User-Agent", "BestHttp 1.14.2");
		}
		hTTPRequest.ConnectTimeout = m_Timeout;
		if (m_PrintLog)
		{
			Debug.LogFormat("BestHttpRequestTask: url = {0}", m_Uri);
			if (!string.IsNullOrEmpty(m_PostBody))
			{
				Debug.LogFormat("BestHttpRequestTask: body = {0}", m_PostBody);
			}
		}
		hTTPRequest.Send();
	}

	private void OnRequestFinished(HTTPRequest request, HTTPResponse response)
	{
		if (m_PrintLog)
		{
			Debug.LogFormat("[BestHttpRequestTask]: request finished, {0}", m_Uri);
		}
		if (response != null && response.IsSuccess && (response.StatusCode == 200 || response.StatusCode == 304))
		{
			string @string = Encoding.UTF8.GetString(response.Data);
			if (m_PrintLog)
			{
				if (@string.Length > 40000)
				{
					Debug.LogFormat("[BestHttpRequestTask] success, data length = {0}", @string.Length);
				}
				else
				{
					Debug.LogFormat("[BestHttpRequestTask] success, data = {0}", @string);
				}
			}
			m_Callback?.Invoke(@string);
		}
		else
		{
			if (response != null && m_PrintError)
			{
				Debug.LogErrorFormat("[BestHttpRequestTask] failed, code is {0}, data = {1}, message = {2}", response.StatusCode, response.DataAsText ?? "null", response.Message ?? "null");
			}
			else if (m_Callback != null && m_PrintError)
			{
				Debug.LogErrorFormat("[BestHttpRequestTask] failed, received response is null");
			}
			m_Callback?.Invoke(null);
		}
	}
}
