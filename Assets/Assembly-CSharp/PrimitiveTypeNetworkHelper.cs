using System;
using Bolt;
using Recreate.Scripts.Network.Entities;
using Recreate.Scripts.Network.Helpers;
using UnityEngine;

public abstract class PrimitiveTypeNetworkHelper : BaseNetworkHelper
{
	public enum OptionalTypes
	{
		Float,
		Int,
		Bool,
		Vector3
	}

	public string fieldName;

	public OptionalTypes syncType;

	protected override PrefabId prefabId
	{
		get
		{
			switch (syncType)
			{
			case OptionalTypes.Bool:
				return BoltPrefabs.DetachedBoolNetworkEntity;
			case OptionalTypes.Float:
				return BoltPrefabs.DetachedFloatNetworkEntity;
			case OptionalTypes.Int:
				return BoltPrefabs.DetachedIntNetworkEntity;
			case OptionalTypes.Vector3:
				return BoltPrefabs.DetachedVector3NetworkEntity;
			default:
				Debug.LogError("Sync type is not set.");
				return default(PrefabId);
			}
		}
	}

	protected override void OnDetachedEntityInstantiate()
	{
		((DetachedPrimitiveTypeNetworkEntity)base.entity).SetNetworkHelper(this);
	}

	public DetachedPrimitiveTypeNetworkEntity GetDetachedPrimitiveTypeEntity()
	{
		return (DetachedPrimitiveTypeNetworkEntity)base.entity;
	}

	public Type GetSyncFieldType()
	{
		return syncType switch
		{
			OptionalTypes.Bool => typeof(bool), 
			OptionalTypes.Float => typeof(float), 
			OptionalTypes.Int => typeof(int), 
			OptionalTypes.Vector3 => typeof(Vector3), 
			_ => null, 
		};
	}

	public abstract void SetValue(object value);

	public abstract object GetValue();
}
