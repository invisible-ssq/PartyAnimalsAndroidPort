using System;
using System.Collections;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class OpenHatchContextWrapper : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	public Action onSceneContextAssigned;

	protected CfOpenHatchAgent m_Context = null;

	protected CfSceneController m_SceneController = null;

	protected bool m_AgentEnterScene = false;

	public int teamIndex;

	public CfOpenHatchAgent Context => m_Context;

	public CfSceneController SceneController => m_SceneController;

	protected void Awake()
	{
		if (m_SceneController == null)
		{
			m_SceneController = UnityEngine.Object.FindObjectOfType<CfSceneController>();
		}
		if (m_Context == null)
		{
			m_Context = GetComponent<CfOpenHatchAgent>();
		}
		if (m_Context == null)
		{
			m_Context = base.gameObject.AddComponent<CfOpenHatchAgent>();
		}
	}

	protected IEnumerator Start()
	{
		while (SingletonMonoBehaviour<BaseGameController>.singleton == null)
		{
			yield return new WaitForSeconds(0.2f);
		}
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		if (!m_AgentEnterScene)
		{
			m_AgentEnterScene = OnZoneContextAgentEnter();
		}
	}

	protected void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveAdditiveSceneLoadDoneCallback(this);
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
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

	protected virtual bool OnZoneContextAgentEnter()
	{
		if (m_SceneController != null && m_Context != null)
		{
			return m_SceneController.OnOpenHatchAgentEnter(m_Context, teamIndex);
		}
		return false;
	}
}
