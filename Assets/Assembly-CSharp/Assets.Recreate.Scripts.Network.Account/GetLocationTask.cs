using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Recreate.Scripts.Network.Utilities;

namespace Assets.Recreate.Scripts.Network.Account;

internal class GetLocationTask
{
	private JArray m_LocationService;

	private Action<string> m_Callback;

	private bool m_DataReceived = false;

	private bool m_CallbackInvoked = false;

	private string m_Result;

	private int count = 0;

	public GetLocationTask(JArray serviceList, Action<string> callback)
	{
		m_LocationService = serviceList;
		m_Callback = callback;
	}

	public void Start()
	{
		count = 0;
		JObject jObject = new JObject();
		jObject["Operation"] = "Location";
		string postBody = jObject.ToString();
		foreach (JToken item in m_LocationService)
		{
			string uriString = (string)item;
			new BestHttpRequestTask(new Uri(uriString), null, postBody, delegate(string s)
			{
				count++;
				if (s != null && !m_DataReceived)
				{
					m_DataReceived = true;
					JObject jObject2 = (JObject)JsonConvert.DeserializeObject(s);
					m_Result = (string)jObject2["location"];
				}
				HandleResponseData();
			}).Execute();
		}
	}

	private void HandleResponseData()
	{
		if (!m_CallbackInvoked && (m_DataReceived || count == m_LocationService.Count))
		{
			m_CallbackInvoked = true;
			m_Callback?.Invoke(m_Result);
		}
	}
}
