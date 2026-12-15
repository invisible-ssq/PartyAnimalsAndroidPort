using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements;

[TaskCategory("NeoAi")]
public class MoveContext : CounterAction
{
	[UnityEngine.Tooltip("The context of the agent")]
	public SharedGameObject PlayerInterfacesWrapper;

	private IPlayerContext m_IPlayerContext = null;

	private IHostedCtrlPlayer m_IPlayerCtrl;

	private INormalizedUtility m_INormalizedUtility;

	private IBehaviorGroup m_IBehaviorGroup;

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

	protected INormalizedUtility curUntilityCounter
	{
		get
		{
			if (m_INormalizedUtility == null && PlayerInterfacesWrapper.Value != null)
			{
				m_INormalizedUtility = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().UntilityCounter;
			}
			return m_INormalizedUtility;
		}
	}

	protected IBehaviorGroup curBehaviorGroup
	{
		get
		{
			if (m_IBehaviorGroup == null && PlayerInterfacesWrapper.Value != null)
			{
				m_IBehaviorGroup = PlayerInterfacesWrapper.Value.GetComponent<PlayerAiInterfacesWrapper>().BehaviorGroup;
			}
			return m_IBehaviorGroup;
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

	protected virtual Vector3 Target()
	{
		if (curPlayerContext != null)
		{
			return curPlayerContext.GetNavPathContext().GetDestination();
		}
		return Vector3.zero;
	}

	protected Vector3 Position()
	{
		if (curPlayerContext != null)
		{
			return curPlayerContext.GetPosition();
		}
		return Vector3.zero;
	}

	protected virtual Vector3 NextFramePos()
	{
		if (curPlayerContext != null)
		{
			return curPlayerContext.GetNavPathContext().GetNextFramePos();
		}
		return Vector3.zero;
	}

	protected Vector3 Forward()
	{
		if (curPlayerContext != null)
		{
			return curPlayerContext.GetForward();
		}
		return Vector3.zero;
	}

	public static bool LineSegmentsIntersection(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4, out Vector2 intersection)
	{
		intersection = Vector2.zero;
		float num = (p2.x - p1.x) * (p4.y - p3.y) - (p2.y - p1.y) * (p4.x - p3.x);
		if (Math.Abs(num) < 0.001f)
		{
			return false;
		}
		float num2 = ((p3.x - p1.x) * (p4.y - p3.y) - (p3.y - p1.y) * (p4.x - p3.x)) / num;
		float num3 = ((p3.x - p1.x) * (p2.y - p1.y) - (p3.y - p1.y) * (p2.x - p1.x)) / num;
		if (num2 < 0f || num2 > 1f || num3 < 0f || num3 > 1f)
		{
			return false;
		}
		intersection.x = p1.x + num2 * (p2.x - p1.x);
		intersection.y = p1.y + num2 * (p2.y - p1.y);
		return true;
	}
}
