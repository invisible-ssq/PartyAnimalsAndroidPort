using System;
using Bolt;
using Network;
using UnityEngine;

namespace Replay;

public class ReplayManagerNetworkEntity : EntityEventListener<IRelayManagerState>, IEventHandler<ServerEventId>
{
	private enum EventType
	{
		Request,
		Cancel,
		Faster,
		Slower
	}

	private bool m_IsStarted;

	private bool m_IsAttached;

	private ReplayManager m_ReplayManager;

	private static ReplayManagerNetworkEntity s_ManagerEntity;

	private GUIStyle m_FontStyle;

	private GUIStyle m_RectStyle;

	private string m_RequestServerReplayAccountId;

	private string m_LookAtAccountId;

	private int m_LookAtLocalId;

	public bool isServerReplaying => this != null && base.entity.isAttached && base.state.ServerIsReplaying;

	public float networkReplaySpeed => (this != null && base.entity.isAttached) ? base.state.ReplaySpeed : 0f;

	public bool isServerReplayingOrLocalReplaying => isServerReplaying || (m_ReplayManager != null && m_ReplayManager.isReplaying);

	public string requestServerReplayAccountId
	{
		get
		{
			return m_RequestServerReplayAccountId;
		}
		set
		{
			if (m_RequestServerReplayAccountId != value)
			{
				m_RequestServerReplayAccountId = value;
				Debug.LogFormat("[ReplayManagerNetworkEntity] new requestServerReplayAccountId:{0}", m_RequestServerReplayAccountId);
			}
		}
	}

	public string lookAtAccountId
	{
		get
		{
			return m_LookAtAccountId;
		}
		set
		{
			if (m_LookAtAccountId != value)
			{
				m_LookAtAccountId = value;
				Debug.LogFormat("[ReplayManagerNetworkEntity] new lookAtAccountId:{0}", m_LookAtAccountId);
			}
		}
	}

	public int lookAtLocalId
	{
		get
		{
			return m_LookAtLocalId;
		}
		set
		{
			if (m_LookAtLocalId != value)
			{
				m_LookAtLocalId = value;
				Debug.LogFormat("[ReplayManagerNetworkEntity] new lookAtLocalId:{0}", m_LookAtLocalId);
			}
		}
	}

	private void Awake()
	{
		if (s_ManagerEntity != null)
		{
			UnityEngine.Object.Destroy(s_ManagerEntity);
		}
		s_ManagerEntity = this;
	}

