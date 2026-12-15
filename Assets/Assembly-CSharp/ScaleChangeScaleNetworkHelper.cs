using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class ScaleChangeScaleNetworkHelper : PrimitiveTypeNetworkHelper
{
	public ScaleChange targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "scale";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<ScaleChange>();
		FieldInfo field = typeof(ScaleChange).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.scale = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.scale;
	}
}
