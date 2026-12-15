using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using UnityEngine;

namespace Recreate.Scripts.Network.Utilities;

public static class HttpHelpers
{
	public static HttpWebRequest ConstructWebRequest(Uri endpointUri, string httpMethod, IDictionary<string, string> headers, string requestBody)
	{
		ServicePointManager.ServerCertificateValidationCallback = MyRemoteCertificateValidationCallback;
		ServicePointManager.DefaultConnectionLimit = 512;
		GC.Collect();
		HttpWebRequest httpWebRequest = ConstructWebRequest(endpointUri, httpMethod, headers);
		if (!string.IsNullOrEmpty(requestBody))
		{
			byte[] array = new byte[8192];
			using Stream stream = httpWebRequest.GetRequestStream();
			using MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(requestBody));
			int num = 0;
			while ((num = memoryStream.Read(array, 0, array.Length)) > 0)
			{
				stream.Write(array, 0, num);
			}
		}
		return httpWebRequest;
	}

	public static HttpWebRequest ConstructWebRequest(Uri endpointUri, string httpMethod, IDictionary<string, string> headers)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(endpointUri);
		httpWebRequest.Method = httpMethod;
		foreach (string key in headers.Keys)
		{
			if (!key.Equals("host", StringComparison.OrdinalIgnoreCase))
			{
				if (key.Equals("content-length", StringComparison.OrdinalIgnoreCase))
				{
					httpWebRequest.ContentLength = long.Parse(headers[key]);
				}
				else if (key.Equals("content-type", StringComparison.OrdinalIgnoreCase))
				{
					httpWebRequest.ContentType = headers[key];
				}
				else
				{
					httpWebRequest.Headers.Add(key, headers[key]);
				}
			}
		}
		httpWebRequest.KeepAlive = false;
		return httpWebRequest;
	}

	public static void CheckResponse(HttpWebRequest request)
	{
		try
		{
			using HttpWebResponse httpWebResponse = (HttpWebResponse)request.GetResponse();
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				Debug.LogFormat("-- HTTP call succeeded");
				string text = ReadResponseBody(httpWebResponse);
				if (!string.IsNullOrEmpty(text))
				{
					Debug.LogFormat("-- Response body:{0}", text);
				}
			}
			else
			{
				Debug.LogFormat("-- HTTP call failed, status code: {0}", httpWebResponse.StatusCode);
			}
		}
		catch (WebException ex)
		{
			using HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
			if (httpWebResponse2 != null)
			{
				string text2 = ReadResponseBody(httpWebResponse2);
				Debug.LogFormat("-- HTTP call failed with exception '{0}', status code '{1}'", text2, httpWebResponse2.StatusCode);
			}
		}
	}

	public static string ReadResponseBody(HttpWebResponse response)
	{
		if (response == null)
		{
			return null;
		}
		string result = string.Empty;
		using (Stream stream = response.GetResponseStream())
		{
			if (stream == null)
			{
				Debug.LogFormat("Empty response body");
			}
			else
			{
				using StreamReader streamReader = new StreamReader(stream);
				result = streamReader.ReadToEnd();
			}
		}
		return result;
	}

	public static string UrlEncode(string data, bool isPath = false)
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length * 2);
		string text = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.~" + (isPath ? "/:" : "");
		byte[] bytes = Encoding.UTF8.GetBytes(data);
		for (int i = 0; i < bytes.Length; i++)
		{
			char c = (char)bytes[i];
			if (text.IndexOf(c) != -1)
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append("%").Append($"{(int)c:X2}");
			}
		}
		return stringBuilder.ToString();
	}

	public static bool MyRemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		bool result = true;
		if (sslPolicyErrors != 0)
		{
			for (int i = 0; i < chain.ChainStatus.Length; i++)
			{
				if (chain.ChainStatus[i].Status != X509ChainStatusFlags.RevocationStatusUnknown)
				{
					chain.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
					chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
					chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 1, 0);
					chain.ChainPolicy.VerificationFlags = X509VerificationFlags.AllFlags;
					if (!chain.Build((X509Certificate2)certificate))
					{
						result = false;
					}
				}
			}
		}
		return result;
	}
}
