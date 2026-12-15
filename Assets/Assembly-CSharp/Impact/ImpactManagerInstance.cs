using System.Collections.Generic;
using Impact.Interactions;
using Impact.Materials;
using Impact.Objects;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact;

public static class ImpactManagerInstance
{
	public static Dictionary<string, float> eventParamDic = new Dictionary<string, float>();

	private static ImpactManager instance;

	private static bool hasInstance;

	public static IInteractionResult[] InteractionResultBuffer
	{
		get
		{
			ImpactManager impactManager = GetInstance();
			return impactManager.InteractionResultBuffer;
		}
	}

	public static ImpactMaterialComposition[] MaterialCompositionBuffer
	{
		get
		{
			ImpactManager impactManager = GetInstance();
			return impactManager.MaterialCompositionBuffer;
		}
	}

	public static int DefaultAudioPoolSize
	{
		get
		{
			ImpactManager impactManager = GetInstance();
			return impactManager.DefaultAudioPoolSize;
		}
	}

	public static int InteractionResultPoolSize
	{
		get
		{
			ImpactManager impactManager = GetInstance();
			return impactManager.InteractionResultPoolSize;
		}
	}

	public static bool UseMaterialMapping
	{
		get
		{
			ImpactManager impactManager = GetInstance();
			return impactManager.UseMaterialMapping;
		}
		set
		{
			ImpactManager impactManager = GetInstance();
			impactManager.UseMaterialMapping = value;
		}
	}

	public static void SetInstance(ImpactManager inst)
	{
		instance = inst;
		hasInstance = instance != null;
	}

	public static ImpactManager GetInstance(bool createIfNull = true)
	{
		if (createIfNull && !hasInstance)
		{
			GameObject gameObject = new GameObject("Impact Manager");
			instance = gameObject.AddComponent<ImpactManager>();
		}
		return instance;
	}

	public static void ClearInstance(ImpactManager inst)
	{
		if (instance == inst)
		{
			instance = null;
			hasInstance = false;
		}
	}

	public static bool HasReachedPhysicsInteractionsLimit()
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.HasReachedPhysicsInteractionsLimit();
	}

	public static bool HasReachedContinuousInteractionLimit()
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.HasReachedContinuousInteractionLimit();
	}

	public static bool TryGetImpactMaterialFromMapping(Collider collider, out IImpactMaterial impactMaterial)
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.TryGetImpactMaterialFromMapping(collider, out impactMaterial);
	}

	public static bool TryGetImpactMaterialFromMapping(Collider2D collider2d, out IImpactMaterial impactMaterial)
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.TryGetImpactMaterialFromMapping(collider2d, out impactMaterial);
	}

	public static bool TryGetImpactMaterialFromMapping(int physicsMaterialInstanceId, out IImpactMaterial impactMaterial)
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.TryGetImpactMaterialFromMapping(physicsMaterialInstanceId, out impactMaterial);
	}

	public static void ProcessInteraction<T>(T interactionData, IImpactObject impactObject) where T : IInteractionData
	{
		if (impactObject != null)
		{
			ProcessInteraction(interactionData, impactObject.GetPrimaryMaterial(interactionData.Point), impactObject);
		}
	}

	public static void ProcessInteraction<T>(T interactionData, IImpactMaterial impactMaterial, IImpactObject impactObject) where T : IInteractionData
	{
		ImpactManager impactManager = GetInstance();
		impactManager.ProcessInteraction(interactionData, impactMaterial, impactObject);
	}

	public static void ProcessContinuousInteraction<T>(T interactionData, IImpactObject impactObject) where T : IInteractionData
	{
		ImpactManager impactManager = GetInstance();
		impactManager.ProcessContinuousInteraction(interactionData, impactObject.GetPrimaryMaterial(interactionData.Point), impactObject);
	}

	public static void ProcessContinuousInteraction<T>(T interactionData, IImpactMaterial material, IImpactObject impactObject) where T : IInteractionData
	{
		ImpactManager impactManager = GetInstance();
		impactManager.ProcessContinuousInteraction(interactionData, material, impactObject);
	}

	public static void AddOrUpdateContinuousInteractionResult(IImpactObject impactObject, IContinuousInteractionResult result)
	{
		ImpactManager impactManager = GetInstance();
		impactManager.AddOrUpdateContinuousInteractionResult(impactObject, result);
	}

	public static void CreateInteractionResultPool<T>(string key, int size) where T : class, IPoolable, new()
	{
		ImpactManager impactManager = GetInstance();
		impactManager.CreateInteractionResultPool<T>(key, size);
	}

	public static bool TryGetInteractionResultFromPool<T>(string key, out T obj) where T : class, IPoolable, new()
	{
		ImpactManager impactManager = GetInstance();
		return impactManager.TryGetInteractionResultFromPool<T>(key, out obj);
	}
}
