using System;
using UnityEngine;

namespace NeoAi.CaptureFlag;

public class TreasureContextWrapper : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	public Action onSceneContextAssigned;

	protected CfTreasureAgent m_Context = null;

	protected CfSceneController m_SceneController = null;

	protected bool m_AgentEnterScene = false;

	public CfTreasureAgent Context => m_Context;

	public CfSceneController SceneController => m_SceneController;

	protected void Awake()
	{
		if (m_SceneController == null)
		{
			m_SceneController = UnityEngine.Object.FindObjectOfType<CfSceneController>();
		}
		if (m_Context == null)
		{
			m_Context = GetComponent<CfTreasureAgent>();
		}
		if (m_Context == null)
		{
			m_Context = base.gameObject.AddComponent<CfTreasureAgent>();
		}
	}

	protected void Start()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
		ShoppingBag rootBag = GetComponent<ShoppingBagChild>().rootBag;
		foreach (Transform movablePart in rootBag.movableParts)
		{
			movablePart.GetComponent<CfTreasureAgent>().siblings.Add(m_Context);
			movablePart.GetComponent<CfTreasureAgent>().root = rootBag;
		}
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
		if (m_AgentEnterScene)
		{
			OnZoneContextAgentExit();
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
			return m_SceneController.OnTreasureAgentEnter(m_Context);
		}
		return false;
	}

	protected virtual bool OnZoneContextAgentExit()
	{
		if (m_SceneController != null && m_Context != null)
		{
			return m_SceneController.OnTreasureAgentExit(m_Context);
		}
		return false;
	}
}
