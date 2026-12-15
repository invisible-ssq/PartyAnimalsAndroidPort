using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class SycnIceIsCrackingNetworkHelper : PrimitiveTypeNetworkHelper
{
	public SycnIce targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "isCracking";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<SycnIce>();
		FieldInfo field = typeof(SycnIce).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.isCracking = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.isCracking;
	}
}
