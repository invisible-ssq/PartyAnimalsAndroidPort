using System;
using System.Reflection;
using Bolt;
using UnityEngine;

[DisallowMultipleComponent]
public class TrainTeleTrainSwitchNetworkHelper : PrimitiveTypeNetworkHelper
{
	public TrainTele targetScript;

	protected override PrefabId prefabId => BoltPrefabs.DetachedBoolNetworkEntity;

	protected override void Awake()
	{
		base.Awake();
		fieldName = "trainSwitch";
		syncType = OptionalTypes.Bool;
		targetScript = GetComponent<TrainTele>();
		FieldInfo field = typeof(TrainTele).GetField(fieldName);
		SyncFieldAttribute syncFieldAttribute = Attribute.GetCustomAttribute(field, typeof(SyncFieldAttribute)) as SyncFieldAttribute;
		alwaysSync = syncFieldAttribute.alwaysSync;
	}

	public override void SetValue(object value)
	{
		targetScript.trainSwitch = (bool)value;
	}

	public override object GetValue()
	{
		return targetScript.trainSwitch;
	}
}
