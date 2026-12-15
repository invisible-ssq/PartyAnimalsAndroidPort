using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.Movements.UntilityMove;

[TaskCategory("NeoAi")]
public class Patrol : UtilityMovement
{
	[SerializeField]
	protected List<Vector3> m_WayPoints = new List<Vector3>();

	protected int m_WaypointIndex = -1;

	public override BehaviorType Behavior => BehaviorType.Patrol;

	public override void OnAwake()
	{
		base.OnAwake();
	}

	public override void OnStart()
	{
		base.OnStart();
		CalculateWayPoints();
		NextWayPoint();
	}

	protected override bool HasArrived()
	{
		if (m_WayPoints.Count == 0)
		{
			return true;
		}
		if (m_WaypointIndex < 0)
		{
			return true;
		}
		if (Vector3.Magnitude(base.curPlayerContext.GetPosition() - m_WayPoints[m_WaypointIndex]) < 1f)
		{
			if (m_WayPoints.Count - 1 == m_WaypointIndex)
			{
				return true;
			}
			NextWayPoint();
			return false;
		}
		return false;
	}

	protected virtual void NextWayPoint()
	{
		if (m_WayPoints.Count != 0)
		{
			m_WaypointIndex = Mathf.Min(m_WaypointIndex + 1, m_WayPoints.Count - 1);
			base.curPlayerCtrl.Target(m_WayPoints[m_WaypointIndex]);
		}
	}

	public override void InterruptTask(Task runTask)
	{
		CalculateWayPoints();
		NextWayPoint();
		base.InterruptTask(runTask);
	}

	public override void OnInterrupt(Task runTask)
	{
		base.OnInterrupt(runTask);
	}

	protected virtual void CalculateWayPoints()
	{
		m_WayPoints.Clear();
		m_WaypointIndex = -1;
	}

	protected override float Utility()
	{
		return 100f;
	}
}
