using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Decals;

public class ImpactDecalPool : ObjectPool<ImpactDecalBase>
{
	private static ObjectPoolGroup<ImpactDecalPool, ImpactDecalBase> poolGroup = new ObjectPoolGroup<ImpactDecalPool, ImpactDecalBase>();

	public static void PreloadPoolForDecal(ImpactDecalBase template)
	{
		poolGroup.GetOrCreatePool(template, template.PoolSize);
	}

	public static ImpactDecalBase CreateDecal(DecalInteractionResult collisionResult, Vector3 point, Vector3 normal)
	{
		if (collisionResult.DecalTemplate == null)
		{
			return null;
		}
		ImpactDecalPool orCreatePool = poolGroup.GetOrCreatePool(collisionResult.DecalTemplate, collisionResult.DecalTemplate.PoolSize);
		if (orCreatePool != null)
		{
			ImpactDecalBase @object = orCreatePool.GetObject();
			if (@object != null)
			{
				@object.SetupDecal(collisionResult, point, normal);
			}
			return @object;
		}
		return null;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		poolGroup.Remove(this);
	}

	public override ImpactDecalBase GetObject()
	{
		int num = 0;
		int num2 = lastAvailable;
		int num3 = 0;
		float num4 = float.MaxValue;
		while (num < pooledObjects.Length)
		{
			ImpactDecalBase impactDecalBase = pooledObjects[num2];
			if ((float)impactDecalBase.LastRetrievedFrame < num4)
			{
				num4 = impactDecalBase.LastRetrievedFrame;
				num3 = num2;
			}
			if (impactDecalBase.IsAvailable())
			{
				lastAvailable = num2;
				impactDecalBase.Retrieve();
				return impactDecalBase;
			}
			num2++;
			num++;
			if (num2 >= pooledObjects.Length)
			{
				num2 = 0;
			}
		}
		pooledObjects[num3].Retrieve();
		return pooledObjects[num3];
	}
}
