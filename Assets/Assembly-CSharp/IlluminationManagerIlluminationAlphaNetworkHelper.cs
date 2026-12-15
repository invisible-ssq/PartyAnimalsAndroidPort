using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class IlluminationManagerIlluminationAlphaNetworkHelper : PrimitiveTypeNetworkHelper
{
	public IlluminationManager targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "IlluminationAlpha";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<IlluminationManager>();
		FieldInfo field = typeof(IlluminationManager).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.IlluminationAlpha = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.IlluminationAlpha;
	}
}
