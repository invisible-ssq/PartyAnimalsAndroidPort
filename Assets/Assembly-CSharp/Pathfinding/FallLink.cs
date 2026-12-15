using System;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

public class FallLink : NodeLink2
{
	protected Vector3 m_ClimbDirection;

	public Vector3 ClimbDirection => m_ClimbDirection;

	protected override void Awake()
	{
		base.Awake();
		NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded = (Action<string>)Delegate.Combine(NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded, new Action<string>(OnNavMeshAndHeightMapLoaded));
		base.enabled = false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded = (Action<string>)Delegate.Remove(NeoPathAssetWrapper.onNavMeshAndHeightMapLoaded, new Action<string>(OnNavMeshAndHeightMapLoaded));
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		m_ClimbDirection = (end.position - base.transform.position).normalized;
	}

	public override void Apply(bool forceNewCheck)
	{
		base.Apply(forceNewCheck);
		base.endNode.Tag = 11u;
		base.endNode.direction = (base.transform.position - end.position).normalized;
		base.endNode.climbNode = false;
		base.startNode.Tag = 11u;
		base.startNode.direction = (end.position - base.transform.position).normalized;
		base.startNode.climbNode = false;
		RemoveConnections(base.endNode);
		uint cost = (uint)Mathf.RoundToInt((float)((Int3)(base.StartTransform.position - base.EndTransform.position)).costMagnitude * costFactor);
		base.startNode.AddConnection(base.endNode, cost);
		base.endNode.AddConnection(connectedNode2, (uint)Mathf.RoundToInt((float)((Int3)(clamped2 - base.EndTransform.position)).costMagnitude * costFactor));
	}

	protected void OnNavMeshAndHeightMapLoaded(string assetFixSceneName)
	{
		base.enabled = true;
	}

	public new void OnDrawGizmos()
	{
		OnDrawGizmos(selected: false);
	}

	public override void OnDrawGizmos(bool selected)
	{
		Color color = (selected ? Color.green : Color.green);
		if (base.StartTransform != null)
		{
			Draw.Gizmos.CircleXZ(base.StartTransform.position, 0.4f, color);
		}
		if (base.EndTransform != null)
		{
			Draw.Gizmos.CircleXZ(base.EndTransform.position, 0.4f, color);
		}
		if (base.StartTransform != null && base.EndTransform != null)
		{
			Draw.Gizmos.Bezier(base.StartTransform.position, base.EndTransform.position, color);
			if (selected)
			{
				Vector3 normalized = Vector3.Cross(Vector3.up, base.EndTransform.position - base.StartTransform.position).normalized;
				Draw.Gizmos.Bezier(base.StartTransform.position + normalized * 0.1f, base.EndTransform.position + normalized * 0.1f, color);
				Draw.Gizmos.Bezier(base.StartTransform.position - normalized * 0.1f, base.EndTransform.position - normalized * 0.1f, color);
			}
		}
	}
}
