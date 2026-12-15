using Bolt;
using Recreate.Scripts.Network.Managers;
using UdpKit;
using UnityEngine;

namespace Network;

public class NetworkManager : GlobalEventListener
{
	private static UdpEndPoint udpEndPoint;

	private static IProtocolToken token;

	private GameObject m_NetworkInfoManagerGo;

	private GameObject m_GamerInfoManagerGo;

	private GameObject m_NetworkAccountInfoManagerGo;

	public static UdpChannelName serverLogChannelName { get; set; }

	protected virtual void Awake()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public override void BoltStartBegin()
	{
		BoltNetwork.RegisterTokenClass<CharacterToken>();
		BoltNetwork.RegisterTokenClass<LoginToken>();
		BoltNetwork.RegisterTokenClass<DisconnectToken>();
		serverLogChannelName = BoltNetwork.CreateStreamChannel("ServerLog", UdpChannelMode.Reliable, 1);
	}

	public override void SceneLoadLocalBegin(string map)
	{
		base.SceneLoadLocalBegin(map);
		Debug.LogFormat("[NetworkManager] SceneLoadLocalBegin:{0}, time:{1}", map, Time.realtimeSinceStartup);
		AutoCreateSingleton<NetworkHelperManager>.singleton.UnregisterAll();
	}

	public override void SceneLoadLocalDone(string scene)
	{
		Debug.LogFormat("[NetworkManager] SceneLoadLocalDone:{0}, time:{1}", scene, Time.realtimeSinceStartup);
	}

	public override void BoltStartFailed()
	{
		Debug.LogErrorFormat("[NetworkManager] BoltStartFailed");
		if (ServerHelper.IsHeadlessMode())
		{
			Application.Quit();
		}
	}

	public override void ConnectAttempt(UdpEndPoint endpoint, IProtocolToken token)
	{
		Debug.LogFormat("[NetworkManager] ConnectAttempt endpoint:{0}, loginToken:{1}", endpoint, (LoginToken)token);
		base.ConnectAttempt(endpoint, token);
	}

	public override void ConnectRequest(UdpEndPoint endpoint, IProtocolToken token)
	{
		Debug.LogFormat("[NetworkManager] ConnectRequest endpoint:{0}, loginToken:{1}", endpoint, (LoginToken)token);
		base.ConnectRequest(endpoint, token);
	}

	public override void ConnectRefused(UdpEndPoint endpoint, IProtocolToken token)
	{
		Debug.LogFormat("[NetworkManager] ConnectRefused endpoint:{0}, loginToken:{1}", endpoint, (LoginToken)token);
		base.ConnectRefused(endpoint, token);
	}

	public override void ZeusConnected(UdpEndPoint endpoint)
	{
		Debug.LogFormat("[NetworkManager] ZeusConnected endpoint:{0}", endpoint);
		base.ZeusConnected(endpoint);
	}

	public override void ZeusConnectFailed(UdpEndPoint endpoint)
	{
		Debug.LogFormat("[NetworkManager] ZeusConnectFailed endpoint:{0}", endpoint);
		base.ZeusConnectFailed(endpoint);
	}

	public override void ZeusDisconnected(UdpEndPoint endpoint)
	{
		Debug.LogFormat("[NetworkManager] ZeusDisconnected endpoint:{0}", endpoint);
		base.ZeusDisconnected(endpoint);
	}

	protected void CreateNetworkInfoManager()
	{
		m_NetworkInfoManagerGo = new GameObject();
		m_NetworkInfoManagerGo.name = "NetworkInfoManager";
		m_NetworkInfoManagerGo.AddComponent<NetworkInfoManager>();
		Object.DontDestroyOnLoad(m_NetworkInfoManagerGo);
	}

	protected void CreateNetworkAccountInfoManager()
	{
		m_NetworkAccountInfoManagerGo = new GameObject();
		m_NetworkAccountInfoManagerGo.name = "NetworkAccountInfoManager";
		m_NetworkAccountInfoManagerGo.AddComponent<NetworkAccountInfoManager>();
		Object.DontDestroyOnLoad(m_NetworkAccountInfoManagerGo);
	}

	protected void DestroyNetworkInfoManager()
	{
		Object.Destroy(m_NetworkInfoManagerGo);
		m_NetworkInfoManagerGo = null;
	}

	protected void DestroyNetworkAccountInfoManager()
	{
		Object.Destroy(m_NetworkAccountInfoManagerGo);
		m_NetworkAccountInfoManagerGo = null;
	}
}
