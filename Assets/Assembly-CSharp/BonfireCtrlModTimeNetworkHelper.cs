using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class BonfireCtrlModTimeNetworkHelper : PrimitiveTypeNetworkHelper
{
	public BonfireCtrlMod targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "time";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<BonfireCtrlMod>();
		FieldInfo field = typeof(BonfireCtrlMod).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.time = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.time;
	}
}