	private void Start()
	{
		m_IsStarted = true;
		if (BoltNetwork.isServer)
		{
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RequestServerReplay, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ServerReplayFaster, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.ServerReplaySlower, this);
			AutoCreateSingleton<ServerEventDispatcherBase>.singleton.RegisterEvent(ServerEventId.RequestCancelServerReplay, this);
		}
	}

	private void FixedUpdate()
	{
		if (!m_IsStarted || !m_IsAttached)
		{
			return;
		}
		if (m_ReplayManager == null)
		{
			m_ReplayManager = SingletonMonoBehaviour<ReplayManager>.singleton;
			if (m_ReplayManager == null)
			{
				return;
			}
		}
		if (BoltNetwork.isServer)
		{
			base.state.ServerIsReplaying = m_ReplayManager.isReplaying;
			base.state.requesterAccountId = requestServerReplayAccountId;
			base.state.lookAtAccountId = lookAtAccountId;
			base.state.lookAtLocalId = lookAtLocalId;
			base.state.replayCurIdx = m_ReplayManager.replayCurIdx;
			base.state.replayNextIdx = m_ReplayManager.replayNextIdx;
			if (m_ReplayManager.isReplaying)
			{
				base.state.ReplaySpeed = m_ReplayManager.replaySpeed;
			}
			if (m_ReplayManager.recordIdxCount == 1)
			{
				base.state.MarkStartPoint();
			}
			if (base.state.IsEndVideoInProgress != m_ReplayManager.isEndVideoInProgress)
			{
				base.state.IsEndVideoInProgress = m_ReplayManager.isEndVideoInProgress;
			}
		}
		else if (BoltNetwork.isClient && !m_ReplayManager.isReplaying)
		{
			m_ReplayManager.replayCurIdx = base.state.replayCurIdx;
			m_ReplayManager.replayNextIdx = base.state.replayNextIdx;
		}
	}

	private void Update()
	{
		if (!BoltNetwork.isServer && BoltNetwork.isClient)
		{
			if (KMInput.GetKeyDown(KeyCode.F5))
			{
				EventSender.SendClientToServerEvent(ServerEventId.RequestServerReplay);
			}
			else if (KMInput.GetKeyDown(KeyCode.F6))
			{
				EventSender.SendClientToServerEvent(ServerEventId.RequestCancelServerReplay);
			}
		}
	}

	public static ReplayManagerNetworkEntity GetReplayManagerEntity()
	{
		return s_ManagerEntity;
	}

	public override void Attached()
	{
		m_IsAttached = true;
		if (BoltNetwork.isServer)
		{
			base.entity.SetScopeAll(inScope: true);
		}
		if (BoltNetwork.isClient)
		{
			base.state.AddCallback("ServerIsReplaying", OnServerIsReplayChanged);
			base.state.OnMarkStartPoint = OnMarkStartPoint;
			base.state.AddCallback("IsEndVideoInProgress", OnIsEndVideoInProgressChanged);
			base.state.AddCallback("requesterAccountId", OnRequesterAccountIdChanged);
			base.state.AddCallback("lookAtAccountId", OnLookAtAccountIdChanged);
			base.state.AddCallback("lookAtLocalId", OnLookAtLocalIdChanged);
		}
	}

	private void OnMarkStartPoint()
	{
		if (m_ReplayManager != null)
		{
			m_ReplayManager.MarkReplayStartPoint();
		}
	}

	private void OnServerIsReplayChanged()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("Should not been called on server");
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersReadyToPlay && !m_ReplayManager.isReplaying && base.state.ServerIsReplaying)
		{
			m_ReplayManager.PlayStartVideo();
		}
	}

	private void OnIsEndVideoInProgressChanged()
	{
		if (BoltNetwork.isServer)
		{
			throw new InvalidOperationException("Should not been called on server");
		}
		if (SingletonMonoBehaviour<CharacterListManager>.singleton.isAllControlledCharactersReadyToPlay && !m_ReplayManager.isReplaying && base.state.IsEndVideoInProgress)
		{
			m_ReplayManager.PlayEndVideo();
		}
	}

	private void OnRequesterAccountIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRelayManagerState relayManagerState = (IRelayManagerState)state;
		requestServerReplayAccountId = relayManagerState.requesterAccountId;
	}

	private void OnLookAtAccountIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRelayManagerState relayManagerState = (IRelayManagerState)state;
		lookAtAccountId = relayManagerState.lookAtAccountId;
	}

	private void OnLookAtLocalIdChanged(IState state, string propertyPath, ArrayIndices arrayIndices)
	{
		IRelayManagerState relayManagerState = (IRelayManagerState)state;
		lookAtLocalId = relayManagerState.lookAtLocalId;
	}

	private void OnClientRequestSlower()
	{
		m_ReplayManager.Slower();
	}

	private bool OnClientRequestReplay()
	{
		return m_ReplayManager.RequestReplay();
	}

	private void OnClientCancelReplay()
	{
		m_ReplayManager.CancelReplay();
	}

	private void OnClientRequestFaster()
	{
		m_ReplayManager.Faster();
	}

	private void OnDestroy()
	{
		if (s_ManagerEntity == this)
		{
			s_ManagerEntity = null;
			UnityEngine.Object.Destroy(s_ManagerEntity);
		}
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RequestServerReplay, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ServerReplayFaster, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.ServerReplaySlower, this);
		AutoCreateSingleton<ServerEventDispatcherBase>.singleton.UnregisterEvent(ServerEventId.RequestCancelServerReplay, this);
	}

	public bool IsDestroyable()
	{
		return false;
	}

	void IEventHandler<ServerEventId>.HandleEvent(ServerEventId eventId, EventParamTemplate eventTemplate)
	{
		string stringParam = eventTemplate.GetStringParam(0);
		switch (eventId)
		{
		case ServerEventId.RequestServerReplay:
			if (OnClientRequestReplay())
			{
				requestServerReplayAccountId = stringParam;
			}
			break;
		case ServerEventId.ServerReplayFaster:
			OnClientRequestFaster();
			break;
		case ServerEventId.ServerReplaySlower:
			OnClientRequestSlower();
			break;
		case ServerEventId.RequestCancelServerReplay:
			if (stringParam == requestServerReplayAccountId)
			{
				OnClientCancelReplay();
			}
			break;
		}
	}
}
