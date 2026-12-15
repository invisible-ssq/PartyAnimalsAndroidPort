using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class PoisonSpawnerSyncRadiusNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PoisonSpawner targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "syncRadius";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<PoisonSpawner>();
		FieldInfo field = typeof(PoisonSpawner).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.syncRadius = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.syncRadius;
	}
}
