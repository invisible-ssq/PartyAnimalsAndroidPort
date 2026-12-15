using Impact.Utility;
using UnityEngine;

namespace Impact.Interactions.Decals;

[CreateAssetMenu(fileName = "New Impact Decal Interaction", menuName = "Impact/Decal Interaction", order = 2)]
public class ImpactDecalInteraction : ImpactInteractionBase
{
	private const string interactionResultPoolKey = "DecalInteractionResult";

	[SerializeField]
	private float _minimumVelocity = 2f;

	[SerializeField]
	private float _collisionNormalInfluence = 1f;

	[SerializeField]
	private ImpactDecalBase _decalPrefab;

	[SerializeField]
	private Range _creationInterval = new Range(0.5f, 0.5f);

	[SerializeField]
	private InteractionIntervalType _creationIntervalType = InteractionIntervalType.Distance;

	[SerializeField]
	private bool _createOnCollision = true;

	[SerializeField]
	private bool _createOnSlide;

	[SerializeField]
	private bool _createOnRoll;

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

	public ImpactDecalBase DecalPrefab
	{
		get
		{
			return _decalPrefab;
		}
		set
		{
			_decalPrefab = value;
		}
	}

	public Range CreationInterval
	{
		get
		{
			return _creationInterval;
		}
		set
		{
			_creationInterval = value;
		}
	}

	public InteractionIntervalType CreationIntervalType
	{
		get
		{
			return _creationIntervalType;
		}
		set
		{
			_creationIntervalType = value;
		}
	}

	public bool CreateOnCollision
	{
		get
		{
			return _createOnCollision;
		}
		set
		{
			_createOnCollision = value;
		}
	}

	public bool CreateOnSlide
	{
		get
		{
			return _createOnSlide;
		}
		set
		{
			_createOnSlide = value;
		}
	}

	public bool CreateOnRoll
	{
		get
		{
			return _createOnRoll;
		}
		set
		{
			_createOnRoll = value;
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
		if (shouldEmit(interactionData.InteractionType) && ImpactManagerInstance.TryGetInteractionResultFromPool<DecalInteractionResult>("DecalInteractionResult", out var obj))
		{
			obj.Key = key;
			obj.DecalTemplate = DecalPrefab;
			obj.OriginalData = InteractionDataUtilities.ToInteractionData(interactionData);
			obj.CreationInterval = CreationInterval;
			obj.CreationIntervalType = CreationIntervalType;
			return obj;
		}
		return null;
	}

	private bool shouldEmit(int collisionParameterType)
	{
		return (collisionParameterType == 0 && CreateOnCollision) || (collisionParameterType == 1 && CreateOnSlide) || (collisionParameterType == 2 && CreateOnRoll);
	}

	public override void Preload()
	{
		ImpactDecalPool.PreloadPoolForDecal(DecalPrefab);
		ImpactManagerInstance.CreateInteractionResultPool<DecalInteractionResult>("DecalInteractionResult", ImpactManagerInstance.InteractionResultPoolSize);
	}
}
