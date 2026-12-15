using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Amazon;
using UnityEngine;

namespace Recreate.Scripts.Network.OrchestratorAgent.GameLift.Client;

public class GameLiftPingHelper : MonoBehaviour
{
	private static GameLiftPingHelper s_Singleton;

	private const int kPingTimeOut = 500;

	private static readonly Dictionary<RegionEndpoint, string> EndpointToUrl = new Dictionary<RegionEndpoint, string>
	{
		{
			RegionEndpoint.CNNorth1,
			"gamelift.cn-north-1.amazonaws.com.cn"
		},
		{
			RegionEndpoint.USEast1,
			"gamelift.us-east-1.amazonaws.com"
		},
		{
			RegionEndpoint.USEast2,
			"gamelift.us-east-2.amazonaws.com"
		},
		{
			RegionEndpoint.USWest1,
			"gamelift.us-west-1.amazonaws.com"
		},
		{
			RegionEndpoint.USWest2,
			"gamelift.us-west-2.amazonaws.com"
		},
		{
			RegionEndpoint.CACentral1,
			"gamelift.ca-central-1.amazonaws.com"
		},
		{
			RegionEndpoint.APSouth1,
			"gamelift.ap-south-1.amazonaws.com"
		},
		{
			RegionEndpoint.APSoutheast1,
			"gamelift.ap-southeast-1.amazonaws.com"
		},
		{
			RegionEndpoint.APSoutheast2,
			"gamelift.ap-southeast-2.amazonaws.com"
		},
		{
			RegionEndpoint.APNortheast1,
			"gamelift.ap-northeast-1.amazonaws.com"
		},
		{
			RegionEndpoint.APNortheast2,
			"gamelift.ap-northeast-2.amazonaws.com"
		},
		{
			RegionEndpoint.EUCentral1,
			"gamelift.eu-central-1.amazonaws.com"
		},
		{
			RegionEndpoint.EUWest1,
			"gamelift.eu-west-1.amazonaws.com"
		},
		{
			RegionEndpoint.EUWest2,
			"gamelift.eu-west-2.amazonaws.com"
		},
		{
			RegionEndpoint.SAEast1,
			"gamelift.sa-east-1.amazonaws.com"
		}
	};

	private List<KeyValuePair<RegionEndpoint, int>> m_Pings;

	private readonly object m_PingResultLock = new object();

	private Dictionary<RegionEndpoint, int> m_RegionToPing = new Dictionary<RegionEndpoint, int>();

	private int m_PingedCount = 0;

	public static GameLiftPingHelper singleton
	{
		get
		{
			if (s_Singleton == null)
			{
				Debug.LogErrorFormat("GameLiftPingHelper.singleton: init error");
			}
			return s_Singleton;
		}
	}

	public void Awake()
	{
		Debug.LogFormat("GameLiftPingHelper.Awake");
		s_Singleton = this;
		s_Singleton.RefreshPing();
	}

	public void RefreshPing()
	{
		Debug.LogFormat("GameLiftPingHelper.RefreshPing");
		m_PingedCount = 0;
		foreach (KeyValuePair<RegionEndpoint, string> item in EndpointToUrl)
		{
			try
			{
				IPHostEntry hostEntry = Dns.GetHostEntry(item.Value);
				if (hostEntry.AddressList.Length != 0)
				{
					StartCoroutine(PingAction(item.Key, hostEntry.AddressList[0]));
				}
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("GameLiftPingHelper.RefreshPing {0}: error = {1}", item.Value, ex.Message);
			}
		}
	}

	public List<KeyValuePair<RegionEndpoint, int>> GetPings()
	{
		lock (m_PingResultLock)
		{
			if (m_Pings == null)
			{
				return null;
			}
			return new List<KeyValuePair<RegionEndpoint, int>>(m_Pings);
		}
	}

	public int GetPing(RegionEndpoint endpoint)
	{
		lock (m_PingResultLock)
		{
			if (m_RegionToPing != null && m_RegionToPing.ContainsKey(endpoint))
			{
				return m_RegionToPing[endpoint];
			}
			return int.MaxValue;
		}
	}

	private IEnumerator PingAction(RegionEndpoint key, IPAddress address)
	{
		Ping ping = new Ping(address.ToString());
		DateTime startTime = DateTime.Now;
		while (!ping.isDone)
		{
			if (DateTime.Now.Ticks - startTime.Ticks > 20000000)
			{
				ping.DestroyPing();
				Debug.LogFormat("GameLiftPingHelper.PingAction: Address = {0}, overtime!", key);
				m_PingedCount++;
				if (m_PingedCount != EndpointToUrl.Count)
				{
				}
				yield break;
			}
			yield return null;
		}
		Debug.LogFormat("GameLiftPingHelper.PingAction: Address = {0}, ping time = {1}", key, ping.time);
		if (m_RegionToPing.ContainsKey(key))
		{
			m_RegionToPing.Remove(key);
		}
		if (ping.time >= 0)
		{
			m_RegionToPing.Add(key, (ping.time <= 0) ? int.MaxValue : ping.time);
			m_Pings = m_RegionToPing.ToList();
			m_Pings.Sort((KeyValuePair<RegionEndpoint, int> pair1, KeyValuePair<RegionEndpoint, int> pair2) => pair1.Value.CompareTo(pair2.Value));
		}
		m_PingedCount++;
		if (m_PingedCount != EndpointToUrl.Count)
		{
		}
	}
}
