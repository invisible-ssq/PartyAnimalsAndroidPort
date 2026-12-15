using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class NameTagCountDownTimeCountNetworkHelper : PrimitiveTypeNetworkHelper
{
	public NameTagCountDown targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "timeCount";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<NameTagCountDown>();
		FieldInfo field = typeof(NameTagCountDown).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.timeCount = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.timeCount;
	}
}
