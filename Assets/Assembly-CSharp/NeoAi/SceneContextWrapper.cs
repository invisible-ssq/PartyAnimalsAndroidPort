using System;
using UnityEngine;

namespace NeoAi;

public class SceneContextWrapper : MonoBehaviour, GameControllerUtility.IAdditiveSceneLoadDoneCallbacks
{
	public Action onSceneContextAssigned;

	protected ISceneContext m_Context = null;

	public ISceneContext Context => m_Context;

	protected void Awake()
	{
		SingletonMonoBehaviour<GameControllerUtility>.singleton.AddAdditiveSceneLoadDoneCallback(this);
	}

	protected void OnDestroy()
	{
		if (SingletonMonoBehaviour<GameControllerUtility>.singleton != null)
		{
			SingletonMonoBehaviour<GameControllerUtility>.singleton.RemoveAdditiveSceneLoadDoneCallback(this);
		}
	}

	protected void Start()
	{
		if (m_Context == null)
		{
			m_Context = UnityEngine.Object.FindObjectOfType<AiSceneController>();
		}
		if (onSceneContextAssigned != null)
		{
			onSceneContextAssigned();
		}
	}

	void GameControllerUtility.IAdditiveSceneLoadDoneCallbacks.OnAdditiveSceneLoadDone()
	{
		m_Context = UnityEngine.Object.FindObjectOfType<AiSceneController>();
	}
}
