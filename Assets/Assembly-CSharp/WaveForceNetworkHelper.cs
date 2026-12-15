using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WaveForceNetworkHelper : PrimitiveTypeNetworkHelper
{
	public Wave targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedIntNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "force";
		syncType = OptionalTypes.Int;
		targetScript = GetComponent<Wave>();
		FieldInfo field = typeof(Wave).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.force = (int)value;
	}

	public override object GetValue()
	{
		return targetScript.force;
	}
}
