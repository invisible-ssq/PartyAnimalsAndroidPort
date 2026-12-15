using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class OceanHeightControllerHeightInNextFrameNetworkHelper : PrimitiveTypeNetworkHelper
{
	public OceanHeightController targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "heightInNextFrame";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<OceanHeightController>();
		FieldInfo field = typeof(OceanHeightController).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.heightInNextFrame = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.heightInNextFrame;
	}
}
