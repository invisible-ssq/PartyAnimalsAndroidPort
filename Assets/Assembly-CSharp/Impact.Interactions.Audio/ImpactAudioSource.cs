using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Audio;

public class ImpactAudioSource : PooledObject
{
	private AudioSource audioSource;

	public int Priority { get; private set; }

	public void SetupAudioSource()
	{
		audioSource = base.gameObject.AddComponent<AudioSource>();
	}

	public void PlayAudio(AudioInteractionResult interactionResult, Vector3 point, int priority)
	{
		copyProperties(interactionResult.AudioSourceTemplate);
		base.transform.position = point;
		audioSource.loop = interactionResult.LoopAudio;
		audioSource.clip = interactionResult.AudioClip;
		audioSource.volume *= interactionResult.Volume;
		audioSource.pitch *= interactionResult.Pitch;
		audioSource.Play();
		Priority = priority;
	}

	public void UpdateAudio(float volume, float pitch)
	{
		audioSource.volume = volume;
		audioSource.pitch = pitch;
	}

	public void StopAudio()
	{
		audioSource.Stop();
	}

	private void copyProperties(AudioSource template)
	{
		audioSource.bypassEffects = template.bypassEffects;
		audioSource.bypassListenerEffects = template.bypassListenerEffects;
		audioSource.bypassReverbZones = template.bypassReverbZones;
		audioSource.dopplerLevel = template.dopplerLevel;
		audioSource.ignoreListenerPause = template.ignoreListenerPause;
		audioSource.ignoreListenerVolume = template.ignoreListenerVolume;
		audioSource.loop = template.loop;
		audioSource.maxDistance = template.maxDistance;
		audioSource.minDistance = template.minDistance;
		audioSource.mute = template.mute;
		audioSource.outputAudioMixerGroup = template.outputAudioMixerGroup;
		audioSource.panStereo = template.panStereo;
		audioSource.pitch = template.pitch;
		audioSource.playOnAwake = template.playOnAwake;
		audioSource.priority = template.priority;
		audioSource.reverbZoneMix = template.reverbZoneMix;
		audioSource.rolloffMode = template.rolloffMode;
		audioSource.spatialBlend = template.spatialBlend;
		audioSource.spread = template.spread;
		audioSource.time = template.time;
		audioSource.timeSamples = template.timeSamples;
		audioSource.velocityUpdateMode = template.velocityUpdateMode;
		audioSource.volume = template.volume;
		audioSource.SetCustomCurve(AudioSourceCurveType.CustomRolloff, template.GetCustomCurve(AudioSourceCurveType.CustomRolloff));
		audioSource.SetCustomCurve(AudioSourceCurveType.ReverbZoneMix, template.GetCustomCurve(AudioSourceCurveType.ReverbZoneMix));
		audioSource.SetCustomCurve(AudioSourceCurveType.SpatialBlend, template.GetCustomCurve(AudioSourceCurveType.SpatialBlend));
		audioSource.SetCustomCurve(AudioSourceCurveType.Spread, template.GetCustomCurve(AudioSourceCurveType.Spread));
	}

	private void Update()
	{
		if (!IsAvailable() && !audioSource.isPlaying)
		{
			MakeAvailable();
		}
	}
}
