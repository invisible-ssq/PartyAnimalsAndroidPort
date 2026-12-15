using System;
using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class JumpLink : NodeLink2
{
	public enum TeamSpec
	{
		None,
		RedTeamOnly,
		BlueTeamOnly
	}

	public TeamSpec teamSpec = TeamSpec.None;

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

	public override void Apply(bool forceNewCheck)
	{
		base.Apply(forceNewCheck);
		NavMeshTag navMeshTag = teamSpec switch
		{
			TeamSpec.RedTeamOnly => NavMeshTag.RedJumpZone, 
			TeamSpec.BlueTeamOnly => NavMeshTag.BlueJumpZone, 
			_ => NavMeshTag.JumpZone, 
		};
		base.endNode.Tag = (uint)navMeshTag;
		base.endNode.direction = (base.transform.position - end.position).normalized;
		base.endNode.jumpNode = true;
		base.startNode.Tag = (uint)navMeshTag;
		base.startNode.direction = (end.position - base.transform.position).normalized;
		base.startNode.jumpNode = true;
		RemoveConnections(base.endNode);
		uint cost = (uint)Mathf.RoundToInt((float)((Int3)(base.StartTransform.position - base.EndTransform.position)).costMagnitude * costFactor);
		base.startNode.AddConnection(base.endNode, cost);
		base.endNode.AddConnection(connectedNode2, (uint)Mathf.RoundToInt((float)((Int3)(clamped2 - base.EndTransform.position)).costMagnitude * costFactor));
	}

	protected void OnNavMeshAndHeightMapLoaded(string assetFixSceneName)
	{
		base.enabled = true;
	}
}
