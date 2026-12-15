using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class NeoMissileTagModifier : NeoMeshTagModifier
{
	[SerializeField]
	private MissileSystem m_System = null;

	protected override Collider Collider
	{
		get
		{
			if (m_Collider == null)
			{
				m_Collider = base.transform.GetChild(0).GetComponent<BoxCollider>();
			}
			return m_Collider;
		}
	}

	protected override void Awake()
	{
		m_System = GetComponent<MissileSystem>();
		base.Awake();
	}

	public override void SetState()
	{
		if (!BoltNetwork.isRunning || !BoltNetwork.isClient)
		{
			NavMeshTag navMeshTag = curTag;
			curTag = ((m_System.cover.transform.rotation.eulerAngles.z > 210f) ? NavMeshTag.DeadZone : NavMeshTag.MiddleDangerZone);
			if (navMeshTag != curTag)
			{
				NeoMeshTagModifier.onNavMeshTagChanged(NavMeshTag.DeadZone);
				base.Dirty = true;
			}
			base.SetState();
			Collider.enabled = true;
			Collider.tag = ((curTag == NavMeshTag.DeadZone) ? "DeadZone" : "Untagged");
		}
	}
}
