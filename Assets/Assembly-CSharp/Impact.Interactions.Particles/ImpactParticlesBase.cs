using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Particles;

public abstract class ImpactParticlesBase : PooledObject
{
	public abstract int Priority { get; set; }

	public abstract int PoolSize { get; set; }

	public abstract void EmitParticles(ParticleInteractionResult interactionResult, Vector3 point, Vector3 normal, int priority);

	public abstract void UpdateTransform(Vector3 point, Vector3 normal);

	public abstract void Stop();
}
