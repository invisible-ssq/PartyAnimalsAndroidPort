using Impact.Interactions;
using Impact.Utility;
using UnityEngine;

namespace Impact.Integration.FMOD;

[CreateAssetMenu(fileName = "New FMOD Audio Interaction", menuName = "Impact/FMOD/FMOD Audio Interaction", order = 2)]
public class FMODAudioInteraction : ImpactInteractionBase
{
	private const string interactionResultPoolKey = "FMODAudioInteractionResult";

	[SerializeField]
	private string _collisionEvent;

	[SerializeField]
	private string _slideEvent;

	[SerializeField]
	private string _rollEvent;

	[SerializeField]
	private Range _velocityRange = new Range(2f, 9f);

	[SerializeField]
	private float _collisionNormalInfluence = 1f;

	public string CollisionEvent
	{
		get
		{
			return _collisionEvent;
		}
		set
		{
			_collisionEvent = value;
		}
	}

	public string SlideEvent
	{
		get
		{
			return _slideEvent;
		}
		set
		{
			_slideEvent = value;
		}
	}

	public string RollEvent
	{
		get
		{
			return _rollEvent;
		}
		set
		{
			_rollEvent = value;
		}
	}

	public Range VelocityRange
	{
		get
		{
			return _velocityRange;
		}
		set
		{
			_velocityRange = value;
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

	public override IInteractionResult GetInteractionResult<T>(T interactionData)
	{
		float collisionIntensity = ImpactInteractionUtilities.GetCollisionIntensity(interactionData, CollisionNormalInfluence);
		if (collisionIntensity < VelocityRange.Min)
		{
			return null;
		}
		if (ImpactManagerInstance.TryGetInteractionResultFromPool<FMODAudioInteractionResult>("FMODAudioInteractionResult", out var obj))
		{
			obj.OriginalData = InteractionDataUtilities.ToInteractionData(interactionData);
			obj.rigidbody = interactionData.MyRigidbody;
			if (interactionData.InteractionType == 3)
			{
				obj.Intensity = 1f;
				obj.Event = _collisionEvent;
			}
			else
			{
				obj.Event = getEvent(interactionData.InteractionType);
				obj.Intensity = VelocityRange.Normalize(collisionIntensity);
				if (interactionData.InteractionType != 0)
				{
					obj.Key = interactionData.GetKey() + GetInstanceID();
				}
			}
			return obj;
		}
		return null;
	}

	private string getEvent(int interactionType)
	{
		return interactionType switch
		{
			0 => _collisionEvent, 
			1 => _slideEvent, 
			2 => _rollEvent, 
			_ => null, 
		};
	}

	public override void Preload()
	{
		ImpactManagerInstance.CreateInteractionResultPool<FMODAudioInteractionResult>("FMODAudioInteractionResult", ImpactManagerInstance.InteractionResultPoolSize);
	}
}
