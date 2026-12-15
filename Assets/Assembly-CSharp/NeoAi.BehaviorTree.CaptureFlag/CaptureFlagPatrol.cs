using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace NeoAi.BehaviorTree.CaptureFlag;

public abstract class CaptureFlagPatrol : CaptureFlagMovement
{
	[SerializeField]
	protected List<Vector3> m_WayPoints = new List<Vector3>();

	protected int m_WaypointIndex = -1;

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

	protected virtual void CalculateWayPoints()
	{
		m_WayPoints.Clear();
		m_WaypointIndex = -1;
	}
}
