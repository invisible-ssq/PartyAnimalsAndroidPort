using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Particles;

public class ImpactParticlePool : ObjectPool<ImpactParticlesBase>
{
	private static ObjectPoolGroup<ImpactParticlePool, ImpactParticlesBase> poolGroup = new ObjectPoolGroup<ImpactParticlePool, ImpactParticlesBase>();

	public static void PreloadPoolForParticle(ImpactParticlesBase template)
	{
		poolGroup.GetOrCreatePool(template, template.PoolSize);
	}

	public static ImpactParticlesBase EmitParticles(ParticleInteractionResult interactionResult, Vector3 point, Vector3 normal, int priority)
	{
		if (interactionResult.ParticlesTemplate == null)
		{
			return null;
		}
		ImpactParticlePool orCreatePool = poolGroup.GetOrCreatePool(interactionResult.ParticlesTemplate, interactionResult.ParticlesTemplate.PoolSize);
		if (orCreatePool != null)
		{
			ImpactParticlesBase @object = orCreatePool.GetObject();
			if (@object == null)
			{
				@object = orCreatePool.GetObject((ImpactParticlesBase p) => p.Priority < priority);
			}
			if (@object != null)
			{
				@object.EmitParticles(interactionResult, point, normal, priority);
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
}
