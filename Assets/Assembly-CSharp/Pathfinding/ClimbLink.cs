using System;
using UnityEngine;

namespace Pathfinding;

public class ClimbLink : NodeLink2
{
	public bool forceClimb = true;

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
		base.endNode.Tag = 6u;
		base.endNode.direction = (base.transform.position - end.position).normalized;
		base.endNode.climbNode = forceClimb;
		base.startNode.Tag = 6u;
		base.startNode.direction = (end.position - base.transform.position).normalized;
		base.startNode.climbNode = forceClimb;
		if (oneWay)
		{
			RemoveConnections(base.endNode);
			uint cost = (uint)Mathf.RoundToInt((float)((Int3)(base.StartTransform.position - base.EndTransform.position)).costMagnitude * costFactor);
			base.startNode.AddConnection(base.endNode, cost);
			base.endNode.AddConnection(connectedNode2, (uint)Mathf.RoundToInt((float)((Int3)(clamped2 - base.EndTransform.position)).costMagnitude * costFactor));
		}
	}

	protected void OnNavMeshAndHeightMapLoaded(string assetFixSceneName)
	{
		base.enabled = true;
	}
}
