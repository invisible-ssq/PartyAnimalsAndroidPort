using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Decals;

public abstract class ImpactDecalBase : PooledObject
{
	public abstract int PoolSize { get; set; }

	public abstract void SetupDecal(DecalInteractionResult interactionResult, Vector3 point, Vector3 normal);
}
