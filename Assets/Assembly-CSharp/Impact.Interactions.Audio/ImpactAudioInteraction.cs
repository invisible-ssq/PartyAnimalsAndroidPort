using System.Collections.Generic;
using Impact.Utility;
using UnityEngine;

namespace Impact.Interactions.Audio;

[CreateAssetMenu(fileName = "New Impact Audio Interaction", menuName = "Impact/Audio Interaction", order = 2)]
public class ImpactAudioInteraction : ImpactInteractionBase
{
	public enum CollisionAudioClipSelectionMode
	{
		Velocity,
		Random
	}

	private const string interactionResultPoolKey = "AudioInteractionResult";

	[SerializeField]
	private Range _velocityRange = new Range(2f, 9f);

	[SerializeField]
	private Range _randomPitchRange = new Range(0.9f, 1.1f);

	[SerializeField]
	private Range _randomVolumeRange = new Range(0.9f, 1.1f);

	[SerializeField]
	private bool _scaleVolumeWithVelocity = true;

	[SerializeField]
	private AnimationCurve _velocityVolumeScaleCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float _collisionNormalInfluence = 1f;

	[SerializeField]
	private float _slideVelocityPitchMultiplier = 0.025f;

	[SerializeField]
	private AudioSource _audioSourceTemplate;

	[SerializeField]
	private CollisionAudioClipSelectionMode _collisionAudioSelectionMode;

	[SerializeField]
	private List<AudioClip> _collisionAudioClips = new List<AudioClip>();

	[SerializeField]
	private AudioClip _slideAudioClip;

	[SerializeField]
	private AudioClip _rollAudioClip;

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

	public Range RandomPitchRange
	{
		get
		{
			return _randomPitchRange;
		}
		set
		{
			_randomPitchRange = value;
		}
	}

	public Range RandomVolumeRange
	{
		get
		{
			return _randomVolumeRange;
		}
		set
		{
			_randomVolumeRange = value;
		}
	}

	public bool ScaleVolumeWithVelocity
	{
		get
		{
			return _scaleVolumeWithVelocity;
		}
		set
		{
			_scaleVolumeWithVelocity = value;
		}
	}

	public AnimationCurve VelocityVolumeScaleCurve
	{
		get
		{
			return _velocityVolumeScaleCurve;
		}
		set
		{
			_velocityVolumeScaleCurve = value;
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

	public float SlideVelocityPitchMultiplier
	{
		get
		{
			return _slideVelocityPitchMultiplier;
		}
		set
		{
			_slideVelocityPitchMultiplier = value;
		}
	}

	public CollisionAudioClipSelectionMode CollisionAudioSelectionMode
	{
		get
		{
			return _collisionAudioSelectionMode;
		}
		set
		{
			_collisionAudioSelectionMode = value;
		}
	}

	public AudioSource AudioSourceTemplate
	{
		get
		{
			return _audioSourceTemplate;
		}
		set
		{
			_audioSourceTemplate = value;
		}
	}

	public List<AudioClip> CollisionAudioClips => _collisionAudioClips;

	public AudioClip SlideAudioClip
	{
		get
		{
			return _slideAudioClip;
		}
		set
		{
			_slideAudioClip = value;
		}
	}

	public AudioClip RollAudioClip
	{
		get
		{
			return _rollAudioClip;
		}
		set
		{
			_rollAudioClip = value;
		}
	}

	public override IInteractionResult GetInteractionResult<T>(T interactionData)
	{
		float collisionIntensity = ImpactInteractionUtilities.GetCollisionIntensity(interactionData, CollisionNormalInfluence);
		if (collisionIntensity < VelocityRange.Min)
		{
			return null;
		}
		long key = 0L;
		if (!ImpactInteractionUtilities.GetKeyAndValidate(interactionData, this, out key))
		{
			return null;
		}
		if (ImpactManagerInstance.TryGetInteractionResultFromPool<AudioInteractionResult>("AudioInteractionResult", out var obj))
		{
			obj.OriginalData = InteractionDataUtilities.ToInteractionData(interactionData);
			obj.LoopAudio = interactionData.InteractionType != 0;
			obj.Interaction = this;
			obj.AudioSourceTemplate = AudioSourceTemplate;
			if (interactionData.InteractionType == 3)
			{
				obj.AudioClip = getAudioClip(interactionData.InteractionType, 0f);
				obj.Volume = RandomVolumeRange.RandomInRange();
			}
			else
			{
				float normalizedIntensity = VelocityRange.Normalize(collisionIntensity);
				obj.AudioClip = getAudioClip(interactionData.InteractionType, normalizedIntensity);
				obj.Volume = getVolume(normalizedIntensity) * interactionData.CompositionValue;
				obj.Key = key;
			}
			obj.Pitch = RandomPitchRange.RandomInRange();
			return obj;
		}
		return null;
	}

	public float UpdatePitch(float originalPitch, Vector3 velocity)
	{
		return originalPitch + velocity.magnitude * SlideVelocityPitchMultiplier;
	}

	private float getVolume(float normalizedIntensity)
	{
		if (ScaleVolumeWithVelocity)
		{
			return VelocityVolumeScaleCurve.Evaluate(normalizedIntensity) * RandomVolumeRange.RandomInRange();
		}
		return RandomVolumeRange.RandomInRange();
	}

	private AudioClip getAudioClip(int interactionType, float normalizedIntensity)
	{
		return interactionType switch
		{
			3 => getRandomCollisionAudioClip(), 
			0 => getCollisionAudioClip(normalizedIntensity), 
			1 => SlideAudioClip, 
			2 => RollAudioClip, 
			_ => null, 
		};
	}

	private AudioClip getCollisionAudioClip(float normalizedIntensity)
	{
		if (CollisionAudioClips.Count == 0)
		{
			return null;
		}
		if (_collisionAudioSelectionMode == CollisionAudioClipSelectionMode.Random)
		{
			return getRandomCollisionAudioClip();
		}
		int index = (int)(Mathf.Clamp01(normalizedIntensity) * (float)(CollisionAudioClips.Count - 1));
		return CollisionAudioClips[index];
	}

	private AudioClip getRandomCollisionAudioClip()
	{
		if (CollisionAudioClips.Count == 0)
		{
			return null;
		}
		int index = Random.Range(0, CollisionAudioClips.Count);
		return CollisionAudioClips[index];
	}

	public override void Preload()
	{
		ImpactAudioPool.CreateInstance();
		ImpactManagerInstance.CreateInteractionResultPool<AudioInteractionResult>("AudioInteractionResult", ImpactManagerInstance.InteractionResultPoolSize);
	}
}
