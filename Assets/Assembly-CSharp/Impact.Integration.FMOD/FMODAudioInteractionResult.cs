using System;
using System.Collections.Generic;
using FMOD.Studio;
using Impact.Interactions;
using Impact.Objects;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Integration.FMOD;

public class FMODAudioInteractionResult : IContinuousInteractionResult, IInteractionResult, IDisposable, IPoolable
{
	public Rigidbody rigidbody;

	private IImpactObject parent;

	private EventInstance fmodEventInstance;

	private float targetIntensity;

	private float currentIntensity;

	private bool isAvailable = true;

	public InteractionData OriginalData { get; set; }

	public long Key { get; set; }

	public string Event { get; set; }

	public float Intensity { get; set; }

	public bool IsValid => Intensity > 0f && !string.IsNullOrEmpty(Event);

	public bool IsAlive => currentIntensity > 0f || targetIntensity > 0f;

	public void Process(IImpactObject parent, bool continuous)
	{
		this.parent = parent;
		Dictionary<string, float> dictionary = null;
		if (this.parent is ImpactObjectRigidbody impactObjectRigidbody)
		{
			dictionary = impactObjectRigidbody.paramsDic;
		}
		if (!string.IsNullOrEmpty(Event))
		{
			bool flag = false;
			if (continuous && SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				flag = SingletonMonoBehaviour<SoundManager>.singleton.CreateSoundInstance(Event, out fmodEventInstance);
			}
			if (!continuous || flag)
			{
				currentIntensity = (targetIntensity = Intensity);
				ImpactManagerInstance.eventParamDic.Clear();
				ImpactManagerInstance.eventParamDic.Add("Intensity", Intensity);
				if ((bool)rigidbody)
				{
					ImpactManagerInstance.eventParamDic.Add("Mass", rigidbody.mass);
				}
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, float> item in dictionary)
					{
						ImpactManagerInstance.eventParamDic.Add(item.Key, item.Value);
					}
				}
			}
			if (continuous)
			{
				if (flag && SingletonMonoBehaviour<SoundManager>.singleton != null)
				{
					SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundControlled(fmodEventInstance, parent.GameObject.transform, rigidbody, null, ImpactManagerInstance.eventParamDic);
				}
			}
			else if (SingletonMonoBehaviour<SoundManager>.singleton != null)
			{
				SingletonMonoBehaviour<SoundManager>.singleton.Play3DSoundOneShot(Event, parent.GameObject.transform, rigidbody, null, ImpactManagerInstance.eventParamDic);
			}
		}
		if (OriginalData.InteractionType == 0)
		{
			Dispose();
		}
	}

	public void FixedUpdate()
	{
		currentIntensity = Mathf.MoveTowards(currentIntensity, targetIntensity, 0.1f);
		if (ImpactManagerInstance.eventParamDic.ContainsKey("Intensity"))
		{
			ImpactManagerInstance.eventParamDic["Intensity"] = currentIntensity;
		}
		else
		{
			ImpactManagerInstance.eventParamDic.Add("Intensity", currentIntensity);
		}
		if (SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Update3DSoundControlled(fmodEventInstance, null, ImpactManagerInstance.eventParamDic);
		}
		targetIntensity = 0f;
	}

	public void KeepAlive(IInteractionResult newResult)
	{
		FMODAudioInteractionResult fMODAudioInteractionResult = newResult as FMODAudioInteractionResult;
		fmodEventInstance.setParameterByName("Velocity", fMODAudioInteractionResult.OriginalData.Velocity.magnitude);
		fmodEventInstance.setParameterByName("CompositionValue", fMODAudioInteractionResult.OriginalData.CompositionValue);
		targetIntensity = fMODAudioInteractionResult.Intensity;
	}

	public void Dispose()
	{
		if ((OriginalData.InteractionType == 1 || OriginalData.InteractionType == 2) && SingletonMonoBehaviour<SoundManager>.singleton != null)
		{
			SingletonMonoBehaviour<SoundManager>.singleton.Stop3DSoundControlled(fmodEventInstance, release: true);
		}
		parent = null;
		Event = null;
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
