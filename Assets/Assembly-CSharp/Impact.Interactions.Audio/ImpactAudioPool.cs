using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Audio;

public class ImpactAudioPool : ObjectPool<ImpactAudioSource>
{
	private static ImpactAudioPool instance;

	public static ImpactAudioSource PlayAudio(AudioInteractionResult interactionResult, Vector3 point, int priority)
	{
		if (instance == null)
		{
			CreateInstance(ImpactManagerInstance.DefaultAudioPoolSize);
		}
		ImpactAudioSource @object = instance.GetObject();
		if (@object == null)
		{
			@object = instance.GetObject((ImpactAudioSource audioSource) => audioSource.Priority < priority);
		}
		if (@object != null)
		{
			@object.PlayAudio(interactionResult, point, priority);
		}
		return @object;
	}

	public static void CreateInstance(int? poolSize = null)
	{
		if (!(instance != null))
		{
			GameObject gameObject = new GameObject("Impact Audio Pool");
			Object.DontDestroyOnLoad(gameObject);
			instance = gameObject.AddComponent<ImpactAudioPool>();
			instance.PoolSize = poolSize ?? ImpactManagerInstance.DefaultAudioPoolSize;
			instance.Initialize(poolSize ?? ImpactManagerInstance.DefaultAudioPoolSize);
		}
	}

	private void Awake()
	{
		if (instance != null)
		{
			Object.Destroy(instance.gameObject);
		}
		instance = this;
		Object.DontDestroyOnLoad(this);
		Initialize(_poolSize);
	}

	protected override void OnDestroy()
	{
		if (instance == this)
		{
			instance = null;
		}
		base.OnDestroy();
	}

	protected override ImpactAudioSource createPooledObjectInstance(int index)
	{
		GameObject gameObject = new GameObject();
		ImpactAudioSource impactAudioSource = gameObject.AddComponent<ImpactAudioSource>();
		impactAudioSource.SetupAudioSource();
		impactAudioSource.gameObject.name = "Impact Audio Source " + index;
		return impactAudioSource;
	}
}
