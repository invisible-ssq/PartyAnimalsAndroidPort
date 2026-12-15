using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class OpenHatchRedLightOnNetworkHelper : PrimitiveTypeNetworkHelper
{
	public OpenHatch targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "redLightOn";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<OpenHatch>();
		FieldInfo field = typeof(OpenHatch).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.redLightOn = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.redLightOn;
	}
}
