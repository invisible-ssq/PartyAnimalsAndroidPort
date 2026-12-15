using System;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public abstract class CfZoneContextWrapper<T> : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks where T : CfZoneAdministorAgent
{
	public Action onSceneContextAssigned;

	protected T m_Context = null;

	protected CfSceneController m_SceneController = null;

	protected bool m_AgentEnterScene = false;

	public T Context => m_Context;

	public CfSceneController SceneController => m_SceneController;

	protected virtual void Awake()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		}
		if (m_Context == null)
		{
			m_Context = GetComponent<T>();
		}
		if (m_Context == null)
		{
			m_Context = base.gameObject.AddComponent<T>();
		}
	}

	protected void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveAdditiveSceneLoadDoneCallback(this);
		}
		if (m_AgentEnterScene)
		{
			OnZoneContextAgentExit();
		}
	}

	protected void Start()
	{
		if (m_SceneController == null)
		{
			m_SceneController = UnityEngine.Object.FindObjectOfType<CfSceneController>();
		}
		if (!m_AgentEnterScene)
		{
			m_AgentEnterScene = OnZoneContextAgentEnter();
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		if (m_Context == null)
		{
			m_Context = GetComponent<T>();
		}
		if (m_SceneController == null)
		{
			m_SceneController = UnityEngine.Object.FindObjectOfType<CfSceneController>();
		}
		if (!m_AgentEnterScene)
		{
			m_AgentEnterScene = OnZoneContextAgentEnter();
		}
	}

	protected virtual bool OnZoneContextAgentEnter()
	{
		if (m_SceneController != null && m_Context != null)
		{
			return m_SceneController.OnZoneAdministorAgentEnter(m_Context.Zone, m_Context);
		}
		return false;
	}

	protected virtual bool OnZoneContextAgentExit()
	{
		if (m_SceneController != null && m_Context != null)
		{
			return m_SceneController.OnZoneAdministorAgentExit(m_Context.Zone, m_Context);
		}
		return false;
	}
}
