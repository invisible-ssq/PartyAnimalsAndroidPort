using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;
using BestHTTP;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public class BestHttpRequestForAwsTask
{
	private readonly Action<string> m_Callback;

	private Uri m_Uri;

	private Dictionary<string, string> m_Headers;

	private string m_PostBody;

	private TimeSpan m_Timeout = TimeSpan.Zero;

	private int m_Retries = 0;

	private const int MAX_RETRIES = 3;

	private Timer m_RetryTimer = new Timer();

	public BestHttpRequestForAwsTask(Uri uri, Dictionary<string, string> headers, string postBody, Action<string> callback)
	{
		m_Uri = uri;
		m_Headers = headers;
		m_PostBody = postBody;
		m_Callback = callback;
		m_RetryTimer.AutoReset = false;
		m_RetryTimer.Elapsed += OnTimerEnd;
	}

	public void SetTimeout(TimeSpan ts)
	{
		m_Timeout = ts;
	}

	public void Execute()
	{
		try
		{
			HTTPRequest hTTPRequest;
			if (m_PostBody == null)
			{
				hTTPRequest = new HTTPRequest(m_Uri, HTTPMethods.Get, HandleOneRequest);
			}
			else
			{
				hTTPRequest = new HTTPRequest(m_Uri, HTTPMethods.Post, HandleOneRequest);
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
			Debug.LogFormat("BestHttpRequestForAwsTask: url = {0}", m_Uri);
			if (!string.IsNullOrEmpty(m_PostBody))
			{
				Debug.LogFormat("BestHttpRequestForAwsTask: body = {0}", m_PostBody);
			}
			hTTPRequest.Send();
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("BestHttpRequestForAwsTask.Execute: exception = {0}, {1}", ex.GetType(), ex.Message);
		}
	}

	private void HandleOneRequest(HTTPRequest request, HTTPResponse response)
	{
		try
		{
			bool flag = false;
			if (response != null && !string.IsNullOrEmpty(response.DataAsText) && response.DataAsText.Contains("ThrottlingException") && response.DataAsText.Contains("Rate exceeded"))
			{
				flag = true;
			}
			else if (response != null && string.IsNullOrEmpty(response.DataAsText))
			{
				flag = true;
			}
			else if (response == null)
			{
				flag = true;
			}
			if (flag)
			{
				Debug.LogErrorFormat("BestHttpRequestForAwsTask.HandleOneRequest: need retry, m_Retries = {0}", m_Retries);
				m_Retries++;
				if (m_Retries < 3)
				{
					long num = (long)(Math.Pow(2.0, m_Retries) * 1000.0);
					m_RetryTimer.Interval = num;
					m_RetryTimer.Start();
				}
				else
				{
					OnRequestFinished(request, response);
				}
			}
			else
			{
				OnRequestFinished(request, response);
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("BestHttpRequestForAwsTask.HandleOneRequest: exception = {0}, {1}", ex.GetType(), ex.Message);
		}
	}

	private void OnTimerEnd(object resource, ElapsedEventArgs e)
	{
		Execute();
	}

	private void OnRequestFinished(HTTPRequest request, HTTPResponse response)
	{
		Debug.LogFormat("[BestHttpRequestForAwsTask]: request finished, {0}", m_Uri);
		if (response != null && response.IsSuccess && (response.StatusCode == 200 || response.StatusCode == 304))
		{
			string @string = Encoding.UTF8.GetString(response.Data);
			if (@string.Length > 40000)
			{
				Debug.LogFormat("[BestHttpRequestForAwsTask] success, data length = {0}", @string.Length);
			}
			else
			{
				Debug.LogFormat("[BestHttpRequestForAwsTask] success, data = {0}", @string);
			}
			m_Callback?.Invoke(@string);
			return;
		}
		if (response != null)
		{
			Debug.LogErrorFormat("[BestHttpRequestForAwsTask] failed, code is {0}, data = {1}, message = {2}", response.StatusCode, response.DataAsText ?? "null", response.Message ?? "null");
		}
		else if (m_Callback != null)
		{
			Debug.LogErrorFormat("[BestHttpRequestForAwsTask] failed, received response is null");
		}
		m_Callback?.Invoke(null);
	}
}
