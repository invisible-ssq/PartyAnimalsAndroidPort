using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class AlienBogieDurationNetworkHelper : PrimitiveTypeNetworkHelper
{
	public AlienBogie targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "Duration";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<AlienBogie>();
		FieldInfo field = typeof(AlienBogie).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.Duration = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.Duration;
	}
}
