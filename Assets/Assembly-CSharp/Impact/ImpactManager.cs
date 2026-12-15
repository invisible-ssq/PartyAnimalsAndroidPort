using System.Collections.Generic;
using Impact.Interactions;
using Impact.Materials;
using Impact.Objects;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact;

[AddComponentMenu("Impact/Impact Manager")]
public class ImpactManager : MonoBehaviour
{
	[SerializeField]
	private int _defaultAudioPoolSize = 20;

	[SerializeField]
	private int _physicsInteractionsLimit = 0;

	[SerializeField]
	private int _interactionResultBufferSize = 8;

	[SerializeField]
	private int _activeContinuousInteractions = 8;

	[SerializeField]
	private int _materialCompositionBufferSize = 8;

	[SerializeField]
	private int _interactionResultPoolSize = 20;

	[SerializeField]
	private bool _usePhysicMaterialMapping = false;

	[SerializeField]
	private bool _dontDestroyOnLoad = true;

	[SerializeField]
	private bool _setAsActiveInstance = true;

	[SerializeField]
	private List<ImpactPhysicMaterialMapping> _physicMaterialMap = new List<ImpactPhysicMaterialMapping>();

	[SerializeField]
	private List<ImpactPhysicsMaterial2DMapping> _physicsMaterial2DMap = new List<ImpactPhysicsMaterial2DMapping>();

	private Dictionary<int, IImpactMaterial> materialMapDictionary;

	private Dictionary<string, ClassPool> interactionResultPools;

	private int physicsInteractionsCounter;

	private IContinuousInteractionResult[] activeContinuousInteractionResults;

	private int currentActiveContinuousInteractionCount = 0;

	private readonly Dictionary<GameObject, IImpactObject> go2ImpactObjectDic = new Dictionary<GameObject, IImpactObject>();

	public IInteractionResult[] InteractionResultBuffer { get; private set; }

	public ImpactMaterialComposition[] MaterialCompositionBuffer { get; private set; }

	public int DefaultAudioPoolSize => _defaultAudioPoolSize;

	public int InteractionResultPoolSize => _interactionResultPoolSize;

	public bool UseMaterialMapping
	{
		get
		{
			return _usePhysicMaterialMapping;
		}
		set
		{
			_usePhysicMaterialMapping = value;
		}
	}

	public void AddImpactObjectToDic(GameObject go, IImpactObject impactObject)
	{
		if (!go2ImpactObjectDic.ContainsKey(go))
		{
			go2ImpactObjectDic.Add(go, impactObject);
		}
	}

	public void RemoveImpactObjectOnDic(GameObject go)
	{
		if (go2ImpactObjectDic.ContainsKey(go))
		{
			go2ImpactObjectDic.Remove(go);
		}
	}

	public bool GetImpactObjectByGameObject(GameObject go, out IImpactObject impactObject)
	{
		if (go2ImpactObjectDic.ContainsKey(go))
		{
			impactObject = go2ImpactObjectDic[go];
			return true;
		}
		impactObject = null;
		return false;
	}

	private void Awake()
	{
		if (_setAsActiveInstance)
		{
			ImpactManagerInstance.SetInstance(this);
		}
		Initialize();
	}

	private void OnDestroy()
	{
		for (int i = 0; i < activeContinuousInteractionResults.Length; i++)
		{
			activeContinuousInteractionResults[i]?.Dispose();
		}
		ImpactManagerInstance.ClearInstance(this);
	}

	private void FixedUpdate()
	{
		physicsInteractionsCounter = 0;
		for (int i = 0; i < activeContinuousInteractionResults.Length; i++)
		{
			IContinuousInteractionResult continuousInteractionResult = activeContinuousInteractionResults[i];
			if (continuousInteractionResult != null)
			{
				if (!continuousInteractionResult.IsAlive)
				{
					continuousInteractionResult.Dispose();
					activeContinuousInteractionResults[i] = null;
					currentActiveContinuousInteractionCount = Mathf.Clamp(currentActiveContinuousInteractionCount - 1, 0, _activeContinuousInteractions);
				}
				else
				{
					continuousInteractionResult.FixedUpdate();
				}
			}
		}
	}

	public void Initialize()
	{
		if (_dontDestroyOnLoad)
		{
			Object.DontDestroyOnLoad(base.gameObject);
		}
		InteractionResultBuffer = new IInteractionResult[_interactionResultBufferSize];
		MaterialCompositionBuffer = new ImpactMaterialComposition[_materialCompositionBufferSize];
		activeContinuousInteractionResults = new IContinuousInteractionResult[_activeContinuousInteractions];
		materialMapDictionary = new Dictionary<int, IImpactMaterial>();
		for (int i = 0; i < _physicMaterialMap.Count; i++)
		{
			if (_physicMaterialMap[i].PhysicMaterial != null)
			{
				int instanceID = _physicMaterialMap[i].PhysicMaterial.GetInstanceID();
				if (!materialMapDictionary.ContainsKey(instanceID))
				{
					materialMapDictionary.Add(instanceID, _physicMaterialMap[i].ImpactMaterial);
				}
			}
		}
		for (int j = 0; j < _physicsMaterial2DMap.Count; j++)
		{
			if (_physicsMaterial2DMap[j].PhysicsMaterial2D != null)
			{
				int instanceID2 = _physicsMaterial2DMap[j].PhysicsMaterial2D.GetInstanceID();
				if (!materialMapDictionary.ContainsKey(instanceID2))
				{
					materialMapDictionary.Add(instanceID2, _physicMaterialMap[j].ImpactMaterial);
				}
			}
		}
		interactionResultPools = new Dictionary<string, ClassPool>();
	}

