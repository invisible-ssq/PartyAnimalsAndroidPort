using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Decorators;

[TaskCategory("NeoAi")]
public class NeoDecorator : Decorator
{
	[UnityEngine.Tooltip("The context of the agent")]
	public SharedGameObject PlayerInterfacesWrapper;

	private IPlayerContext m_IPlayerContext = null;

	private IHostedCtrlPlayer m_IPlayerCtrl;

	[UnityEngine.Tooltip("The context of the scene")]
	public SharedGameObject SceneInterfacesWrapper;

	private ISceneContext m_ISceneContext;

	protected IPlayerContext curPlayerContext
	{
		get
		{
			if (m_IPlayerContext == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IPlayerContext = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().Context;
			}
			return m_IPlayerContext;
		}
	}

	protected IHostedCtrlPlayer curPlayerCtrl
	{
		get
		{
			if (m_IPlayerCtrl == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IPlayerCtrl = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().Controller;
			}
			return m_IPlayerCtrl;
		}
	}

	protected ISceneContext curSceneContext
	{
		get
		{
			if (m_ISceneContext == null && SceneInterfacesWrapper.Value != null)
			{
				m_ISceneContext = SceneInterfacesWrapper.Value.GetComponent<SceneContextWrapper>().Context;
			}
			return m_ISceneContext;
		}
	}

	protected INavPathContext curNavMeshContext
	{
		get
		{
			if (m_IPlayerContext == null)
			{
				return null;
			}
			return m_IPlayerContext.GetNavPathContext();
		}
	}
}
