using NeoAi;
using UnityEngine;

namespace Pathfinding;

public class NeoDynamicTagModifier : NeoMeshTagModifier
{
	public TriggerTag triggerTag = TriggerTag.None;

	public NavMeshTag onColliderTag = NavMeshTag.Ground;

	public float onColliderThreshold = 5f;

	protected NavMeshTag leaveColliderTag = NavMeshTag.Ground;

	protected float onColliderDur = 1f;

	protected override void Awake()
	{
		base.Awake();
		leaveColliderTag = curTag;
	}

	protected void Update()
	{
		if (onColliderDur > 0f)
		{
			onColliderDur -= Time.deltaTime;
			if (onColliderDur < 0f)
			{
				base.Dirty = true;
			}
		}
	}

	protected void OnTriggerEnter(Collider other)
	{
		if (isAdapter(other))
		{
			base.Dirty = true;
		}
	}

	protected void OnTriggerStay(Collider other)
	{
		if (isAdapter(other))
		{
			onColliderDur = onColliderThreshold;
		}
	}

	protected bool isAdapter(Collider other)
	{
		NeoDynamicTagTrigger component = other.gameObject.GetComponent<NeoDynamicTagTrigger>();
		if (component == null)
		{
			return false;
		}
		return component.isAdapter(triggerTag);
	}

	public override void SetState()
	{
		if (!base.Dirty || AstarPath.active == null || Collider == null)
		{
			return;
		}
		GraphUpdateObject graphUpdateObject = new GraphUpdateObject(BoundBox);
		int num = (int)((onColliderDur > 0f) ? onColliderTag : leaveColliderTag);
		if (num > 31)
		{
			Debug.LogError("tag > 31");
			return;
		}
		graphUpdateObject.modifyTag = true;
		graphUpdateObject.setTag = num;
		graphUpdateObject.updatePhysics = false;
		AstarPath.active.UpdateGraphs(graphUpdateObject);
		Transform child = base.transform.GetChild(0);
		if (child != null)
		{
			string text = ((onColliderDur > 0f) ? NavMeshTag.DeadZone.ToString() : "Untagged");
			if (child.gameObject.tag != text)
			{
				child.gameObject.tag = text;
				if (NeoMeshTagModifier.onNavMeshTagChanged != null)
				{
					NeoMeshTagModifier.onNavMeshTagChanged(NavMeshTag.DeadZone);
				}
			}
		}
		base.Dirty = false;
	}
}
