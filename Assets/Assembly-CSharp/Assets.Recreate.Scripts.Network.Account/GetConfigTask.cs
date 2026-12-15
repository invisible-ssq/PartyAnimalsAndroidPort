using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Recreate.Scripts.Network.Utilities;
using YamlDotNet.Serialization;

namespace Assets.Recreate.Scripts.Network.Account;

internal class GetConfigTask
{
	private List<Uri> m_UriList = new List<Uri>(new Uri[2]
	{
		new Uri("https://d2yzuysczk3n6v.cloudfront.net/config.yaml"),
		new Uri("https://party-animals-config-bucket.s3.cn-north-1.amazonaws.com.cn/config.yaml")
	});

	private Action<string> m_Callback;

	private bool m_DataReceived = false;

	private bool m_CallbackInvoked = false;

	private string m_Result = null;

	private int count = 0;

	public GetConfigTask(Action<string> callback)
	{
		m_Callback = callback;
	}

	public void Start()
	{
		count = 0;
		foreach (Uri uri in m_UriList)
		{
			new BestHttpRequestTask(uri, null, null, delegate(string s)
			{
				count++;
				if (s != null && !m_DataReceived)
				{
					m_DataReceived = true;
					StringReader input = new StringReader(s);
					Deserializer deserializer = new Deserializer();
					object value = deserializer.Deserialize(input);
					StringWriter stringWriter = new StringWriter();
					JsonSerializer jsonSerializer = new JsonSerializer();
					jsonSerializer.Serialize(stringWriter, value);
					m_Result = stringWriter.ToString();
				}
				HandleResponseData();
			}).Execute();
		}
	}

	private void HandleResponseData()
	{
		if (!m_CallbackInvoked && (m_DataReceived || count == m_UriList.Count))
		{
			m_CallbackInvoked = true;
			m_Callback?.Invoke(m_Result);
		}
	}
}
