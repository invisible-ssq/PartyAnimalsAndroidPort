using System;
using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class NeoShockWaveDoorEdgeModifier : NeoMeshTagModifier
{
	protected Bounds m_PreFrameBound;

	protected ShockWave m_ShockWave;

	protected ShockWave System
	{
		get
		{
			if (m_ShockWave == null)
			{
				m_ShockWave = UnityEngine.Object.FindObjectOfType<ShockWave>();
			}
			return m_ShockWave;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_CheckerGap = 0.5f;
		NeoMeshTagModifier.onNavMeshTagChanged = (Action<NavMeshTag>)Delegate.Combine(NeoMeshTagModifier.onNavMeshTagChanged, new Action<NavMeshTag>(OnNavMeshTagChanged));
	}

	protected void OnDestroy()
	{
		NeoMeshTagModifier.onNavMeshTagChanged = (Action<NavMeshTag>)Delegate.Remove(NeoMeshTagModifier.onNavMeshTagChanged, new Action<NavMeshTag>(OnNavMeshTagChanged));
	}

	protected void OnNavMeshTagChanged(NavMeshTag tag)
	{
		if (m_CheckValid)
		{
			SetState();
		}
	}

	public override void SetState()
	{
		if ((!BoltNetwork.isRunning || !BoltNetwork.isClient) && !(AstarPath.active == null) && !(Collider == null))
		{
			GraphUpdateObject graphUpdateObject = new GraphUpdateObject(m_PreFrameBound);
			int setTag = ((System != null && System.isWindBursting) ? 0 : 0);
			graphUpdateObject.modifyTag = true;
			graphUpdateObject.setTag = setTag;
			graphUpdateObject.updatePhysics = false;
			AstarPath.active.SyncUpdateGraphs(graphUpdateObject);
			GraphUpdateObject graphUpdateObject2 = new GraphUpdateObject(BoundBox);
			int setTag2 = 10;
			graphUpdateObject2.modifyTag = true;
			graphUpdateObject2.setTag = setTag2;
			graphUpdateObject2.updatePhysics = false;
			AstarPath.active.SyncUpdateGraphs(graphUpdateObject2);
			m_PreFrameBound = BoundBox;
		}
	}
}
