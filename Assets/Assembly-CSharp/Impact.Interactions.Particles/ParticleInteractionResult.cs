using System;
using Impact.Objects;
using Impact.Utility;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Particles;

public class ParticleInteractionResult : IContinuousInteractionResult, IInteractionResult, IDisposable, IPoolable
{
	public ImpactParticlesBase ParticlesTemplate;

	public bool IsParticleLooped;

	public Range EmissionInterval;

	public InteractionIntervalType EmissionIntervalType;

	private ImpactParticlesBase particlesInstance;

	private float intervalCounter;

	private float currentEmissionIntervalTarget;

	private Vector3 previousEmissionPosition;

	private IImpactObject parent;

	private bool isAvailable = true;

	public InteractionData OriginalData { get; set; }

	public long Key { get; set; }

	public bool IsValid => ParticlesTemplate != null;

	public bool IsAlive { get; private set; }

	public void Process(IImpactObject parent, bool continuous)
	{
		this.parent = parent;
		particlesInstance = ImpactParticlePool.EmitParticles(this, OriginalData.Point, OriginalData.Normal, InteractionResultExtensions.GetPriority(OriginalData.PriorityOverride, parent));
		IsAlive = true;
		currentEmissionIntervalTarget = EmissionInterval.RandomInRange();
		if (OriginalData.InteractionType == 0)
		{
			Dispose();
		}
	}

	public void FixedUpdate()
	{
		IsAlive = false;
	}

	public void KeepAlive(IInteractionResult newResult)
	{
		IsAlive = true;
		ParticleInteractionResult particleInteractionResult = newResult as ParticleInteractionResult;
		if (IsParticleLooped && particlesInstance != null)
		{
			particlesInstance.UpdateTransform(particleInteractionResult.OriginalData.Point, particleInteractionResult.OriginalData.Normal);
			return;
		}
		if (EmissionIntervalType == InteractionIntervalType.Time)
		{
			intervalCounter += Time.fixedDeltaTime;
		}
		else
		{
			intervalCounter = Vector3.Distance(particleInteractionResult.OriginalData.Point, previousEmissionPosition);
		}
		if (intervalCounter >= currentEmissionIntervalTarget)
		{
			currentEmissionIntervalTarget = EmissionInterval.RandomInRange();
			particlesInstance = ImpactParticlePool.EmitParticles(this, particleInteractionResult.OriginalData.Point, particleInteractionResult.OriginalData.Normal, parent.Priority);
			intervalCounter = 0f;
			previousEmissionPosition = particleInteractionResult.OriginalData.Point;
		}
	}

	public void Dispose()
	{
		if (particlesInstance != null && OriginalData.InteractionType != 0)
		{
			particlesInstance.Stop();
		}
		IsAlive = false;
		ParticlesTemplate = null;
		MakeAvailable();
	}

	public void Retrieve()
	{
		isAvailable = false;
	}

	public void MakeAvailable()
	{
		isAvailable = true;
	}

	public bool IsAvailable()
	{
		return isAvailable;
	}
}
