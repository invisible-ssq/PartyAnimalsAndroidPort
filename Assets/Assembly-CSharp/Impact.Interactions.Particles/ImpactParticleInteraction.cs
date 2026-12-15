using Impact.Utility;
using UnityEngine;

namespace Impact.Interactions.Particles;

[CreateAssetMenu(fileName = "New Impact Particle Interaction", menuName = "Impact/Particle Interaction", order = 2)]
public class ImpactParticleInteraction : ImpactInteractionBase
{
	private const string interactionResultPoolKey = "ParticleInteractionResult";

	[SerializeField]
	private float _minimumVelocity = 2f;

	[SerializeField]
	private float _collisionNormalInfluence = 1f;

	[SerializeField]
	private ImpactParticlesBase _particlePrefab;

	[SerializeField]
	private bool _isParticleLooped;

	[SerializeField]
	private Range _emissionInterval = new Range(0.2f, 0.3f);

	[SerializeField]
	private InteractionIntervalType _emissionIntervalType = InteractionIntervalType.Time;

	[SerializeField]
	private bool _emitOnCollision = true;

	[SerializeField]
	private bool _emitOnSlide;

	[SerializeField]
	private bool _emitOnRoll;

	public float MinimumVelocity
	{
		get
		{
			return _minimumVelocity;
		}
		set
		{
			_minimumVelocity = value;
		}
	}

	public float CollisionNormalInfluence
	{
		get
		{
			return _collisionNormalInfluence;
		}
		set
		{
			_collisionNormalInfluence = value;
		}
	}

	public ImpactParticlesBase ParticlePrefab
	{
		get
		{
			return _particlePrefab;
		}
		set
		{
			_particlePrefab = value;
		}
	}

	public bool IsParticleLooped
	{
		get
		{
			return _isParticleLooped;
		}
		set
		{
			_isParticleLooped = value;
		}
	}

	public Range EmissionInterval
	{
		get
		{
			return _emissionInterval;
		}
		set
		{
			_emissionInterval = value;
		}
	}

	public InteractionIntervalType EmissionIntervalType
	{
		get
		{
			return _emissionIntervalType;
		}
		set
		{
			_emissionIntervalType = value;
		}
	}

	public bool EmitOnCollision
	{
		get
		{
			return _emitOnCollision;
		}
		set
		{
			_emitOnCollision = value;
		}
	}

	public bool EmitOnSlide
	{
		get
		{
			return _emitOnSlide;
		}
		set
		{
			_emitOnSlide = value;
		}
	}

	public bool EmitOnRoll
	{
		get
		{
			return _emitOnRoll;
		}
		set
		{
			_emitOnRoll = value;
		}
	}

	public override IInteractionResult GetInteractionResult<T>(T interactionData)
	{
		float collisionIntensity = ImpactInteractionUtilities.GetCollisionIntensity(interactionData, CollisionNormalInfluence);
		if (collisionIntensity < MinimumVelocity)
		{
			return null;
		}
		long key = 0L;
		if (!ImpactInteractionUtilities.GetKeyAndValidate(interactionData, this, out key))
		{
			return null;
		}
		if (shouldEmit(interactionData.InteractionType) && ImpactManagerInstance.TryGetInteractionResultFromPool<ParticleInteractionResult>("ParticleInteractionResult", out var obj))
		{
			obj.Key = key;
			obj.ParticlesTemplate = ParticlePrefab;
			obj.OriginalData = InteractionDataUtilities.ToInteractionData(interactionData);
			obj.IsParticleLooped = IsParticleLooped;
			obj.EmissionInterval = EmissionInterval;
			obj.EmissionIntervalType = EmissionIntervalType;
			return obj;
		}
		return null;
	}

	private bool shouldEmit(int collisionParameterType)
	{
		return (collisionParameterType == 0 && EmitOnCollision) || (collisionParameterType == 1 && EmitOnSlide) || (collisionParameterType == 2 && EmitOnRoll);
	}

	public override void Preload()
	{
		ImpactParticlePool.PreloadPoolForParticle(ParticlePrefab);
		ImpactManagerInstance.CreateInteractionResultPool<ParticleInteractionResult>("ParticleInteractionResult", ImpactManagerInstance.InteractionResultPoolSize);
	}
}
