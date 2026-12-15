using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class MovingBeltBuilderRunningTimeNetworkHelper : PrimitiveTypeNetworkHelper
{
	public MovingBeltBuilder targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedFloatNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "runningTime";
		syncType = OptionalTypes.Float;
		targetScript = GetComponent<MovingBeltBuilder>();
		FieldInfo field = typeof(MovingBeltBuilder).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.runningTime = (float)value;
	}

	public override object GetValue()
	{
		return targetScript.runningTime;
	}
}
