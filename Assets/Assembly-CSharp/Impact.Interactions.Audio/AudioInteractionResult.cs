using System;
using Impact.Objects;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Audio;

public class AudioInteractionResult : IContinuousInteractionResult, IInteractionResult, IDisposable, IPoolable
{
	public AudioSource AudioSourceTemplate;

	public AudioClip AudioClip;

	public bool LoopAudio;

	public float Volume;

	public float Pitch;

	public ImpactAudioInteraction Interaction;

	private float targetVolume;

	private float currentVolume;

	private float targetPitch;

	private float currentPitch;

	private IImpactObject parent;

	private ImpactAudioSource audioSource;

	private bool isAvailable = true;

	public InteractionData OriginalData { get; set; }

	public long Key { get; set; }

	public bool IsValid => Volume > 0.01f && AudioClip != null && AudioSourceTemplate != null;

	public bool IsAlive => (targetVolume > 0f || currentVolume > 0f) && audioSource != null;

	public void Process(IImpactObject parent, bool continuous)
	{
		this.parent = parent;
		audioSource = ImpactAudioPool.PlayAudio(this, OriginalData.Point, InteractionResultExtensions.GetPriority(OriginalData.PriorityOverride, parent));
		targetVolume = (currentVolume = Volume);
		targetPitch = (currentPitch = Pitch);
		if (OriginalData.InteractionType == 0)
		{
			Dispose();
		}
	}

	public void FixedUpdate()
	{
		if (!(audioSource == null))
		{
			currentVolume = Mathf.MoveTowards(currentVolume, targetVolume, 0.1f);
			currentPitch = Mathf.MoveTowards(currentPitch, targetPitch, 0.1f);
			audioSource.UpdateAudio(currentVolume, currentPitch);
			targetVolume = 0f;
		}
	}

	public void KeepAlive(IInteractionResult newResult)
	{
		if (!(audioSource == null))
		{
			AudioInteractionResult audioInteractionResult = newResult as AudioInteractionResult;
			targetVolume = audioInteractionResult.Volume;
			targetPitch = Interaction.UpdatePitch(Pitch, audioInteractionResult.OriginalData.Velocity);
			audioSource.transform.position = audioInteractionResult.OriginalData.Point;
		}
	}

	public void Dispose()
	{
		if (OriginalData.InteractionType != 0 && audioSource != null)
		{
			audioSource.StopAudio();
		}
		AudioSourceTemplate = null;
		audioSource = null;
		AudioClip = null;
		Interaction = null;
		parent = null;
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
