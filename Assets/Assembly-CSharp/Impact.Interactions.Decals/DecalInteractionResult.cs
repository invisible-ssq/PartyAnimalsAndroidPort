using System;
using Impact.Objects;
using Impact.Utility;
using Impact.Utility.ObjectPool;
using UnityEngine;

namespace Impact.Interactions.Decals;

public class DecalInteractionResult : IContinuousInteractionResult, IInteractionResult, IDisposable, IPoolable
{
	public ImpactDecalBase DecalTemplate;

	public Range CreationInterval;

	public InteractionIntervalType CreationIntervalType;

	private float intervalCounter;

	private float currentCreationIntervalTarget;

	private Vector3 previousCreationPosition;

	private IImpactObject parent;

	private bool isAvailable = true;

	public InteractionData OriginalData { get; set; }

	public long Key { get; set; }

	public bool IsValid => DecalTemplate != null;

	public bool IsAlive { get; private set; }

	public void Process(IImpactObject parent, bool continuous)
	{
		this.parent = parent;
		ImpactDecalPool.CreateDecal(this, OriginalData.Point, OriginalData.Normal);
		IsAlive = true;
		currentCreationIntervalTarget = CreationInterval.RandomInRange();
		previousCreationPosition = OriginalData.Point;
		if (OriginalData.InteractionType == 0)
		{
			Dispose();
		}
	}

	public void FixedUpdate()
	{
		IsAlive = false;
	}

	public void KeepAlive(IInteractionResult newResult)
	{
		IsAlive = true;
		DecalInteractionResult decalInteractionResult = newResult as DecalInteractionResult;
		if (CreationIntervalType == InteractionIntervalType.Time)
		{
			intervalCounter += Time.fixedDeltaTime;
		}
		else
		{
			intervalCounter = Vector3.Distance(decalInteractionResult.OriginalData.Point, previousCreationPosition);
		}
		if (intervalCounter >= currentCreationIntervalTarget)
		{
			currentCreationIntervalTarget = CreationInterval.RandomInRange();
			if (newResult.IsValid)
			{
				ImpactDecalPool.CreateDecal(this, decalInteractionResult.OriginalData.Point, decalInteractionResult.OriginalData.Normal);
			}
			intervalCounter = 0f;
			previousCreationPosition = decalInteractionResult.OriginalData.Point;
		}
	}

	public void Dispose()
	{
		parent = null;
		DecalTemplate = null;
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
