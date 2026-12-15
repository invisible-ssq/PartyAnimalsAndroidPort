using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class PoisonSpawnerCenterNetworkHelper : PrimitiveTypeNetworkHelper
{
	public PoisonSpawner targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedVector3NetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "center";
		syncType = OptionalTypes.Vector3;
		targetScript = GetComponent<PoisonSpawner>();
		FieldInfo field = typeof(PoisonSpawner).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.center = (Vector3)value;
	}

	public override object GetValue()
	{
		return targetScript.center;
	}
}
