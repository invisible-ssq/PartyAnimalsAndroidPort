using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

[TaskCategory("NeoAi")]
public class IsAi : Conditional
{
	[UnityEngine.Tooltip("The context of the agent")]
	public SharedGameObject PlayerInterfacesWrapper;

	private IPlayerContext m_IPlayerContext = null;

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

	public override TaskStatus OnUpdate()
	{
		if (curPlayerContext != null)
		{
			return (!curPlayerContext.IsAi()) ? TaskStatus.Failure : TaskStatus.Success;
		}
		return TaskStatus.Failure;
	}
}
