using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class WaterWheelRotateValueNetworkHelper : PrimitiveTypeNetworkHelper
{
	public WaterWheel targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "rotateValue";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<WaterWheel>();
		FieldInfo field = typeof(WaterWheel).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.rotateValue = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.rotateValue;
	}
}