	public bool HasReachedPhysicsInteractionsLimit()
	{
		if (_physicsInteractionsLimit <= 0)
		{
			return false;
		}
		physicsInteractionsCounter++;
		return physicsInteractionsCounter > _physicsInteractionsLimit;
	}

	public bool HasReachedContinuousInteractionLimit()
	{
		return currentActiveContinuousInteractionCount >= _activeContinuousInteractions;
	}

	public bool TryGetImpactMaterialFromMapping(Collider collider, out IImpactMaterial impactMaterial)
	{
		if (!_usePhysicMaterialMapping || collider.sharedMaterial == null)
		{
			impactMaterial = null;
			return false;
		}
		return materialMapDictionary.TryGetValue(collider.sharedMaterial.GetInstanceID(), out impactMaterial);
	}

	public bool TryGetImpactMaterialFromMapping(Collider2D collider2d, out IImpactMaterial impactMaterial)
	{
		if (!_usePhysicMaterialMapping || collider2d.sharedMaterial == null)
		{
			impactMaterial = null;
			return false;
		}
		return materialMapDictionary.TryGetValue(collider2d.sharedMaterial.GetInstanceID(), out impactMaterial);
	}

	public bool TryGetImpactMaterialFromMapping(int physicsMaterialInstanceId, out IImpactMaterial impactMaterial)
	{
		if (!_usePhysicMaterialMapping)
		{
			impactMaterial = null;
			return false;
		}
		return materialMapDictionary.TryGetValue(physicsMaterialInstanceId, out impactMaterial);
	}

	public void ProcessInteraction<T>(T interactionData, IImpactMaterial impactMaterial, IImpactObject impactObject) where T : IInteractionData
	{
		int interactionResultsNonAlloc = impactMaterial.GetInteractionResultsNonAlloc(interactionData, InteractionResultBuffer);
		for (int i = 0; i < interactionResultsNonAlloc; i++)
		{
			InteractionResultBuffer[i].Process(impactObject, continuous: false);
		}
	}

	public void ProcessContinuousInteraction<T>(T interactionData, IImpactObject impactObject) where T : IInteractionData
	{
		ProcessContinuousInteraction(interactionData, impactObject.GetPrimaryMaterial(interactionData.Point), impactObject);
	}

	public void ProcessContinuousInteraction<T>(T interactionData, IImpactMaterial material, IImpactObject impactObject) where T : IInteractionData
	{
		int interactionResultsNonAlloc = material.GetInteractionResultsNonAlloc(interactionData, InteractionResultBuffer);
		for (int i = 0; i < interactionResultsNonAlloc; i++)
		{
			if (!(InteractionResultBuffer[i] is IContinuousInteractionResult result))
			{
				InteractionResultBuffer[i].Process(impactObject, continuous: true);
			}
			else
			{
				AddOrUpdateContinuousInteractionResult(impactObject, result);
			}
		}
	}

	public void AddOrUpdateContinuousInteractionResult(IImpactObject impactObject, IContinuousInteractionResult result)
	{
		IContinuousInteractionResult continuousInteractionResult = findContinuousInteractionResult(result.Key);
		if (continuousInteractionResult != null)
		{
			continuousInteractionResult.KeepAlive(result);
			result.Dispose();
		}
		else
		{
			addContinuousInteractionResult(impactObject, result);
		}
	}

	private IContinuousInteractionResult findContinuousInteractionResult(long key)
	{
		for (int i = 0; i < activeContinuousInteractionResults.Length; i++)
		{
			if (activeContinuousInteractionResults[i] != null && activeContinuousInteractionResults[i].Key.Equals(key))
			{
				return activeContinuousInteractionResults[i];
			}
		}
		return null;
	}

	private void addContinuousInteractionResult(IImpactObject impactObject, IContinuousInteractionResult continuousInteractionResult)
	{
		for (int i = 0; i < activeContinuousInteractionResults.Length; i++)
		{
			if (activeContinuousInteractionResults[i] == null)
			{
				activeContinuousInteractionResults[i] = continuousInteractionResult;
				currentActiveContinuousInteractionCount++;
				continuousInteractionResult.Process(impactObject, continuous: true);
				return;
			}
		}
		continuousInteractionResult.Dispose();
	}

	public ClassPool CreateInteractionResultPool<T>(string key, int size) where T : class, IPoolable, new()
	{
		if (interactionResultPools.ContainsKey(key))
		{
			return interactionResultPools[key];
		}
		ClassPool classPool = new ClassPool();
		classPool.Initialize<T>(size);
		interactionResultPools.Add(key, classPool);
		return classPool;
	}

	public bool TryGetInteractionResultFromPool<T>(string key, out T obj) where T : class, IPoolable, new()
	{
		if (!interactionResultPools.ContainsKey(key))
		{
			CreateInteractionResultPool<T>(key, InteractionResultPoolSize);
		}
		if (interactionResultPools.TryGetValue(key, out var value))
		{
			return value.TryGetObject<T>(out obj);
		}
		obj = null;
		return false;
	}
}
